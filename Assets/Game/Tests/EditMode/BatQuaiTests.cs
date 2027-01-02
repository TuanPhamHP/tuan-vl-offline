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
            Assert.AreEqual("Dương Linh thạch (Khảm) cấp 7", ItemLooks.Goods(St(11, 0, 7, 27)).Name); Assert.AreEqual("jx2goods:405", ItemLooks.Goods(St(11, 0, 7, 27)).Art);
            Assert.AreEqual("Âm Linh thạch (Khảm) cấp 3", ItemLooks.Goods(St(11, 0, 3, 8)).Name); Assert.AreEqual("jx2goods:400", ItemLooks.Goods(St(11, 0, 3, 8)).Art);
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
            // Mặc vào: sinh lực tăng đúng dòng Linh thạch (Khảm)
            double hp0 = Chars.CalcStats(c).HpMax; g.Equip(helm); Assert.AreSame(helm, c.Equip["helm"]);
            Assert.Greater(Chars.CalcStats(c).HpMax, hp0);
            // Khảm vào món đang mặc vẫn được (chuột phải của JX2 ở mọi nơi), Linh thạch (Khảm) đang mặc không bị bot bán, phân giải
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
            StringAssert.Contains("không có Linh thạch (Khảm) cấp 3", g.BqTakeWhy(3, 1));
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
        /// <summary>Món Bát Quái đã kích hoạt dựng thẳng (phôi mua ở Ngự Các, hào đặt sẵn theo quẻ g, cấp lv): quẻ lẻ mua phôi linh khí 119</summary>
        static Item BqItem(Game g, string phoi, int gua, int lv)
        {
            bool odd = BatQuai.GuaOdd(gua);
            var it = Phoi(g, odd ? BatQuai.PHOI_LE[BatQuai.PhoiOf(phoi)] : phoi); Assert.AreEqual(odd ? 119 : 120, it.Lk, "giới hạn linh khí theo phôi mua");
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

        /// <summary>Khảm ba Linh thạch (Khảm) thật cấp 7 (ba dòng lingshiattr khác mã ở ô của món, linh khí đúng Âm, Dương từng hào, tổng bằng giới hạn) cho ra quẻ gua</summary>
        static void KhamQue(Game g, Item it, int gua)
        {
            int part = BatQuai.PartOf(it.Slot); double lim = it.Lk.Value;
            var rows = BatQuai.ROWS.Where(r => r.Part == part && r.Has(7)).ToArray();
            IEnumerable<double> Lks(HtRow r, int k) { for (double v = System.Math.Ceiling(r.LkMin[6]); v <= r.LkMax[6]; v++) if (BatQuai.Yang(v) == BatQuai.GuaYang(gua, k)) yield return v; }
            foreach (var a in rows) foreach (var b in rows) foreach (var c in rows)
                {
                    if (a.Id == b.Id || a.Id == c.Id || b.Id == c.Id) continue;
                    foreach (var x in Lks(a, 0)) foreach (var y in Lks(b, 1))
                        {
                            double z = lim - x - y;
                            if (z < c.LkMin[6] || z > c.LkMax[6] || BatQuai.Yang(z) != BatQuai.GuaYang(gua, 2)) continue;
                            Kham(g, it, (a.Id, 7, x), (b.Id, 7, y), (c.Id, 7, z)); Assert.AreEqual(gua, BatQuai.Gua(it), it.Slot); return;
                        }
                }
            Assert.Fail($"không tìm được ba viên cho quẻ {BatQuai.GUA_NAME[gua]} ở {it.Slot}, linh khí {lim}");
        }

        [Test]
        public void PhoiLeNguCac()
        {
            Need();
            // Phôi linh khí 119 (chủ dự án chốt 27/12/2026): đủ 15 loại như phôi 120, cùng giá, cùng icon; tên, công dụng ghi 119 và quẻ lẻ
            Assert.AreEqual(15, BatQuai.PHOI_LE.Length); Assert.AreEqual("phoi_bq_le_helm", BatQuai.PHOI_LE[0]); Assert.AreEqual("phoi_bq_le_7_15", BatQuai.PHOI_LE[14]);
            var nc = Shops.Of(Shops.NGU_CAC); var nck = Shops.Of(Shops.NGU_CAC_KHOA);
            for (int i = 0; i < BatQuai.PHOI.Length; i++)
            {
                string a = BatQuai.PHOI[i].Id, b = BatQuai.PHOI_LE[i];
                Assert.AreEqual(i, BatQuai.PhoiOf(b)); Assert.IsTrue(BatQuai.IsPhoiLe(b)); Assert.IsFalse(BatQuai.IsPhoiLe(a));
                Assert.AreEqual(120, BatQuai.PhoiLk(a)); Assert.AreEqual(119, BatQuai.PhoiLk(b));
                Assert.AreEqual(ItemLooks.Goods(a).Art, ItemLooks.Goods(b).Art, "dùng chung ô của phôi 120");
                Assert.AreEqual(ItemLooks.Goods(a).Name + " (linh khí 119)", ItemLooks.Goods(b).Name);
                StringAssert.Contains("linh khí 119 (lẻ)", BatQuai.UseLine(b)); StringAssert.Contains("quẻ Càn, Khảm, Chấn, Cấn", BatQuai.UseLine(b));
                StringAssert.Contains("linh khí 120 (chẵn)", BatQuai.UseLine(a)); StringAssert.Contains("quẻ Khôn, Ly, Tốn, Đoài", BatQuai.UseLine(a));
                Assert.AreEqual(Shops.Good(nc, a).Price, Shops.Good(nc, b).Price, b); Assert.AreEqual(Shops.Good(nck, a).Price, Shops.Good(nck, b).Price, b);
                // Phôi linh khí có mục riêng ở Ngự Các (chủ dự án chốt 31/12/2026), vật liệu Bát Quái vẫn ở Kỳ Trân Các
                Assert.AreEqual(Shops.LINH_KHI, Shops.NguCacTab(a)); Assert.AreEqual(Shops.LINH_KHI, Shops.NguCacTab(b));
            }
            Assert.AreEqual("Kỳ Trân Các", Shops.NguCacTab(BatQuai.THAN_MOC)); Assert.AreEqual("Kỳ Trân Các", Shops.NguCacTab(BatQuai.VONG[0]));
            Assert.AreEqual(System.Array.IndexOf(Shops.NGU_CAC_TABS, "Kỳ Trân Các") + 1, System.Array.IndexOf(Shops.NGU_CAC_TABS, Shops.LINH_KHI), "mục Linh Khí ngay sau Kỳ Trân Các");
            // Mua bằng linh thạch khóa: món khóa, giới hạn 119, mẫu theo giới tính
            var g = Hero(); var c = g.C; c.LsK += 5000; int n0 = c.Bag.Count;
            Assert.IsTrue(g.BuyGoods(Shops.NGU_CAC_KHOA, BatQuai.PHOI_LE[0], 1));
            var lk = c.Bag[n0]; Assert.AreEqual(119, lk.Lk); Assert.AreEqual(true, lk.Bind); Assert.AreEqual(BatQuai.PhoiTpl(BatQuai.PHOI[0].Id, c.Gender), lk.T);
            // 27 bộ: bộ nào có khoảng linh khí chứa 119 và 120 thì đủ bốn quẻ bằng phôi Ngự Các (quẻ lẻ phôi 119, quẻ chẵn phôi 120)
            var ok = BatQuai.SUITS.Where(s => s.LkMin <= 119 && s.LkMax >= 120).ToArray();
            Assert.GreaterOrEqual(ok.Length, 1, "ít nhất một bộ dựng được bằng phôi Ngự Các");
            // Dựng thật Tiềm Long (đầu Càn, áo Khôn, vũ khí Đoài, quần Khảm): mua phôi 119, 120, khảm Linh thạch (Khảm), kích hoạt, hợp bộ ở Công Dã
            var tl = BatQuai.Suit(81001); Assert.Contains(tl, ok);
            string[] phoi = { "phoi_bq_helm", "phoi_bq_armor", "phoi_bq_2_39", "phoi_bq_pants" };
            var four = new Item[4];
            for (int k = 0; k < 4; k++)
            {
                bool odd = BatQuai.GuaOdd(tl.Gua[k]);
                four[k] = Phoi(g, odd ? BatQuai.PHOI_LE[BatQuai.PhoiOf(phoi[k])] : phoi[k]);
                Assert.AreEqual(odd ? 119 : 120, four[k].Lk); KhamQue(g, four[k], tl.Gua[k]);
                g.Equip(four[k]); Assert.AreSame(four[k], c.Equip[four[k].Slot], four[k].Slot);
            }
            CollectionAssert.AreEquivalent(new double?[] { 119, 120, 120, 119 }, four.Select(it => it.Lk), "dùng cả phôi 119 và 120");
            Stand(g, "jx200_tdcn");
            foreach (var v in BatQuai.VONG) Give(g, v, 20); Give(g, BatQuai.THAN_MOC, 10); Give(g, BatQuai.TU_KIM, 10);
            foreach (var it in four) Assert.IsTrue(g.BqAct(it.Slot), g.BqActWhy(it.Slot));
            Stand(g, "jx350_cdb");
            Assert.IsTrue(g.BqCompose(81001), g.BqComposeWhy(81001));
            Assert.IsTrue(four.All(it => it.Bs != null && it.Bs.S == 81001)); Assert.IsNotNull(Chars.BqSuitWorn(c));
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
            // 5 lượt Linh thạch (Khảm) cấp 5 đổi 1 Nguyệt Hoa
            c.Mats[BatQuai.DinhKey(5)] = 9; StringAssert.Contains("Cần 10", g.BqMoonWhy(2));
            Assert.IsTrue(g.BqMoon(1), g.BqMoonWhy(1)); Assert.AreEqual(4, g.BqLuot(5)); Assert.AreEqual(1, Have(g, BatQuai.NGUYET_HOA));
            // Bảo Điển: Công Dã tặng một quyển
            Assert.IsTrue(g.BqBaoDienGive(), g.BqBaoDienWhy()); Assert.IsTrue(g.BqHasBaoDien); StringAssert.Contains("đã có", g.BqBaoDienWhy());
        }

        /* ---------- Vòng 4: rút, Thiên Cơ Toàn, phối phương, nguồn ---------- */
        static JsMap<double> Full(Game g) { Give(g, BatQuai.XICH_THIET, 14); var a = new JsMap<double>(); a[BatQuai.XICH_THIET] = 14; return a; }

        [Test]
        public void DuLieuRut()
        {
            Need();
            // ba_gua_suit_raw_stone: Thiên dòng 1, Địa dòng 2, Nhân dòng 3; Hạ, Trung, Thượng tới cấp 4, 6, 7; Thiên Cơ Toàn cuối bảng
            Assert.AreEqual(1, BatQuai.RawLine("thien_nguyen_thach_thuong")); Assert.AreEqual(7, BatQuai.RawMax("thien_nguyen_thach_thuong"));
            Assert.AreEqual(2, BatQuai.RawLine("dia_nguyen_thach_trung")); Assert.AreEqual(6, BatQuai.RawMax("dia_nguyen_thach_trung"));
            Assert.AreEqual(3, BatQuai.RawLine("nhan_nguyen_thach_ha")); Assert.AreEqual(4, BatQuai.RawMax("nhan_nguyen_thach_ha"));
            Assert.AreEqual(0, BatQuai.RawLine(BatQuai.THIEN_CO_TOAN)); Assert.IsFalse(BatQuai.IsNguyenThach(BatQuai.THIEN_CO_TOAN));
            Assert.AreEqual(TrangBiBo.Money(0.01), BatQuai.RawFee("thien_nguyen_thach_ha"), 1e-9); Assert.AreEqual(TrangBiBo.Money(10), BatQuai.RawFee(BatQuai.THIEN_CO_TOAN), 1e-9);
            // ba_gua_suit_take_out_rate: 0 là 60%, 1–500 65%, từ 6501 chắc chắn
            Assert.AreEqual(60, BatQuai.TakeOutRate(0)); Assert.AreEqual(65, BatQuai.TakeOutRate(300)); Assert.AreEqual(95, BatQuai.TakeOutRate(6000)); Assert.AreEqual(100, BatQuai.TakeOutRate(7000));
            // lingshipeifang: 686 công thức, 639 tấm; tấm 2012 là 2 viên bất kỳ cấp 3 ra Ngoại công % vũ khí cấp 3
            Assert.AreEqual(686, BatQuai.PF.Length); Assert.AreEqual(639, BatQuai.PF.Count(f => f.P > 0));
            var f0 = BatQuai.PF[BatQuai.PfIdx(BatQuai.PfKey(2012))]; Assert.AreEqual((368, 2, 3), (f0.Attr, f0.Pos, f0.Lv)); CollectionAssert.AreEqual(new[] { -1, -1, 3, 2 }, f0.Need);
            Assert.AreEqual(BatQuai.PfIdx(BatQuai.PfKey(2012)), BatQuai.PfFor(368, 2, 3));
            Assert.IsTrue(BatQuai.PfOfLevel(5).All(k => BatQuai.PF[k].Lv == 5 && BatQuai.PF[k].P > 0) && BatQuai.PfOfLevel(5).Count > 0);
            // Đổi chỉ định phối phương: tRandNum từ dòng 22, giá cấp × tỉ trọng
            Assert.AreEqual(109, BatQuai.PF_PICK.GetLength(0)); Assert.IsTrue(Enumerable.Range(0, 109).Any(k => BatQuai.PfPickCost(k, 6) > 0));
            Assert.AreEqual("Thiên Nguyên Thạch (Hạ)", ItemLooks.Goods("thien_nguyen_thach_ha").Name); Assert.AreEqual("jx2goods:356", ItemLooks.Goods("thien_nguyen_thach_ha").Art);
            Assert.AreEqual("jx2goods:358", ItemLooks.Goods(BatQuai.THIEN_CO_TOAN).Art); Assert.AreEqual("jx2goods:434", ItemLooks.Goods(BatQuai.VAN_BAO_DO).Art);
            StringAssert.StartsWith("Linh thạch (Khảm) phối phương cấp 3", ItemLooks.Goods(BatQuai.PfKey(2012)).Name); StringAssert.Contains("Công thức", Shops.UseLine(BatQuai.PfKey(2012), false));
            // Cấp lượt theo cấp nhân vật: sư môn lần 5, chiến trường Nhạn Môn Quan
            Assert.AreEqual((1, 1), BatQuai.SectPfSpan(20)); Assert.AreEqual((1, 5), BatQuai.SectPfSpan(79)); Assert.AreEqual((2, 5), BatQuai.SectPfSpan(100)); Assert.AreEqual((0, 0), BatQuai.SectPfSpan(101));
            Assert.AreEqual((1, 4), BatQuai.BattleSpan(70)); Assert.AreEqual((2, 5), BatQuai.BattleSpan(90)); Assert.AreEqual((0, 0), BatQuai.BattleSpan(110));
        }

        [Test]
        public void MuaVaRutNguyenThach()
        {
            Need();
            var g = Hero(); var c = g.C; c.Money = TrangBiBo.Money(1000);
            // Chủ tiệm tạp hóa bán Nguyên Thạch: Hạ 10 lượng, Trung 1 vàng, Thượng 100 vàng
            Stand(g, "jx350_02"); double m0 = c.Money;
            Assert.IsTrue(g.BqNtBuy("jx350_02", "thien_nguyen_thach_ha", 1), g.BqNtBuyWhy("jx350_02", "thien_nguyen_thach_ha", 1));
            Assert.AreEqual(m0 - TrangBiBo.Money(0.1), c.Money, 1e-6); Assert.AreEqual(1, Have(g, "thien_nguyen_thach_ha"));
            StringAssert.Contains("Chủ tiệm tạp hóa", g.BqNtBuyWhy("jx350_cdb", "thien_nguyen_thach_ha", 1));
            // Đồ thường: dòng 1 Sinh lực cấp 4 ở mũ rút bằng Thiên Nguyên Thạch (Hạ); giá trị 7000 thì chắc chắn
            var it = new Item { Id = c.NextId++, Slot = "helm", Lvl = 60, Q = 2, Dur = 100, DurMax = 100, Affix = new List<Affix> { new Affix { K = "hp", V = 200, J = "11", L = 4 }, new Affix { K = "pdef", V = 10, J = "13", L = 5 } } };
            c.Bag.Add(it); var st = new[] { "thien_nguyen_thach_ha", null, null };
            Assert.AreEqual(11, Game.BqLineOf(it, 1).Row.Id); Assert.AreEqual(4, Game.BqLineOf(it, 1).Lv);
            StringAssert.Contains("Công Dã", g.BqRutWhy(it, st));
            Stand(g, "jx350_cdb");
            StringAssert.Contains("Dòng 2 cần Địa", g.BqRutWhy(it, new[] { null, "thien_nguyen_thach_ha", null }));
            var add = Full(g); m0 = c.Money;
            Assert.IsTrue(g.BqRut(it, st, add), g.BqRutWhy(it, st, add));
            Assert.IsFalse(c.Bag.Contains(it), "rút được thì món gốc mất"); Assert.AreEqual(0, Have(g, "thien_nguyen_thach_ha")); Assert.AreEqual(0, Have(g, BatQuai.XICH_THIET));
            Assert.AreEqual(m0 - TrangBiBo.Money(0.01), c.Money, 1e-6);
            var got = BatQuai.BagOwned(c.Mats).Select(BatQuai.StoneOf).Single(); Assert.AreEqual((11, 0, 4), (got.Id, got.Part, got.Lv));
            Assert.That(got.Lk, Is.InRange(BatQuai.Row(11, 0).LkMin[3], BatQuai.Row(11, 0).LkMax[3]));
            // Cấp dòng quá cấp tối đa của viên
            var it2 = new Item { Id = c.NextId++, Slot = "helm", Lvl = 60, Q = 2, Dur = 100, DurMax = 100, Affix = new List<Affix> { new Affix { K = "hp", V = 300, J = "11", L = 6 } } };
            c.Bag.Add(it2); Give(g, "thien_nguyen_thach_ha");
            StringAssert.Contains("tới cấp 4", g.BqRutWhy(it2, new[] { "thien_nguyen_thach_ha", null, null }));
            // Trang bị Bát Quái chỉ dùng Thiên Cơ Toàn
            var bq = BqItem(g, "phoi_bq_helm", BatQuai.LI, 5); StringAssert.Contains("Thiên Cơ Toàn", g.BqRutWhy(bq, new[] { "thien_nguyen_thach_ha", null, null }));
        }

        [Test]
        public void ThienCoToan()
        {
            Need();
            var g = Hero(); var c = g.C; c.Money = TrangBiBo.Money(1000); Stand(g, "jx350_cdb");
            var it = BqItem(g, "phoi_bq_helm", BatQuai.LI, 5); bool y1 = BatQuai.Yang(it.Hao[0].Lk);
            StringAssert.Contains("Cần Thiên Cơ Toàn", g.BqDrillWhy(it, 1, false));
            Give(g, BatQuai.THIEN_CO_TOAN, 2); StringAssert.Contains("Thiên Cơ đồ", g.BqDrillWhy(it, 1, true));
            Give(g, BatQuai.THIEN_CO_DO, 1);
            // Có Thiên Cơ đồ: được viên của hào 1 (giữ Âm, Dương), món trở về chưa khảm
            Assert.IsTrue(g.BqDrill(it, 1, true, Full(g)), g.BqDrillWhy(it, 1, true));
            Assert.IsTrue(c.Bag.Contains(it)); Assert.IsNull(it.Hao); Assert.IsNull(it.Kh); Assert.AreEqual(0, it.Affix.Count); Assert.AreEqual(120, it.Lk);
            var s = BatQuai.BagOwned(c.Mats).Select(BatQuai.StoneOf).Single(); Assert.AreEqual((11, 0, 5), (s.Id, s.Part, s.Lv)); Assert.AreEqual(y1, s.Yang);
            Assert.AreEqual(1, Have(g, BatQuai.THIEN_CO_TOAN)); Assert.AreEqual(0, Have(g, BatQuai.THIEN_CO_DO));
            // Không Thiên Cơ đồ: món mất; món đang mặc hay đã hợp bộ thì không lấy được
            var it2 = BqItem(g, "phoi_bq_helm", BatQuai.KUN, 5);
            g.Equip(it2); StringAssert.Contains("hành trang", g.BqDrillWhy(it2, 2, false)); g.Unequip("helm");
            Assert.IsTrue(g.BqDrill(it2, 2, false, Full(g)), g.BqDrillWhy(it2, 2, false)); Assert.IsFalse(c.Bag.Contains(it2));
        }

        [Test]
        public void PhoiPhuongHopThanh()
        {
            Need();
            var g = Hero(); var c = g.C; Stand(g, "jx350_cdb"); Assert.IsTrue(g.BqDinhGive());
            // Lượt phối phương: lấy tấm cấp 3, nâng 3 lượt cấp 1 ra 1 cấp 2, đổi chỉ định cấp 6
            c.Mats[BatQuai.PfDinhKey(3)] = 2; c.Mats[BatQuai.PfDinhKey(1)] = 3;
            Assert.IsTrue(g.BqPfTake(3, 1), g.BqPfTakeWhy(3, 1)); Assert.AreEqual(1, g.BqPfLuot(3));
            Assert.AreEqual(3, BatQuai.PF[BatQuai.PfIdx(BatQuai.PfOwned(c.Mats).Single())].Lv);
            Assert.IsTrue(g.BqPfUp(1, 1), g.BqPfUpWhy(1, 1)); Assert.AreEqual(0, g.BqPfLuot(1)); Assert.AreEqual(1, g.BqPfLuot(2));
            int k6 = Enumerable.Range(0, BatQuai.PF_PICK.GetLength(0)).First(k => BatQuai.PfPickCost(k, 6) > 0); double cost = BatQuai.PfPickCost(k6, 6);
            c.Mats[BatQuai.PfDinhKey(6)] = cost - 1; StringAssert.Contains("không đủ", g.BqPfPickWhy(k6, 6)); c.Mats[BatQuai.PfDinhKey(6)] = cost;
            Assert.IsTrue(g.BqPfPick(k6, 6), g.BqPfPickWhy(k6, 6)); Assert.AreEqual(0, g.BqPfLuot(6)); Assert.AreEqual(2, BatQuai.PfOwned(c.Mats).Count);
            // Hợp thành theo tấm 2012: 2 viên bất kỳ cấp 3 ra Ngoại công % vũ khí cấp 3, trừ tấm và viên
            int k = BatQuai.PfIdx(BatQuai.PfKey(2012));
            StringAssert.Contains("tấm phối phương", g.BqMakeWhy(k));
            Give(g, BatQuai.PfKey(2012)); Give(g, St(11, 0, 3, 8), 1); StringAssert.Contains("Chưa đủ", g.BqMakeWhy(k));
            Give(g, St(11, 0, 3, 8), 2);
            Assert.IsTrue(g.BqMake(k), g.BqMakeWhy(k)); Assert.AreEqual(0, Have(g, BatQuai.PfKey(2012))); Assert.AreEqual(0, Have(g, St(11, 0, 3, 8)));
            var made = BatQuai.BagOwned(c.Mats).Select(BatQuai.StoneOf).Single(); Assert.AreEqual((368, 2, 3), (made.Id, made.Part, made.Lv));
            // Công thức không cần tấm (lingshipeifang dòng 42 tới 48): 2 viên bất kỳ cấp 1 ra 1 viên ngẫu nhiên cấp 1
            int kr = Enumerable.Range(0, BatQuai.PF.Length).First(i => BatQuai.PF[i].P == 0 && BatQuai.PF[i].Attr < 0 && BatQuai.PF[i].Lv == 1);
            Give(g, St(11, 0, 1, 2), 2); Assert.IsTrue(g.BqMake(kr), g.BqMakeWhy(kr));
            Assert.AreEqual(2, BatQuai.BagOwned(c.Mats).Count); Assert.IsTrue(BatQuai.BagOwned(c.Mats).Select(BatQuai.StoneOf).Any(x => x.Lv == 1));
        }

        [Test]
        public void NguonLuot()
        {
            Need();
            var g = Hero(); var c = g.C;
            // Túi Bảo Thạch: 1 lượt Linh thạch (Khảm) cấp 1 tới 7; Vạn Bảo đồ: 1 lượt phối phương cấp 4 tới 7
            Give(g, BatQuai.TUI_BAO_THACH, 1); Give(g, BatQuai.VAN_BAO_DO, 1);
            Assert.IsTrue(g.UseGoods(BatQuai.TUI_BAO_THACH), g.UseGoodsWhy(BatQuai.TUI_BAO_THACH)); Assert.AreEqual(1, Enumerable.Range(1, 7).Sum(l => g.BqLuot(l)));
            Assert.IsTrue(g.UseGoods(BatQuai.VAN_BAO_DO), g.UseGoodsWhy(BatQuai.VAN_BAO_DO)); Assert.AreEqual(1, Enumerable.Range(4, 4).Sum(l => g.BqPfLuot(l)));
            // Việc sư môn lần thứ 5 trong ngày: 1 phối phương cấp 2 tới 5 (cấp 90)
            var e = g.SectEnvoy(); Stand(g, e.Id); var sm = g.Sumon; sm.Day = Economy.DayOf(c.Epoch); sm.Today = 4;
            sm.Task.On = true; sm.Task.Need = 1; sm.Task.N = 1;
            double pf0 = Enumerable.Range(1, 7).Sum(l => g.BqPfLuot(l));
            Assert.IsTrue(g.TurnInSectTask()); Assert.AreEqual(5, sm.Today); Assert.AreEqual(pf0 + 1, Enumerable.Range(2, 4).Sum(l => g.BqPfLuot(l)) + g.BqPfLuot(1) + g.BqPfLuot(6) + g.BqPfLuot(7));
            sm.Task.On = true; sm.Task.N = 1; Assert.IsTrue(g.TurnInSectTask()); Assert.AreEqual(pf0 + 1, Enumerable.Range(1, 7).Sum(l => g.BqPfLuot(l)), "chỉ lần thứ 5");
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

        [Test]
        public void SatThuDuongPhoiPhuong()
        {
            // KH_LingShiPF_Award: 7 rương đầu của đợt luôn được; sau đó ⌊p·2/3⌋, ⌊p/2⌋, ⌊p/4⌋ với p = 30, 50, 100 theo loại rương; cấp 1–5, từ cấp 80 là 2–5
            for (int t = SatThu.HC; t <= SatThu.LDC; t++) for (int o = 0; o < 7; o++) Assert.AreEqual(100, BatQuai.StdPfP(t, o));
            CollectionAssert.AreEqual(new double[] { 20, 33, 66 }, new[] { SatThu.HC, SatThu.PDC, SatThu.LDC }.Select(t => BatQuai.StdPfP(t, 7)));
            CollectionAssert.AreEqual(new double[] { 20, 33, 66 }, new[] { SatThu.HC, SatThu.PDC, SatThu.LDC }.Select(t => BatQuai.StdPfP(t, 11)));
            CollectionAssert.AreEqual(new double[] { 15, 25, 50 }, new[] { SatThu.HC, SatThu.PDC, SatThu.LDC }.Select(t => BatQuai.StdPfP(t, 12)));
            CollectionAssert.AreEqual(new double[] { 7, 12, 25 }, new[] { SatThu.HC, SatThu.PDC, SatThu.LDC }.Select(t => BatQuai.StdPfP(t, 18)));
            Assert.AreEqual((1, 5), BatQuai.StdPfSpan(79)); Assert.AreEqual((2, 5), BatQuai.StdPfSpan(80));

            // Vào Sát Thủ Đường, hạ ba boss đầu đợt, mở ba rương (rương 1 tới 3 của đợt): mỗi rương chắc chắn 1 phối phương cấp 2–5 (cấp 85)
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 5);
            Assert.IsTrue(g.TestBoost("vodang", "jx15")); c.Lvl = 85; g.Refresh();
            var (sk, lv) = SatThu.TopSkill(15); c.Skills[sk] = lv; c.Money = 1e9;
            var n = World.Npc(SatThu.NPC_STD); Assert.IsNotNull(n); g.Enter(n.Map, new Pt(n.X + 1, n.Y)); g.Tick(0.05); g.Events.Clear();
            c.Epoch = new System.DateTimeOffset(2026, 12, 28, 12, 25, 0, System.TimeSpan.FromHours(7)).ToUnixTimeMilliseconds();
            Assert.IsTrue(g.EnterStd(), g.StdWhy());
            c.Epoch += 5 * 60000; g.Tick(0.05); Assert.AreEqual("play", g.Dungeon.Std.Phase);
            foreach (var kv in g.Dungeon.Std.Kind.ToList()) if (kv.Value != SatThu.KB) g.Mobs.Find(x => x.Id == kv.Key).Hp = 0;
            g.Tick(0.05); Assert.AreEqual(3, g.Dungeon.Std.Chest.Count);
            double Pf() { double s = 0; for (int l = 1; l <= 7; l++) s += g.BqPfLuot(l); return s; }
            Assert.AreEqual(0, Pf()); Assert.IsFalse(g.BqHasDinh, "không cần mang Tụ Linh Đỉnh như server");
            foreach (var id in g.Dungeon.Std.Chest.Keys.ToList())
            {
                var ch = g.Mobs.Find(x => x.Id == id); g.Player.X = g.Player.Px = ch.X + 0.5; g.Player.Y = g.Player.Py = ch.Y; g.Events.Clear();
                double before = Pf();
                Assert.IsTrue(g.StdOpen(id), g.StdOpenWhy(id)); Assert.AreEqual(before + 1, Pf(), "rương trong 7 rương đầu luôn có phối phương");
                Assert.IsTrue(g.Events.Exists(e => e is LogEvent l && l.Text.StartsWith("Sát Thủ Đường: nhận 1 Linh thạch (Khảm) phối phương cấp")), "thiếu dòng nhật ký");
            }
            Assert.AreEqual(3, c.Mats[SatThu.K_STD_OPEN]);
            Assert.AreEqual(0, g.BqPfLuot(1), "từ cấp 80 không ra phối phương cấp 1"); Assert.AreEqual(0, g.BqPfLuot(6) + g.BqPfLuot(7));
        }

        [Test]
        public void BoVaoDinh()
        {
            Need();
            var g = Hero(); var c = g.C;
            // Bỏ hết 5 viên cấp 4 (2 khóa, 3 thường) một lần qua UseGoodsN như nút Bỏ hết của thẻ đỉnh: đủ 5 lượt, hết viên, một dòng nhật ký
            Give(g, LatVat.Nt(4), 2, true); Give(g, LatVat.Nt(4), 3); g.Events.Clear();
            Assert.AreEqual(5, g.UseGoodsN(LatVat.Nt(4), 99)); Assert.AreEqual(5, g.BqLuot(4)); Assert.AreEqual(0, Have(g, LatVat.Nt(4)));
            Assert.AreEqual(1, g.Events.Count(e => e is LogEvent)); StringAssert.Contains("5 viên cấp 4", g.BqLastText);
            // Bỏ 1: trừ viên khóa trước
            Give(g, LatVat.Nt(2), 1, true); Give(g, LatVat.Nt(2), 2);
            Assert.AreEqual(1, g.UseGoodsN(LatVat.Nt(2), 1)); Assert.AreEqual(1, g.BqLuot(2));
            Assert.AreEqual(0, g.GoodsHave(LatVat.Nt(2), true)); Assert.AreEqual(2, g.GoodsHave(LatVat.Nt(2), false));
            // Linh Thạch bao cấp 7 cộng lượt cấp 7; Túi Bảo Thạch, Vạn Bảo đồ cũng bỏ được qua UseGoodsN (lượt cấp ngẫu nhiên)
            Give(g, BatQuai.BAO7, 2); Assert.AreEqual(2, g.UseGoodsN(BatQuai.BAO7, 2)); Assert.AreEqual(2, g.BqLuot(7));
            double Sum(System.Func<int, double> f) { double s = 0; for (int lv = 1; lv <= 7; lv++) s += f(lv); return s; }
            double lt = Sum(g.BqLuot), pf = Sum(g.BqPfLuot);
            Give(g, BatQuai.TUI_BAO_THACH, 2); Assert.AreEqual(2, g.UseGoodsN(BatQuai.TUI_BAO_THACH, 2)); Assert.AreEqual(lt + 2, Sum(g.BqLuot));
            Give(g, BatQuai.VAN_BAO_DO, 1); Assert.AreEqual(1, g.UseGoodsN(BatQuai.VAN_BAO_DO, 5)); Assert.AreEqual(pf + 1, Sum(g.BqPfLuot));
            // Không có viên thì có lý do, không bỏ được; không cần mang đỉnh như server
            Assert.IsFalse(g.BqHasDinh); StringAssert.Contains("Không có", g.UseGoodsWhy(LatVat.Nt(5))); Assert.AreEqual(0, g.UseGoodsN(LatVat.Nt(5), 1));
            // Mọi món của khối Bỏ vào đỉnh đều có nút Dùng (UseGoodsN), không có Linh thạch (Khảm)
            foreach (var id in BatQuai.DINH_SRC) { Assert.IsTrue(Shops.Usable(id), id); Assert.IsNull(BatQuai.StoneOf(id), id); }
            Assert.AreEqual(10, BatQuai.DINH_SRC.Distinct().Count());
        }

        [Test]
        public void BoHaoThachVaoDinh()
        {
            Need();
            var g = Hero(); var c = g.C;
            // Viên lấy ra từ đỉnh là viên không khóa; cần mang đỉnh mới bỏ lại được
            c.Mats[BatQuai.DinhKey(3)] = 3; Give(g, BatQuai.DINH, 1, true);
            Assert.IsNotNull(g.BqTake(3, 3)); Assert.AreEqual(0, g.BqLuot(3));
            var keys = BatQuai.BagOwned(c.Mats); Assert.IsTrue(keys.Count >= 1); string k0 = keys[0]; double h0 = g.GoodsHave(k0, false);
            Assert.AreEqual(3, g.BqStoneCount(3, false)); Assert.AreEqual(0, g.BqStoneCount(3, true));
            Give(g, BatQuai.DINH, 0, true); StringAssert.Contains("Tụ Linh Đỉnh", g.BqPutWhy(k0, 1)); StringAssert.Contains("Tụ Linh Đỉnh", g.BqPutLvWhy(3, 1));
            Give(g, BatQuai.DINH, 1, true);
            // Bỏ một viên đúng khóa: viên mất, cộng 1 lượt đúng cấp của viên, một dòng nhật ký
            g.Events.Clear();
            Assert.IsNull(g.BqPutWhy(k0, 1)); Assert.IsTrue(g.BqPut(k0, 1));
            Assert.AreEqual(1, g.BqLuot(3)); Assert.AreEqual(h0 - 1, g.GoodsHave(k0, false)); Assert.AreEqual(1, g.Events.Count(e => e is LogEvent));
            // Bỏ hết theo cấp: mọi viên cấp 3 không khóa, một dòng nhật ký
            g.Events.Clear();
            Assert.IsNull(g.BqPutLvWhy(3, 2)); Assert.IsTrue(g.BqPutLv(3, 2));
            Assert.AreEqual(3, g.BqLuot(3)); Assert.AreEqual(0, g.BqStoneCount(3, false)); Assert.AreEqual(0, BatQuai.BagOwned(c.Mats).Count);
            Assert.AreEqual(1, g.Events.Count(e => e is LogEvent)); StringAssert.Contains("2 Linh thạch (Khảm) cấp 3", g.BqLastText);
            // Viên khóa không bỏ được (lấy ra sẽ thành viên không khóa): cả khóa có tiền tố k_, cả theo cấp; không đổi gì
            Give(g, k0, 2, true);
            Assert.AreEqual(BatQuai.PUT_LOCKED, g.BqPutWhy(k0, 1)); Assert.AreEqual(BatQuai.PUT_LOCKED, g.BqPutWhy(Shops.MatKey(k0, true), 1));
            Assert.AreEqual(BatQuai.PUT_LOCKED, g.BqPutLvWhy(3, 1)); Assert.AreEqual(2, g.BqStoneCount(3, true));
            Assert.IsFalse(g.BqPut(k0, 1)); Assert.IsFalse(g.BqPutLv(3, 1)); Assert.AreEqual(3, g.BqLuot(3)); Assert.AreEqual(2, g.GoodsHave(k0, true));
            // Không có viên, vượt số viên không khóa, không phải Linh thạch (Khảm), số lượng sai
            Give(g, k0, 1); StringAssert.Contains("Chỉ có 1", g.BqPutWhy(k0, 2)); StringAssert.Contains("Chỉ có 1", g.BqPutLvWhy(3, 2));
            StringAssert.Contains("Không có Linh thạch (Khảm) cấp 5", g.BqPutLvWhy(5, 1));
            var other = BatQuai.StoneKey(BatQuai.Pickable(0, 2)[0].Id, 0, 2, BatQuai.Pickable(0, 2)[0].LkMin[1]);
            StringAssert.Contains("Không có", g.BqPutWhy(other, 1));
            Assert.AreEqual("Không phải Linh thạch (Khảm).", g.BqPutWhy(LatVat.Nt(3), 1)); Assert.AreEqual("Số lượng không hợp lệ.", g.BqPutWhy(k0, 0.5));
            Assert.AreEqual(1, g.BqStoneCount(3, false)); Assert.AreEqual(2, g.BqStoneCount(3, true));
        }

        [Test]
        public void NguonDinh()
        {
            // Dòng nhắc nguồn ở thẻ đỉnh khớp dữ liệu: Linh Thạch Nguyên Thạch có trong bảng Bảo Rương Thiên Âm Tinh Lực của Địa Huyền Cung và bảo rương
            // Boss Đại Hoàng Kim Lương Sơn; Ngự Các bán Linh Thạch bao cấp 7, Túi Bảo Thạch, Vạn Bảo đồ
            Assert.IsTrue(DiaHuyenCungCardsGen.TABLES[DiaHuyenCung.JINGLI_TABLE].Any(x => LatVat.NtLv(x.Id) > 0));
            Assert.IsTrue(HoangKimGen.A.Concat(HoangKimGen.B).Any(r => r.Item != null && LatVat.NtLv(r.Item.Id) > 0));
            StringAssert.Contains(DiaHuyenCung.JINGLI_NAME, BatQuai.DINH_SRC_HINT); StringAssert.Contains("Địa Huyền Cung", BatQuai.DINH_SRC_HINT);
            var ngu = Shops.ALL.First(s => s.Id == Shops.NGU_CAC).Goods.Select(x => x.Id).ToList();
            foreach (var id in new[] { BatQuai.BAO7, BatQuai.TUI_BAO_THACH, BatQuai.VAN_BAO_DO })
            {
                Assert.Contains(id, ngu); StringAssert.Contains(ItemLooks.Goods(id).Name, BatQuai.DINH_SRC_HINT);
            }
        }

        [Test]
        public void TuiLinhThachTuChon()
        {
            // Bảy túi cấp 1 tới 7 ở Ngự Các mục Linh Khí: 3, 8, 25, 70, 150, 400, 750 linh thạch, khóa gấp 6 (chủ dự án chốt 31/12/2026); phôi giảm 70% còn 90
            var nc = Shops.Of(Shops.NGU_CAC); var nk = Shops.Of(Shops.NGU_CAC_KHOA);
            for (int i = 0; i < 7; i++)
            {
                string b = BatQuai.TC_BAG[i]; Assert.AreEqual(i + 1, BatQuai.TcLv(b)); Assert.AreEqual(Shops.LINH_KHI, Shops.NguCacTab(b));
                Assert.AreEqual(new[] { 3.0, 8, 25, 70, 150, 400, 750 }[i], Shops.Good(nc, b).Price); Assert.AreEqual(Shops.Good(nc, b).Price * 6, Shops.Good(nk, b).Price);
                Assert.AreEqual("Túi Linh thạch tự chọn cấp " + (i + 1), ItemLooks.Goods(b).Name); Assert.IsTrue(BatQuai.IsGoods(b));
            }
            Assert.AreEqual(90, Shops.Good(nc, BatQuai.PHOI[0].Id).Price); Assert.AreEqual(540, Shops.Good(nk, BatQuai.PHOI_LE[0]).Price);
            Assert.AreEqual(0, BatQuai.TcLv(BatQuai.BAO7));
            // Mua bằng linh thạch khóa: túi khóa; mở chọn Sinh lực (mã 11) ở đầu, Dương: viên cấp 7 khóa, linh khí lẻ trong khoảng của dòng
            var g = Hero(); var c = g.C; c.LsK = 100000;
            Assert.IsTrue(g.BuyGoods(Shops.NGU_CAC_KHOA, BatQuai.TC_BAG[6], 1)); Assert.AreEqual(1, g.GoodsHave(BatQuai.TC_BAG[6], true));
            Assert.IsNotNull(g.UseGoodsWhy(BatQuai.TC_BAG[6]), "không mở bằng nút Dùng chung, phải chọn ở thẻ túi");
            var row = BatQuai.Row(11, 0); Assert.IsNotNull(row); Assert.IsTrue(BatQuai.TcRows(0, 7).Contains(row));
            Assert.IsNull(g.BqTcWhy(BatQuai.TC_BAG[6], 0, 11, true), g.BqTcWhy(BatQuai.TC_BAG[6], 0, 11, true));
            Assert.IsTrue(g.BqTcOpen(BatQuai.TC_BAG[6], 0, 11, true)); Assert.AreEqual(0, Have(g, BatQuai.TC_BAG[6]));
            var keys = BatQuai.BagOwned(c.Mats); Assert.AreEqual(1, keys.Count); var st = BatQuai.StoneOf(keys[0]);
            Assert.AreEqual(11, st.Id); Assert.AreEqual(0, st.Part); Assert.AreEqual(7, st.Lv); Assert.IsTrue(st.Yang, "đúng Dương đã chọn");
            Assert.That(st.Lk, Is.InRange(row.LkMin[6], row.LkMax[6])); Assert.AreEqual(1, g.GoodsHave(keys[0], true), "túi khóa thì viên khóa");
            StringAssert.StartsWith("Mở Túi Linh thạch tự chọn cấp 7: nhận Dương", g.BqLastText);
            // Âm, nhiều lần: linh khí luôn chẵn, luôn trong khoảng; hết túi thì báo
            Give(g, BatQuai.TC_BAG[2], 20);
            for (int i = 0; i < 20; i++) Assert.IsTrue(g.BqTcOpen(BatQuai.TC_BAG[2], 0, 11, false));
            foreach (var k in BatQuai.BagOwned(c.Mats)) { var s = BatQuai.StoneOf(k); if (s.Lv != 3) continue; Assert.IsFalse(s.Yang); Assert.That(s.Lk, Is.InRange(row.LkMin[2], row.LkMax[2])); Assert.AreEqual(0, g.GoodsHave(k, true), "túi không khóa thì viên không khóa"); }
            StringAssert.Contains("Không có", g.BqTcWhy(BatQuai.TC_BAG[2], 0, 11, false));
            // Dòng không có ở ô đó, hay chưa tới cấp tối thiểu, hay không có viên đúng chẵn lẻ thì từ chối
            Give(g, BatQuai.TC_BAG[0], 1);
            Assert.IsNotNull(g.BqTcWhy(BatQuai.TC_BAG[0], 0, 999999, true)); Assert.IsNotNull(g.BqTcWhy(BatQuai.BAO7, 0, 11, true));
            foreach (var r in BatQuai.ROWS)
                for (int lv = 1; lv <= 7; lv++)
                    foreach (bool y in new[] { false, true })
                        if (r.Has(lv) && lv >= r.MinLv && !BatQuai.LkCan(r, lv, y)) Assert.AreEqual(r.LkMin[lv - 1], r.LkMax[lv - 1], "chỉ thiếu chẵn lẻ khi khoảng chỉ có một số");
            var hi = BatQuai.ROWS.FirstOrDefault(r => r.MinLv > 1);
            if (hi != null) StringAssert.Contains("không có Linh thạch (Khảm) cấp 1", g.BqTcWhy(BatQuai.TC_BAG[0], hi.Part, hi.Id, true));
        }

        [Test]
        public void MaiDoVo()
        {
            // Ma Đao Thạch với vũ khí [Vô]: khoảng mài và lần mài theo mẫu nhân VO_K (Items.KnifeBase), không rơi về lực công của món thường cùng mẫu
            Need();
            var g = Hero(); var c = g.C; c.LsT = 100000; c.Money = 1e12; g.CombatT = 99;
            string id = BatQuai.PHOI_VO.First(x => Jx2Items.Get(BatQuai.PhoiTpl(x, c.Gender))?.Slot == "weapon");
            var w = Phoi(g, id); var t = Jx2Items.Get(w.T); Assert.IsTrue(BatQuai.IsVo(w)); Assert.Greater(t.PMax, 0);
            var rg = Game.KnifeRange(w).Value; var s = Items.Jx2Of(w);
            Assert.That(s.PMin, Is.InRange(rg.Lo.PMin, rg.Hi.PMin)); Assert.That(s.PMax, Is.InRange(rg.Lo.PMax, rg.Hi.PMax));
            Assert.Greater(rg.Hi.PMax, Items.KnifeSpan(t.PMax).Hi, "cao nhất của đồ [Vô] trên mức món thường");
            var sp = Items.KnifeSpan(System.Math.Round(t.PMax * BatQuai.VO_K));
            Give(g, MonPhoBan.MDT_1, 50, true);
            for (int i = 0; i < 20; i++)
            {
                Assert.IsTrue(g.Knife(w), g.KnifeWhy(w));
                Assert.That(w.PMax, Is.InRange(sp.Lo, sp.Hi)); Assert.LessOrEqual(w.PMin, w.PMax); Assert.IsTrue(BatQuai.IsVo(w));
            }
        }

        [Test]
        public void ThaoVienKhongMat()
        {
            // Tháo Linh thạch (Khảm) ở Công Dã (chủ dự án chốt 03/01/2027): mọi hào, cả viên cấp 8 và hào 4 của đồ [Vô], miễn phí, không thất bại, món
            // còn nguyên, viên về hành trang (khóa) đúng mã, vị trí, cấp, linh khí; dòng của viên rời món; khảm lại được
            Need();
            var g = Hero(); var c = g.C; c.LsT = 100000;
            var armor = Phoi(g, BatQuai.PHOI_VO[1]);
            Kham(g, armor, (11, 8, 60), (340, 8, 60), (341, 8, 61));
            Kham(g, armor, (348, 8, 59));
            Assert.IsTrue(BatQuai.VoFull(armor));
            Assert.IsNotNull(g.BqUnsetWhy(armor, 4), "phải đứng gần Công Dã");
            Stand(g, "jx350_cdb");
            double money = c.Money, lst = c.LsT; var hp0 = armor.Affix.Where(x => x.K == "hp").Sum(x => x.V);
            Assert.AreEqual(520, hp0, 1e-9);
            // Hào 4 (viên cấp 8) tháo được
            Assert.IsTrue(g.BqUnset(armor, 4), g.BqUnsetWhy(armor, 4));
            Assert.AreEqual(1, g.GoodsHave(St(348, 1, 8, 59), true), "viên về hành trang, bản khóa");
            Assert.AreEqual(3, BatQuai.HaoN(armor)); Assert.IsFalse(BatQuai.VoFull(armor)); Assert.IsTrue(c.Bag.Contains(armor), "món còn nguyên");
            Assert.AreEqual(money, c.Money); Assert.AreEqual(lst, c.LsT); Assert.AreEqual(4, armor.Q, "đồ [Vô] giữ phẩm Thần binh");
            // Hào 1 (Sinh lực +520): dòng của viên rời món
            Assert.IsTrue(g.BqUnset(armor, 1), g.BqUnsetWhy(armor, 1));
            Assert.AreEqual(0, armor.Affix.Where(x => x.K == "hp").Sum(x => x.V), 1e-9, "dòng Sinh lực rời món");
            Assert.AreEqual(1, g.GoodsHave(St(11, 1, 8, 60), true));
            // Khảm lại viên vừa tháo
            Assert.IsNull(g.BqInsertWhy(armor, Shops.MatKey(St(11, 1, 8, 60), true)), g.BqInsertWhy(armor, Shops.MatKey(St(11, 1, 8, 60), true)));
            Assert.IsTrue(g.BqInsert(armor, Shops.MatKey(St(11, 1, 8, 60), true)));
            Assert.AreEqual(520, armor.Affix.Where(x => x.K == "hp").Sum(x => x.V), 1e-9);
            // Món đang mặc cũng tháo được
            g.Equip(armor); Assert.AreSame(armor, c.Equip["armor"], "mặc vào");
            Assert.IsNull(g.BqUnsetWhy(armor, 1), g.BqUnsetWhy(armor, 1));
            Assert.IsTrue(g.BqUnset(armor, 1)); Assert.AreSame(armor, c.Equip["armor"], "tháo khi đang mặc, món vẫn mặc");
        }

        [Test]
        public void DoVo()
        {
            // Đồ [Vô] và viên cấp 8 (chủ dự án chốt 02/01/2027)
            Need();
            var g = Hero(); var c = g.C; c.LsT = 100000;
            Assert.AreEqual(15, BatQuai.PHOI_VO.Length); Assert.AreEqual(Shops.LINH_KHI, Shops.NguCacTab(BatQuai.PHOI_VO[0])); Assert.AreEqual(Shops.LINH_KHI, Shops.NguCacTab(BatQuai.TC8));
            Assert.AreEqual(5000, Shops.Good(Shops.Of(Shops.NGU_CAC), BatQuai.PHOI_VO[1]).Price); Assert.AreEqual(5000, Shops.Good(Shops.Of(Shops.NGU_CAC), BatQuai.TC8).Price);
            var armor = Phoi(g, BatQuai.PHOI_VO[1]);
            Assert.IsTrue(BatQuai.IsVo(armor)); Assert.AreEqual(240, armor.Lk); Assert.AreEqual(4, armor.Q, "phẩm Thần binh");
            StringAssert.StartsWith("[Vô] ", Items.ItemName(armor)); StringAssert.StartsWith("[Vô] ", ItemLooks.Goods(BatQuai.PHOI_VO[1]).Name);
            // Chỉ số gốc gấp 1,22 món cùng mẫu cùng hạt (FromTpl gieo theo id món)
            var same = Items.FromTpl(Jx2Items.Get(BatQuai.PhoiTpl(BatQuai.PHOI_VO[1], c.Gender)), armor.Id, c.Sect);
            Assert.Greater(same.PDef, 0); Assert.AreEqual(System.Math.Round(same.PDef * 1.22), armor.PDef); Assert.AreEqual(System.Math.Round(same.MDef * 1.22), armor.MDef);

            // Cấp 8: mức cao nhất cấp 7 nhân 1,3 (Sinh lực cấp 7 tối đa 400 thành 520), luôn tối đa
            var hp = Jx2Attrs.Get("11"); Assert.AreEqual((520.0, 520.0), BatQuai.Range(hp, 0, 8)); Assert.AreEqual(520, BatQuai.Live(hp, 8, 0).Single(x => x.K == "hp").V, 1e-9);
            // Tốc độ xuất chiêu cấp 8 tối đa 30% (không phải 33)
            Assert.AreEqual((30.0, 30.0), BatQuai.Range(Jx2Attrs.Get("371"), 0, 8));
            // Viên cấp 8: dòng có ở nhiều ô khảm được cả ô khác (348 có ở mão, vũ khí, khảm vào y phục); dòng chỉ có ở một ô chỉ ra đúng ô đó
            // (371 Tốc độ xuất chiêu chỉ ở mão, 368 Ngoại công % chỉ ở vũ khí); linh khí 50–80
            Assert.IsNull(BatQuai.Row(348, 1)); Assert.IsNotNull(BatQuai.StoneOf(St(348, 1, 8, 60)));
            Assert.IsNull(BatQuai.StoneOf(St(368, 1, 8, 60))); Assert.IsNotNull(BatQuai.StoneOf(St(368, 2, 8, 60)));
            Assert.IsNull(BatQuai.StoneOf(St(371, 2, 8, 60))); Assert.IsNotNull(BatQuai.StoneOf(St(371, 0, 8, 60)));
            Assert.AreEqual(0, BatQuai.Lv8Only(371)); Assert.AreEqual(-1, BatQuai.Lv8Only(11));
            Assert.IsNull(BatQuai.StoneOf(St(11, 1, 8, 49))); Assert.IsNull(BatQuai.StoneOf(St(11, 1, 8, 81)));
            // Viên cấp 8 chỉ vào đồ [Vô]; đồ thường vẫn ba hào
            var plain = Phoi(g, "phoi_bq_armor"); Give(g, St(11, 1, 8, 60));
            StringAssert.Contains("[Vô]", g.BqInsertWhy(plain, St(11, 1, 8, 60)));
            Kham(g, armor, (11, 8, 60), (340, 8, 60), (341, 8, 61));
            Assert.AreEqual(-1, BatQuai.Gua(armor)); Assert.IsFalse(BatQuai.VoFull(armor));
            Kham(g, armor, (348, 8, 59));
            Assert.IsTrue(BatQuai.VoFull(armor)); Assert.AreEqual(8, BatQuai.GuaLv(armor)); Assert.AreEqual(-1, BatQuai.Gua(armor), "đồ [Vô] không có quẻ"); Assert.IsTrue(BatQuai.IsBq(armor));
            Give(g, St(357, 1, 8, 60)); StringAssert.Contains("đủ bốn", g.BqInsertWhy(armor, St(357, 1, 8, 60)));
            Assert.AreEqual(520, armor.Affix.Where(x => x.K == "hp").Sum(x => x.V), 1e-9, "viên cấp 8 trị số tối đa");
            // Viên cấp 8 không bỏ vào Tụ Linh Đỉnh
            Give(g, BatQuai.DINH, 1, true); StringAssert.Contains("cấp 8", g.BqPutWhy(St(357, 1, 8, 60), 1));

            // Bộ [Vô] ở Thần Du Chân Nhân: mặc đủ bốn món [Vô] đủ viên, đặt tên, chọn ba dòng quẻ kép trong cả 64 dòng cho cả bộ; tạo bộ 40 Thần Mộc,
            // 40 Tử Kim; đồ [Vô] không kích hoạt riêng
            Stand(g, "jx200_tdcn"); g.Equip(armor);
            StringAssert.Contains("[Vô]", g.BqActWhy("armor"));
            // Chỉ dòng có tác dụng chọn được; dòng đầu là Ly × Ly Tăng Sinh lực
            int li = BatQuai.LI; var alive = Enumerable.Range(0, 64).Where(BatQuai.TwinOk).ToList();
            Assert.Greater(alive.Count, 20); Assert.Less(alive.Count, 64, "có dòng chưa có tác dụng, không cho chọn");
            int dead = Enumerable.Range(0, 64).First(x => !BatQuai.TwinOk(x));
            var rest = alive.Where(x => x != BatQuai.TwinCode(li, li)).ToList();
            var ln = new List<int> { BatQuai.TwinCode(li, li), rest[0], rest[1] };
            StringAssert.Contains("Mão", g.BqVoSetWhy(ln, "Tứ Tượng"));
            // Ba món còn lại: mỗi món bốn viên cấp 8 đặt được ở ô đó, linh khí 60, tổng 240
            var vo = new Item[4]; vo[1] = armor;
            foreach (int part in new[] { 0, 2, 3 })
            {
                // Vũ khí: mẫu đúng loại vũ khí của phái (mặc được)
                string pid = BatQuai.PHOI_VO.First(x => { var t = Jx2Items.Get(BatQuai.PhoiTpl(x, c.Gender)); return t?.Slot == BatQuai.PART_SLOT[part] && Chars.CanEquip(c, Items.FromTpl(t, 0, c.Sect)); });
                var it = Phoi(g, pid); int n = 0;
                foreach (var sid in BatQuai.Tc8Ids(part)) { if (n >= BatQuai.HAO_VO) break; var k = St(sid, part, 8, 60); Give(g, k); if (g.BqInsert(it, k)) n++; }
                Assert.IsTrue(BatQuai.VoFull(it), BatQuai.PART_NAME[part]); g.Equip(it); vo[part] = it;
            }
            Assert.IsFalse(g.BqVoSetWorn());
            StringAssert.Contains("Tên bộ", g.BqVoSetWhy(ln, " a ")); StringAssert.Contains("Tên bộ", g.BqVoSetWhy(ln, new string('x', 17)));
            StringAssert.Contains("chưa có tác dụng", g.BqVoSetWhy(new List<int> { ln[0], ln[1], dead }, "Tứ Tượng"));
            StringAssert.Contains("đúng 3", g.BqVoSetWhy(ln.Take(2).ToList(), "Tứ Tượng"));
            StringAssert.Contains("khác nhau", g.BqVoSetWhy(new List<int> { ln[0], ln[0], ln[1] }, "Tứ Tượng"));
            Give(g, BatQuai.THAN_MOC, 40, true); Give(g, BatQuai.TU_KIM, 39);
            StringAssert.Contains("Tử Kim", g.BqVoSetWhy(ln, "Tứ Tượng")); Give(g, BatQuai.TU_KIM, 40);
            Assert.AreEqual(40, g.BqVoCost(ln));
            double hp0 = Chars.CalcStats(c).HpMax;
            Assert.IsTrue(g.BqVoSet(ln, "  Tứ   Tượng "), g.BqVoSetWhy(ln, "Tứ Tượng"));
            Assert.AreEqual(0, Have(g, BatQuai.THAN_MOC)); Assert.AreEqual(0, Have(g, BatQuai.TU_KIM));
            Assert.IsTrue(vo.All(x => BatQuai.IsVoSet(x) && x.Bs.N == "Tứ Tượng" && x.Bs.G == vo[0].Bs.G), "bốn món cùng bộ, tên đã gộp khoảng trắng"); Assert.IsTrue(g.BqVoSetWorn());
            CollectionAssert.AreEqual(ln, Game.BqVoLines(armor)); Assert.AreEqual("11", armor.Bs.L[0].J); Assert.IsTrue(armor.Bs.L.All(h => h.L == 8 && h.R == 1));
            Assert.AreEqual(520, BatQuai.TwinLive8(ln[0]).Single(x => x.K == "hp").V, 1e-9, "Ly với Ly Tăng Sinh lực cấp 8");
            Assert.AreEqual(ln.Sum(d => BatQuai.TwinLive8(d).Length), armor.Bs.A.Count);
            double hpSet = Chars.CalcStats(c).HpMax;
            Assert.GreaterOrEqual(hpSet, hp0 + 500, "ba dòng của bộ có tác dụng khi mặc đủ bốn món (sinh lực làm tròn theo Jx2Combat.RoundLife)");
            Assert.AreEqual(0, g.BqTwinOf(armor).Count, "đồ [Vô] không ghép quẻ kép");
            // Cởi một món thì ba dòng mất tác dụng
            g.Unequip("helm"); Assert.IsNull(Chars.BqSuitWorn(c)); Assert.Less(Chars.CalcStats(c).HpMax, hpSet); g.Equip(vo[0]); Assert.IsNotNull(Chars.BqSuitWorn(c));
            // Lưu lại không đổi gì thì báo; đổi tên giữ dòng miễn phí; đổi dòng 10 Thần Mộc, 10 Tử Kim, giữ nhóm
            StringAssert.Contains("đúng tên", g.BqVoSetWhy(ln, "Tứ Tượng"));
            Assert.AreEqual(0, g.BqVoCost(ln)); Assert.IsTrue(g.BqVoSet(ln, "Lưỡng Nghi"), g.BqVoSetWhy(ln, "Lưỡng Nghi"));
            Assert.IsTrue(vo.All(x => x.Bs.N == "Lưỡng Nghi")); double grp = armor.Bs.G;
            var ln2 = new List<int> { ln[0], ln[1], rest[2] }; Assert.AreEqual(10, g.BqVoCost(ln2));
            StringAssert.Contains("Thần Mộc", g.BqVoSetWhy(ln2, "Lưỡng Nghi"));
            Give(g, BatQuai.THAN_MOC, 10); Give(g, BatQuai.TU_KIM, 10);
            Assert.IsTrue(g.BqVoSet(ln2, "Lưỡng Nghi"), g.BqVoSetWhy(ln2, "Lưỡng Nghi"));
            CollectionAssert.AreEqual(ln2, Game.BqVoLines(vo[3])); Assert.AreEqual(grp, vo[3].Bs.G); Assert.AreEqual(0, Have(g, BatQuai.THAN_MOC));
            // Món trong bộ [Vô]: cường hóa được (không bị chặn vì bộ), không bán, không rút viên; Công Dã không tách
            Assert.IsTrue(BatQuai.InSuit(armor)); Assert.IsFalse(BatQuai.InSuitLock(armor));
            StringAssert.DoesNotContain("không cường hóa", g.EnhanceWhy(armor) ?? "");
            Stand(g, "jx350_cdb"); StringAssert.Contains("Thần Du", g.BqDeposeWhy(armor)); Stand(g, "jx200_tdcn");

            // Túi Linh thạch tự chọn cấp 8: vị trí, mọi dòng, linh khí 50–80; túi khóa ra viên khóa
            Give(g, BatQuai.TC8, 1, true);
            StringAssert.Contains("50", g.BqTc8Why(2, 11, 49)); Assert.IsNotNull(g.BqTc8Why(2, 11, 60.5)); Assert.IsNotNull(g.BqTc8Why(4, 11, 60));
            Assert.IsTrue(g.BqTc8Open(2, 11, 66), g.BqTc8Why(2, 11, 66));
            Assert.AreEqual(1, g.GoodsHave(St(11, 2, 8, 66), true)); Assert.AreEqual(0, Have(g, BatQuai.TC8));
            // Y phục: 29 mã có ở nhiều ô cộng 10 mã chỉ có ở y phục; mão có Tốc độ xuất chiêu, vũ khí không
            var ids = BatQuai.ROWS.Select(r => r.Id).Distinct().ToList();
            Assert.AreEqual(ids.Count(i => BatQuai.Lv8Only(i) < 0 || BatQuai.Lv8Only(i) == 1) + BatQuai.TC8_EXTRA.Keys.Count(k => !ids.Contains(k) && BatQuai.Lv8Part(k, 1)), BatQuai.Tc8Ids(1).Count);
            Assert.Greater(BatQuai.Tc8Ids(1).Count, BatQuai.ROWS.Count(r => r.Part == 1), "nhiều hơn dòng vốn có của y phục");
            Assert.Contains(371, BatQuai.Tc8Ids(0)); Assert.IsFalse(BatQuai.Tc8Ids(2).Contains(371));
            Give(g, BatQuai.TC8, 1); StringAssert.Contains("Mão", g.BqTc8Why(2, 371, 60)); Assert.IsNull(g.BqTc8Why(0, 371, 60));
            StringAssert.Contains("cấp 8", Shops.UseLine(BatQuai.TC8, true));

            // Lưu và nạp lại giữ tên, ba dòng của bộ
            var back = SaveFile.Parse(SaveFile.Serialize(c), 0).Equip["armor"];
            Assert.AreEqual("Lưỡng Nghi", back.Bs.N); Assert.AreEqual(BatQuai.VO_SET, back.Bs.S); CollectionAssert.AreEqual(ln2, Game.BqVoLines(back));

            // Tách ở Thần Du Chân Nhân: miễn phí, không mất món, các món trở về đồ [Vô] rời
            Assert.IsTrue(g.BqVoSplit(armor), g.BqVoSplitWhy(armor));
            Assert.IsTrue(vo.All(x => x.Bs == null && c.Equip[x.Slot] == x)); Assert.IsNull(Chars.BqSuitWorn(c)); Assert.Less(Chars.CalcStats(c).HpMax, hpSet);
            StringAssert.Contains("không thuộc", g.BqVoSplitWhy(armor));
        }
    }
}
