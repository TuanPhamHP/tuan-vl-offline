// Linh Thạch Bát Quái vòng 1, 2 (Data/BatQuai.cs, Sim/Game.BatQuai.cs; docs/thiet-ke/bat-quai.md)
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
