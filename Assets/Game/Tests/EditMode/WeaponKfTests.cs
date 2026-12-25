// Kích hoạt vũ khí cấp 76 chưa giám định (Data/WeaponKf.cs, WeaponKfGen.cs, Sim/Game.WeaponKf.cs; docs/thiet-ke/boss-su-mon.md mục 6)
using System;
using System.Collections.Generic;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class WeaponKfTests
    {
        bool jx2Was;
        [SetUp]
        public void Nap()
        {
            jx2Was = World.JX2_ONLY; World.JX2_ONLY = true;
            if (!Jx2Items.LoadDefault() || !Jx2Attrs.Loaded) Assert.Ignore("chưa có Jx2Data/items.tsv, attrs.tsv");
        }
        [TearDown] public void Restore() => World.JX2_ONLY = jx2Was;

        [Test]
        public void HopVaBangDong()
        {
            Assert.AreEqual(12, WeaponKf.BOXES.Length);
            foreach (var b in WeaponKf.BOXES)
            {
                var t = Jx2Items.Get(b.Weapon); Assert.IsNotNull(t, b.Name); Assert.AreEqual(76, t.Lvl); Assert.AreEqual("weapon", t.Slot);
                Assert.IsNotNull(ItemLooks.Goods(b.Id), b.Name + ": có thẻ"); StringAssert.EndsWith("chưa giám định", ItemLooks.Goods(b.Id).Name);
            }
            // Mỗi lưu phái cổ điển nhận một hộp (get_76_weapon)
            foreach (int r in BossSuMon.ROUTES) Assert.IsNotNull(WeaponKf.BoxOf(BossSuMon.Weapon76(r, 0.1)), "hộp của lưu phái " + r);
            foreach (var id in new[] { WeaponKf.THIEN_THACH, WeaponKf.PHU, WeaponKf.BAN_LONG, WeaponKf.TAY_TUY }) Assert.IsNotNull(ItemLooks.Goods(id), id);
            // Ba bảng dòng của server: mọi mã dòng có trong attrs.tsv, trọng số cấp có ít nhất một cấp
            Assert.AreEqual(3, WeaponKfGen.ROWS.Length);
            foreach (var tab in WeaponKfGen.ROWS)
            {
                Assert.Greater(tab.Length, 30);
                foreach (var r in tab)
                {
                    Assert.IsNotNull(Jx2Attrs.Get(r[0].ToString()), "mã dòng " + r[0]); Assert.Greater(r[1], 0);
                    int s = 0; for (int k = 2; k < 9; k++) s += r[k]; Assert.Greater(s, 0, "cấp của mã " + r[0]); Assert.IsTrue(r[9] >= 0 && r[9] <= 2);
                }
            }
            // Bảng cao cấp: cấp dòng thấp nhất là 3 (trọng số cấp 1, 2 bằng 0)
            foreach (var r in WeaponKfGen.ROWS[2]) Assert.AreEqual(0, r[2] + r[3], "mã " + r[0]);
            // Nguồn vật liệu: mẫu quái của server có trong game
            foreach (var id in WeaponKf.TT_MOBS) StringAssert.EndsWith("Đầu Mục", World.MOBS[id]?.Name ?? "", id);
            Assert.AreEqual("Tà Tiên Nhân", World.MOBS[WeaponKf.PHU_MOB]?.Name);
        }

        [Test]
        public void TyLeSoDongVaHong()
        {
            var rng = new Rng(12345); int n = 20000;
            double[] broke = { 0, 0.10, 0.15 }, none = { 0.40, 0.10, 0.10 };
            for (int tier = 0; tier < 3; tier++)
            {
                int b = 0, z = 0, max = 0;
                for (int i = 0; i < n; i++)
                {
                    var l = WeaponKf.Roll(tier, 1, rng.Next);
                    if (l == null) { b++; continue; }
                    if (l.Count == 0) z++; max = Math.Max(max, l.Count);
                    // Hệ ngoại công không ra dòng chỉ dành cho nội công; không trùng mã
                    var seen = new HashSet<int>();
                    foreach (var x in l)
                    {
                        Assert.IsTrue(seen.Add(x.Attr), "trùng mã dòng"); Assert.IsTrue(x.Lv >= 1 && x.Lv <= 7);
                        if (tier == 2) Assert.GreaterOrEqual(x.Lv, 3, "cao cấp từ cấp 3");
                        Assert.AreNotEqual(2, Array.Find(WeaponKfGen.ROWS[tier], r => r[0] == x.Attr)[9], "hệ 1 không ra dòng nội công");
                    }
                }
                Assert.AreEqual(broke[tier], (double)b / n, 0.012, "hỏng ở mức " + tier);
                Assert.AreEqual(none[tier], (double)z / n, 0.015, "không dòng ở mức " + tier);
                Assert.LessOrEqual(max, 3);
            }
        }

        static Game NewGame()
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 3); g.Events.Clear();
            Assert.IsTrue(g.TestBoost("vodang", "daogia")); c.Lvl = 80; g.Refresh(); return g;
        }

        [Test]
        public void KichHoat()
        {
            var g = NewGame(); var c = g.C; string box = "hop_vk76_376";
            Assert.IsNotNull(g.KfWhy(box, 0, false), "không có hộp");
            c.Mats[box] = 3; c.Money = 0;
            StringAssert.StartsWith("Vật liệu kích hoạt", g.KfWhy(box, 0, false));
            c.Mats[WeaponKf.THIEN_THACH] = 1; c.Mats[WeaponKf.PHU] = 3; c.Money = TrangBiBo.Money(1);
            Assert.IsNull(g.KfWhy(box, 0, false));
            int bag = c.Bag.Count; var w = g.Kf(box, 0, false);
            Assert.IsNotNull(w, "kích hoạt thường không bao giờ hỏng"); Assert.AreEqual("2_36", w.T); Assert.AreNotEqual(true, w.Bind, "server trao hộp không khóa");
            Assert.AreEqual(bag + 1, c.Bag.Count); Assert.AreEqual(2, c.Mats[box]);
            Assert.AreEqual(0, c.Mats[WeaponKf.THIEN_THACH]); Assert.AreEqual(0, c.Mats[WeaponKf.PHU]); Assert.AreEqual(0, c.Money, 1e-6);
            Assert.LessOrEqual(w.Q, 3); Assert.AreEqual(w.Q, CountLines(w));
            // Cao cấp cần thêm Sổ tay chế tạo vũ khí; trả thay bằng Tẩy Tủy đơn
            c.Mats[WeaponKf.THIEN_THACH] = 10; c.Mats[WeaponKf.PHU] = 10; c.Money = TrangBiBo.Money(200);
            StringAssert.Contains("Sổ tay", g.KfWhy(box, 2, false));
            StringAssert.Contains("Tẩy Tủy", g.KfWhy(box, 2, true));
            c.Mats[WeaponKf.TAY_TUY] = 1; Assert.IsNull(g.KfWhy(box, 2, true));
            g.Kf(box, 2, true); Assert.AreEqual(0, c.Mats[WeaponKf.TAY_TUY]); Assert.AreEqual(1, c.Mats[box], "hỏng hay không thì hộp đều mất");
            Assert.AreEqual(10, c.Mats[WeaponKf.THIEN_THACH], "trả thay không đụng vật liệu");
            // Trả thay mức kỹ: 4 Bàn Long bích
            c.Mats[WeaponKf.BAN_LONG] = 3; StringAssert.Contains("4", g.KfWhy(box, 1, true)); c.Mats[WeaponKf.BAN_LONG] = 4;
            g.Kf(box, 1, true); Assert.AreEqual(0, c.Mats[WeaponKf.BAN_LONG]); Assert.AreEqual(0, c.Mats[box]);
        }

        static int CountLines(Item w) { var s = new HashSet<string>(); foreach (var a in w.Affix) s.Add(a.J); return s.Count; }

        [Test]
        public void BanLongTayTuyVaPhu()
        {
            var g = NewGame(); var c = g.C;
            // Bàn Long bích: đổi 35 vàng; cấp 10 chỉ một lần mỗi ngày
            c.Lvl = 10; c.Mats[WeaponKf.BAN_LONG] = 2; double m0 = c.Money;
            Assert.IsTrue(g.UseGoods(WeaponKf.BAN_LONG)); Assert.AreEqual(m0 + TrangBiBo.Money(35), c.Money, 1e-6);
            Assert.IsNotNull(g.UseGoodsWhy(WeaponKf.BAN_LONG), "hết lượt hôm nay"); Assert.AreEqual(1, c.Mats[WeaponKf.BAN_LONG]);
            c.Epoch += 86400e3; Assert.IsNull(g.UseGoodsWhy(WeaponKf.BAN_LONG), "ngày mới dùng lại được");
            Assert.AreEqual(double.PositiveInfinity, WeaponKf.BlDayMax(76)); Assert.AreEqual(40, WeaponKf.BlDayMax(75));
            // Tẩy Tủy đơn: trả 5 điểm của một tiềm năng gốc
            c.Lvl = 80; c.Mats[WeaponKf.TAY_TUY] = 1; double pts = c.AttrPts, nn = c.Attr["noinang"];
            Assert.Greater(nn, 5);
            Assert.IsTrue(g.TayTuy("noinang")); Assert.AreEqual(nn - 5, c.Attr["noinang"]); Assert.AreEqual(pts + 5, c.AttrPts);
            Assert.AreEqual("Bạn không mang theo Tẩy Tủy đơn!", g.TayTuyWhy("noinang"));
            c.Mats[WeaponKf.TAY_TUY] = 1; c.Attr["cambien"] = 0; Assert.AreEqual("Hiện bạn không cần dùng Tẩy Tủy đơn!", g.TayTuyWhy("cambien"));
            // Giám định phù ở thợ rèn
            var smith = World.Npc("jx150_00"); Assert.AreEqual("smith", smith.Role);
            g.Enter("jx150"); var p = g.Player; p.X = p.Px = smith.X + 0.6; p.Y = p.Py = smith.Y; p.Path.Clear();
            c.Money = TrangBiBo.Money(WeaponKf.PHU_VANG) * 10;
            Assert.IsNull(g.PhuBuyWhy(smith.Id, 10)); Assert.IsTrue(g.PhuBuy(smith.Id, 10));
            Assert.AreEqual(10, c.Mats[WeaponKf.PHU]); Assert.AreEqual(0, c.Money, 1e-6);
            Assert.AreEqual("Không đủ tiền.", g.PhuBuyWhy(smith.Id, 1));
        }

        [Test]
        public void BossSuMonRaHop()
        {
            // Túi tùy thân ra hộp chưa giám định thay vũ khí: mở nhiều túi, mọi món vũ khí phải là hộp của lưu phái người mở (Võ Đang đạo gia: Hỏa Tinh)
            if (!Jx2Books.LoadDefault()) Assert.Ignore("chưa có books.tsv");
            var g = NewGame(); var c = g.C; string bag = BossSuMon.Of("thanhthu").Bag; int boxes = 0;
            for (int i = 0; i < 200; i++)
            {
                c.Mats[bag] = 1; c.Bag.Clear(); Assert.IsTrue(g.UseGoods(bag), g.UseGoodsWhy(bag));
                foreach (var it in c.Bag) Assert.AreNotEqual("weapon", it.Slot, "không trao thẳng vũ khí");
            }
            boxes = (int)c.Mats["hop_vk76_376"];
            Assert.That(boxes, Is.InRange(25, 80), "37% của 70% số túi ra hộp: " + boxes);
        }
    }
}
