// Danh hiệu (Data/DanhHieu.cs, Sim/Game.DanhHieu.cs; docs/thiet-ke/giao-dien/prompt-danh-hieu.md, danh-hieu.md): mốc lên cấp, đeo và tháo, dòng
// khi không đeo cộng dồn trừ cái đang đeo, Thẻ Tiền Đồ ở Ngự Các, đếm cường hóa thất bại, người chơi ảo, bảng khung
using System;
using System.Linq;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Save;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class DanhHieuTests
    {
        const double DT = 0.05;
        static Game Hero()
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 3);
            Assert.IsTrue(g.TestBoost("vodang")); c.Lvl = 80; g.Refresh(); return g;
        }
        static void Tick(Game g) { g.Tick(DT); }

        [Test]
        public void DuLieu()
        {
            Assert.AreEqual(5, DanhHieu.ALL.Length);
            for (int i = 0; i < DanhHieu.ALL.Length; i++)
            {
                var d = DanhHieu.ALL[i];
                Assert.AreEqual(i + 1, d.Id); Assert.AreSame(d, DanhHieu.Of(d.Id));
                Assert.LessOrEqual(d.Name.Split(' ').Length, 4, d.Name + ": tên tối đa 4 chữ");
                StringAssert.EndsWith(".", d.Desc, d.Name); StringAssert.EndsWith(".", d.How, d.Name);
                Assert.AreEqual(DanhHieu.MAX_LV, d.Need.Length); Assert.AreEqual(DanhHieu.MAX_LV, d.Wear.Length); Assert.AreEqual(DanhHieu.MAX_LV, d.Have.Length);
                for (int l = 1; l < DanhHieu.MAX_LV; l++) { Assert.Greater(d.Need[l], d.Need[l - 1], d.Name); Assert.Greater(d.Wear[l], d.Wear[l - 1], d.Name); Assert.Greater(d.Have[l], d.Have[l - 1], d.Name); }
                for (int l = 0; l < DanhHieu.MAX_LV; l++) Assert.Greater(d.Wear[l], d.Have[l], d.Name + ": dòng khi đeo mạnh hơn khi không đeo");
                // Bảng khung đủ năm id, tâm chữ và chân chữ nằm trong tranh
                var f = DanhHieu.FRAMES[d.Id];
                Assert.Greater(f.W, 0); Assert.IsTrue(f.Cx > 0 && f.Cx < f.W && f.Chan > 0 && f.Chan < f.H, d.Name);
            }
            Assert.AreEqual("Sinh lực +8%", DanhHieu.Line(DanhHieu.Of(1), true, 1));
            Assert.AreEqual("Sinh lực +2,5%", DanhHieu.Line(DanhHieu.Of(1), false, 2));
            Assert.AreEqual("Hồi sinh lực mỗi 10 giây +0,5%", DanhHieu.Line(DanhHieu.Of(2), false, 1));
            Assert.AreEqual("Tất cả thuộc tính +100", DanhHieu.Line(DanhHieu.Of(4), true, 5));
            Assert.AreEqual("Chí mạng +1,2%", DanhHieu.Line(DanhHieu.Of(5), false, 2));
            // Thẻ Tiền Đồ: 1.000 linh thạch ở Ngự Các thường, không bán ở Ngự Các khóa
            Assert.AreEqual("Thẻ Tiền Đồ", ItemLooks.Goods(DanhHieu.THE).Name);
            Assert.AreEqual(1000, Shops.Good(Shops.Of(Shops.NGU_CAC), DanhHieu.THE).Price);
            Assert.IsNull(Shops.Good(Shops.Of(Shops.NGU_CAC_KHOA), DanhHieu.THE));
            Assert.IsTrue(Shops.Usable(DanhHieu.THE));
        }

        [Test]
        public void LenCapTheoBoDem()
        {
            var g = Hero(); var c = g.C; var d = DanhHieu.Of(DanhHieu.HANH_TAU);
            c.Stat.Deaths = 99; Tick(g); Assert.AreEqual(0, DanhHieu.Lv(c, d));
            c.Stat.Deaths = 100; g.Events.Clear(); Tick(g);
            Assert.AreEqual(1, DanhHieu.Lv(c, d));
            var e = g.Events.OfType<DanhHieuEvent>().Single(); Assert.IsTrue(e.New && e.Worn && e.Id == d.Id && e.Lv == 1);
            Assert.AreSame(d, DanhHieu.Worn(c), "nhận khi đang không đeo gì thì tự đeo");
            // Vượt nhiều mốc một lúc thì lên thẳng cấp đạt được, báo một lần
            c.Stat.Deaths = 800; g.Events.Clear(); Tick(g);
            Assert.AreEqual(3, DanhHieu.Lv(c, d)); e = g.Events.OfType<DanhHieuEvent>().Single(); Assert.IsFalse(e.New); Assert.AreEqual(3, e.Lv);
            // Giờ auto tính bằng giờ; danh hiệu thứ hai không tự đeo vì đang đeo cái khác
            c.Stat.BotTime = 168 * 3600 - 1; Tick(g); Assert.AreEqual(0, DanhHieu.Lv(c, DanhHieu.Of(DanhHieu.TREO_MAY)));
            c.Stat.BotTime = 168 * 3600; Tick(g); Assert.AreEqual(1, DanhHieu.Lv(c, DanhHieu.Of(DanhHieu.TREO_MAY)));
            Assert.AreSame(d, DanhHieu.Worn(c));
            c.Stat.Kills = 1e6; c.Stat.Deaths = 5000; Tick(g);
            Assert.AreEqual(5, DanhHieu.Lv(c, DanhHieu.Of(DanhHieu.THAN_KE))); Assert.AreEqual(5, DanhHieu.Lv(c, d));
        }

        [Test]
        public void DeoThaoVaCongDon()
        {
            var g = Hero(); var c = g.C;
            double hp0 = Chars.CalcStats(c).HpMax, crit0 = Chars.CalcStats(c).Crit;
            c.Mats[DanhHieu.Of(DanhHieu.HANH_TAU).Key] = 2; c.Mats[DanhHieu.Of(DanhHieu.THAT_BAI).Key] = 1;
            // Không đeo gì: cả hai dòng khi không đeo cộng
            double hpHave = Chars.CalcStats(c).HpMax, critHave = Chars.CalcStats(c).Crit;
            Assert.Greater(hpHave, hp0); Assert.AreEqual(crit0 + 0.01, critHave, 1e-9);
            // Đeo Hành Tẩu Giang Hồ: dòng khi đeo của nó thay dòng khi không đeo, Thất Bại Là Mẹ vẫn cộng dòng khi không đeo
            Assert.IsNull(g.DhWearWhy(DanhHieu.HANH_TAU)); Assert.IsTrue(g.DhWear(DanhHieu.HANH_TAU));
            var st = Chars.CalcStats(c); Assert.Greater(st.HpMax, hpHave); Assert.AreEqual(crit0 + 0.01, st.Crit, 1e-9);
            // Đổi sang Thất Bại Là Mẹ: chí mạng +3%, Hành Tẩu về dòng khi không đeo
            Assert.IsTrue(g.DhWear(DanhHieu.THAT_BAI));
            st = Chars.CalcStats(c); Assert.AreEqual(hpHave, st.HpMax, 1e-6); Assert.AreEqual(crit0 + 0.03, st.Crit, 1e-9);
            Assert.IsNotNull(g.DhWearWhy(DanhHieu.THAT_BAI), "đang đeo rồi");
            Assert.IsNotNull(g.DhWearWhy(DanhHieu.PHA_GIA), "chưa có");
            Assert.IsFalse(g.DhWear(DanhHieu.PHA_GIA));
            Assert.IsTrue(g.DhOff()); Assert.IsNull(DanhHieu.Worn(c)); Assert.IsFalse(g.DhOff());
            Assert.AreEqual(critHave, Chars.CalcStats(c).Crit, 1e-9);
        }

        [Test]
        public void TheTienDoVaCuongHoaHong()
        {
            var g = Hero(); var c = g.C; var d = DanhHieu.Of(DanhHieu.PHA_GIA);
            c.LsT = 20000;
            Assert.IsTrue(g.BuyGoods(Shops.NGU_CAC, DanhHieu.THE, 16));
            Assert.AreEqual(4000, c.LsT, 1e-9);
            Assert.IsTrue(g.UseGoods(DanhHieu.THE)); Assert.AreEqual(1, DanhHieu.Lv(c, d)); Assert.AreSame(d, DanhHieu.Worn(c));
            Assert.AreEqual(14, g.UseGoodsN(DanhHieu.THE, 20), "đủ 15 thẻ là tối đa, thẻ thứ 16 không dùng được");
            Assert.AreEqual(5, DanhHieu.Lv(c, d)); Assert.AreEqual(15, DanhHieu.Progress(c, d));
            Assert.IsNotNull(g.UseGoodsWhy(DanhHieu.THE));
            // Đeo Phá Gia cấp 5: tất cả thuộc tính +100
            int ci = Array.IndexOf(Attrs.ATTR_IDS, "coluc"); double potOn = Chars.CalcStats(c).Pot[ci];
            Assert.IsTrue(g.DhOff()); Assert.AreEqual(100 - 25, potOn - Chars.CalcStats(c).Pot[ci], 1e-9, "tháo ra còn dòng khi không đeo +25");
            // Bộ đếm cường hóa thất bại: mỗi lần hỏng cộng 1
            double f0 = DanhHieu.Progress(c, DanhHieu.Of(DanhHieu.THAT_BAI));
            var n = World.Npc("jx100_38"); g.Enter(n.Map, new Pt(n.X + 1, n.Y)); g.Player.X = g.Player.Px = n.X + 1; g.Player.Y = g.Player.Py = n.Y;
            var it = Items.MakeItem(new Rng(5), c.NextId++, c.Sect, 80, 2, "helm"); c.Bag.Add(it);
            c.Money = 1e12; c.Iron = 1e9; int fails = 0;
            for (int i = 0; i < 40; i++) { if (g.EnhanceWhy(it) != null) break; if (g.Enhance(it) == "fail") fails++; }
            Assert.Greater(fails, 0);
            Assert.AreEqual(f0 + fails, DanhHieu.Progress(c, DanhHieu.Of(DanhHieu.THAT_BAI)));
        }

        [Test]
        public void LuuVaNapLai()
        {
            var g = Hero(); var c = g.C;
            c.Stat.Deaths = 300; c.Mats[DanhHieu.K_FAIL] = 42; Tick(g);
            var c2 = SaveFile.Parse(SaveFile.Serialize(c), c.Epoch);
            Assert.AreEqual(2, DanhHieu.Lv(c2, DanhHieu.Of(DanhHieu.HANH_TAU)));
            Assert.AreEqual(DanhHieu.HANH_TAU, DanhHieu.Worn(c2).Id);
            Assert.AreEqual(42, DanhHieu.Progress(c2, DanhHieu.Of(DanhHieu.THAT_BAI)));
        }

        [Test]
        public void NguoiChoiAo()
        {
            int Sum(int tier) { int n = 0; for (uint s = 1; s <= 60; s++) { var c = Chars.BuildFighter(new FighterSpec { Name = "B", Sect = "vodang", Branch = "votong", Lvl = 90, Tier = tier, Seed = s }); n += DanhHieu.Count(c); if (DanhHieu.Count(c) > 0) Assert.IsNotNull(DanhHieu.Worn(c)); } return n; }
            int t0 = Sum(0), t2 = Sum(2);
            Assert.Greater(t0, 0); Assert.Greater(t2, t0, "hạng cao có nhiều danh hiệu hơn");
            // Cùng hạt thì cùng danh hiệu; Tân Thủ không có
            var a = Chars.BuildFighter(new FighterSpec { Name = "B", Sect = "vodang", Branch = "votong", Lvl = 90, Tier = 2, Seed = 77 });
            var b = Chars.BuildFighter(new FighterSpec { Name = "B", Sect = "vodang", Branch = "votong", Lvl = 90, Tier = 2, Seed = 77 });
            foreach (var d in DanhHieu.ALL) Assert.AreEqual(DanhHieu.Lv(a, d), DanhHieu.Lv(b, d));
            var low = Chars.BuildFighter(new FighterSpec { Name = "B", Sect = "tanthu", Lvl = 5, Tier = 2, Seed = 77 });
            Assert.AreEqual(0, DanhHieu.Count(low));
            // Cấp 20 chỉ tới cấp danh hiệu 1
            for (uint s = 1; s <= 30; s++) { var c = Chars.BuildFighter(new FighterSpec { Name = "B", Sect = "vodang", Branch = "votong", Lvl = 20, Tier = 2, Seed = s }); foreach (var d in DanhHieu.ALL) Assert.LessOrEqual(DanhHieu.Lv(c, d), 1); }
        }
    }
}
