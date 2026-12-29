// Đá quý (Data/Gem.cs, Sim/Game.Gem.cs; docs/thiet-ke/da-quy.md)
using System.Linq;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Save;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class GemTests
    {
        bool jx2Was;
        [SetUp] public void Jx2() { jx2Was = World.JX2_ONLY; World.JX2_ONLY = true; }
        [TearDown] public void Restore() => World.JX2_ONLY = jx2Was;

        static Game Hero()
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 3);
            Assert.IsTrue(g.TestBoost("vodang")); c.Lvl = 90; g.Refresh(); return g;
        }
        static double Have(Game g, string id) => g.GoodsHave(id, true) + g.GoodsHave(id, false);
        static void Give(Game g, string id, double n) => g.C.Mats[Shops.MatKey(id, false)] = n;

        [Test]
        public void DuLieu()
        {
            // 36 viên, mã loại × 100 + cấp không trùng, ô atlas 240 tới 275, 6 túi ở 276 tới 281
            Assert.AreEqual(36, Gem.GEMS.Length); Assert.AreEqual(36, Gem.GEMS.Select(x => x.P).Distinct().Count());
            CollectionAssert.AreEqual(Enumerable.Range(240, 36).ToArray(), Gem.GEMS.Select(x => x.Cell).ToArray());
            for (int k = 1; k <= 6; k++) Assert.AreEqual("jx2goods:" + (275 + k), ItemLooks.Goods(Gem.Pouch(k)).Art);
            // Túi Đá Quý Cấp 7 (món chưa có lô 5): ô 578 của dải 565 tới 584
            Assert.AreEqual("jx2goods:" + Gem.POUCH7_CELL, ItemLooks.Goods(Gem.Pouch(7)).Art); Assert.AreEqual(7, Gem.PouchLv("tui_da_quy_7"));
            foreach (var kv in Gem.LOOKS) { Assert.AreSame(kv.Value, ItemLooks.Goods(kv.Key), kv.Key); Assert.IsTrue(Shops.Usable(kv.Key), kv.Key); }
            Assert.Greater(Gem.HOLES.Count, 800);
            // Hiệu ứng theo ô (trị bảng chia 10): Hổ Phách cấp 9 ở mũ 22.000 sinh lực; Huyết Trích cấp 1 ở vũ khí 25 sát thương (điểm công ngoại)
            var hp9 = Gem.Def(Gem.Key(3, 9)).Name; StringAssert.Contains("Hổ Phách", hp9);
            Assert.AreEqual(22000, Gem.Live(Gem.Def(Gem.Key(3, 9)), 0).Single(a => a.K == "hp").V, 1e-9);
            Assert.AreEqual(25, Gem.Live(Gem.Def(Gem.Key(1, 1)), 3).Single().V, 1e-9); Assert.AreEqual("dmg", Gem.Live(Gem.Def(Gem.Key(1, 1)), 3).Single().K);
            Assert.AreEqual(0, Gem.Live(Gem.Def(Gem.Key(4, 1)), 3).Length, "độc sát của Hắc Diệu là dòng kích hoạt (Gem.Procs), không cộng vào chỉ số");
            Assert.AreEqual(0, Gem.PartOf("helm")); Assert.AreEqual(1, Gem.PartOf("pants")); Assert.AreEqual(2, Gem.PartOf("ring")); Assert.AreEqual(3, Gem.PartOf("weapon")); Assert.AreEqual(-1, Gem.PartOf("cape"));
        }

        [Test]
        public void DucKhamThaoGhep()
        {
            if (!Jx2Items.LoadDefault()) Assert.Ignore("chưa có Jx2Data/items.tsv");
            // Một mũ có lỗ trong bảng mẫu
            var g = Hero(); var c = g.C;
            var tpl = Gem.HOLES.Keys.Select(k => Jx2Items.Get(k)).FirstOrDefault(t => t != null && t.Slot == "helm" && t.Lvl <= 90 && Chars.CanEquip(c, Items.FromTpl(t, 0, c.Sect)));
            Assert.IsNotNull(tpl, "mũ có lỗ mặc được");
            var it = Items.FromTpl(tpl, c.NextId++, c.Sect); c.Bag.Add(it); Assert.IsTrue(Gem.Holeable(it));
            StringAssert.Contains("Hoàn Nhan Hy Y", g.GemHoleWhy(it));
            var n = World.Npc("jx350_hnhy"); Assert.IsNotNull(n); g.Enter(n.Map, new Pt(n.X + 1, n.Y)); g.Player.X = g.Player.Px = n.X + 1; g.Player.Y = g.Player.Py = n.Y;
            // Đục lỗ 1: tốn đủ 4 loại đá, thiếu một loại thì không đục được
            var (cnt, lv) = Gem.HoleCost(it, 1); Assert.Greater(cnt, 0);
            for (int t = 1; t <= 3; t++) Give(g, Gem.Key(t, lv), cnt);
            StringAssert.Contains("Hắc Diệu", g.GemHoleWhy(it)); Give(g, Gem.Key(4, lv), cnt);
            Assert.IsTrue(g.GemHole(it), g.GemHoleWhy(it)); Assert.AreEqual(1, Gem.Holes(it)); Assert.AreEqual(Gem.HOLE_EMPTY, Game.GemAt(it, 1));
            for (int t = 1; t <= 4; t++) Assert.AreEqual(0, Have(g, Gem.Key(t, lv)), 1e-9);
            // Khảm Hổ Phách cấp 5 vào mũ đang mặc: cộng sinh lực, món khóa
            g.Equip(it); Assert.AreSame(it, c.Equip["helm"]); double hp0 = Chars.CalcStats(c).HpMax;
            Give(g, Gem.Key(3, 5), 1); Assert.IsTrue(g.GemInsert(it, 1, Gem.Key(3, 5)), g.GemInsertWhy(it, 1, Gem.Key(3, 5)));
            // Câu kết quả cho hội thoại (HudGem): đúng câu nhật ký của lần bấm gần nhất
            StringAssert.StartsWith("Khảm " + Gem.Def(Gem.Key(3, 5)).Name, g.GemLastText);
            Assert.AreEqual(305, Game.GemAt(it, 1)); Assert.AreEqual(true, it.Bind); Assert.Greater(Chars.CalcStats(c).HpMax, hp0);
            // Khảm đè: viên cũ mất
            Give(g, Gem.Key(1, 2), 1); Assert.IsTrue(g.GemInsert(it, 1, Gem.Key(1, 2))); Assert.AreEqual(102, Game.GemAt(it, 1)); Assert.AreEqual(0, Have(g, Gem.Key(3, 5)), 1e-9);
            // Tháo: tốn Vật phẩm Xu bằng cấp đá, đá trả về, lỗ trống
            StringAssert.Contains(ItemLooks.Goods(TrangBiBoCt.XU).Name, g.GemRemoveWhy(it, 1)); Give(g, TrangBiBoCt.XU, 5);
            Assert.IsTrue(g.GemRemove(it, 1)); Assert.AreEqual(3, Have(g, TrangBiBoCt.XU), 1e-9); Assert.AreEqual(1, Have(g, Gem.Key(1, 2)), 1e-9); Assert.AreEqual(Gem.HOLE_EMPTY, Game.GemAt(it, 1));
            // Ghép: 4 viên cấp 1 ra 1 viên cấp 2, phí 1 vàng mỗi viên ra; chỉ tới cấp 6
            Give(g, Gem.Key(2, 1), 9); c.Money = TrangBiBo.Money(100); double m0 = c.Money;
            Assert.AreEqual(2, g.GemComposeMax(2, 2), 1e-9); Assert.IsTrue(g.GemCompose(2, 2, 2)); Assert.AreEqual(2, Have(g, Gem.Key(2, 2)), 1e-9); Assert.AreEqual(1, Have(g, Gem.Key(2, 1)), 1e-9);
            Assert.AreEqual(m0 - TrangBiBo.Money(2), c.Money, 1e-6); StringAssert.Contains("cấp 6", g.GemComposeWhy(2, 7));
            // Túi đá quý cấp 3: một viên cấp 3 khóa, loại ngẫu nhiên
            Give(g, Gem.Pouch(3), 1); Assert.IsTrue(g.UseGoods(Gem.Pouch(3)));
            Assert.AreEqual(1, Enumerable.Range(1, 4).Sum(t => g.GoodsHave(Gem.Key(t, 3), true)), 1e-9);
            // Lưu, nạp lại giữ lỗ và đá
            Give(g, Gem.Key(4, 6), 1); Assert.IsTrue(g.GemInsert(it, 1, Gem.Key(4, 6)));
            var d = SaveFile.Parse(SaveFile.Serialize(c), c.Epoch); Assert.AreEqual(406, d.Equip[it.Slot].Gem[0], 1e-9);
        }

        /// <summary>Vòng 2: Rương May Mắn Đá Quý (cấp 90, 8 lượt thường, 40 lượt loại hai mỗi ngày, Huân chương anh hùng)</summary>
        [Test]
        public void RuongMayMan()
        {
            // Bảng: lượt thường 80% cấp 1, 15% cấp 2, 4% cấp 3; số 0 ra Huyết Trích cấp 1
            Assert.AreEqual(Gem.Key(1, 1), Gem.LuckyRoll(false, 0).Key);
            int lv1 = 0; for (int i = 0; i < 1000; i++) if (Gem.LuckyRoll(false, (i + 0.5) / 1000).Lv == 1) lv1++;
            Assert.AreEqual(800, lv1, 1); Assert.AreEqual(6, Gem.LuckyRoll(true, 0.99999).Lv);
            var g = Hero(); var c = g.C; var n = World.Npc("jx350_hnhy"); g.Enter(n.Map, new Pt(n.X + 1, n.Y)); g.Player.X = g.Player.Px = n.X + 1; g.Player.Y = g.Player.Py = n.Y;
            StringAssert.Contains("Huân chương", g.GemLuckyWhy(false)); Give(g, VanSuc.HUAN_CHUONG, 100);
            Assert.IsNotNull(g.GemLucky(false, 8)); Assert.AreEqual(84, Have(g, VanSuc.HUAN_CHUONG), 1e-9); Assert.AreEqual(8, g.GemLuckyToday(false), 1e-9);
            Assert.AreEqual(8, Gem.GEMS.Sum(x => g.GoodsHave(x.Key, false)), 1e-9);
            StringAssert.Contains("hết 8 lượt", g.GemLuckyWhy(false));
            Assert.IsNotNull(g.GemLucky(true, 10)); Assert.AreEqual(44, Have(g, VanSuc.HUAN_CHUONG), 1e-9); Assert.AreEqual(10, g.GemLuckyToday(true), 1e-9);
            StringAssert.Contains("còn 30 lượt", g.GemLuckyWhy(true, 31));
            c.Lvl = 80; StringAssert.Contains("Cấp 90", g.GemLuckyWhy(true));
        }

        [Test]
        public void ChuTheoThietKe()
        {
            // Bốn lời dẫn theo loại (docs/thiet-ke/giao-dien/da-quy.md mục 1.1), không câu nào rỗng, mọi cấp cùng loại dùng chung một câu; túi giữ chữ server
            Assert.AreEqual(5, GemTalk.LORE.Length);
            for (int t = 1; t <= 4; t++)
            {
                Assert.IsFalse(string.IsNullOrWhiteSpace(GemTalk.LORE[t]), "loại " + t);
                for (int lv = 1; lv <= 9; lv++) Assert.AreEqual(GemTalk.LORE[t], ItemLooks.Goods(Gem.Key(t, lv)).Desc, Gem.Key(t, lv));
                StringAssert.StartsWith(GemTalk.TYPE[t], Gem.Def(Gem.Key(t, 1)).Name);
            }
            CollectionAssert.AllItemsAreUnique(GemTalk.LORE.Skip(1).ToArray());
            StringAssert.StartsWith("Túi đựng Đá Quý Cấp 1", ItemLooks.Goods(Gem.Pouch(1)).Desc);
            foreach (var t in new[] { GemTalk.SAY_OPEN, GemTalk.SAY_NONE, GemTalk.SAY_REN, GemTalk.SAY_MO }) Assert.IsFalse(string.IsNullOrWhiteSpace(t));
            Assert.AreEqual(GemTalk.HINT, World.Npc("jx350_hnhy").Hint);
            Assert.AreEqual("Lượt cay cú", GemTalk.LB_IB);
        }
    }
}
