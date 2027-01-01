// Món bảng thưởng phó bản dùng được với hệ game đã có (Data/MonPhoBan.cs, Sim/Game.MonPhoBan.cs; docs/thiet-ke/mon-pho-ban.md)
using System;
using System.Linq;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class MonPhoBanTests
    {
        bool jx2Was;
        [SetUp] public void Jx2() { jx2Was = World.JX2_ONLY; World.JX2_ONLY = true; }
        [TearDown] public void Restore() => World.JX2_ONLY = jx2Was;

        static Game Hero()
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 3);
            Assert.IsTrue(g.TestBoost("vodang")); c.Lvl = 80; g.Refresh(); return g;
        }
        static void Give(Game g, string id, double n = 1) => g.C.Mats[Shops.MatKey(id, true)] = n;
        static double Have(Game g, string id) => g.GoodsHave(id, true) + g.GoodsHave(id, false);

        [Test]
        public void DuLieu()
        {
            foreach (var kv in MonPhoBan.LOOKS)
            {
                Assert.AreSame(kv.Value, ItemLooks.Goods(kv.Key), kv.Key); Assert.IsTrue(Shops.Usable(kv.Key), kv.Key);
                StringAssert.StartsWith("jx2goods:", kv.Value.Art);
            }
            // Bảng thưởng sinh lại: không còn dòng chỉ có tên cho các món này, MA_GivePopur thành tu vi
            foreach (var t in new[] { LuongSonCardsGen.TABLES, DiaHuyenCungCardsGen.TABLES, ThaiNhatThapCardsGen.TABLES })
                foreach (var c in t.Values.SelectMany(x => x))
                {
                    if (c.G == 2 && c.D == 1 && (c.P == 30315 || c.P == 30410 || c.P == 1008 || c.P == 30367 || c.P == 30390 || c.P == 1001)) Assert.IsNotNull(c.Id, c.Name);
                    if (c.Name.StartsWith("MA_GivePopur")) Assert.Greater(c.TuVi, 0, c.Name);
                    if (c.Pot != null) foreach (var part in c.Pot.Split(',')) { var kv = part.Split(':'); Assert.IsNotNull(Economy.POTS[kv[0]][int.Parse(kv[1])], c.Pot); }
                    if (c.Id != null) Assert.IsNotNull(ItemLooks.Goods(c.Id) ?? (Shops.Usable(c.Id) || Economy.MATS[c.Id] != null ? new GoodsLook() : null), c.Id);
                }
            Assert.IsTrue(VanKiemTrungCards.FREE.Concat(VanKiemTrungCards.PAID).Where(c => c.Name == "Túi tiền").All(c => c.Id == MonPhoBan.TUI_TIEN));
        }

        [Test]
        public void DungTungMon()
        {
            var g = Hero(); var c = g.C;
            // Mảnh Tu Chân Yếu Quyết: 50 tu vi
            c.TuVi = 0; Give(g, MonPhoBan.MANH_TU_CHAN, 2); Assert.IsTrue(g.UseGoods(MonPhoBan.MANH_TU_CHAN)); Assert.AreEqual(50, c.TuVi, 1e-9); Assert.AreEqual(1, Have(g, MonPhoBan.MANH_TU_CHAN), 1e-9);
            // Thánh Vật Sư Môn: 2 điểm sư môn tích lũy và tiêu được
            if (c.Sumon == null) c.Sumon = new SectWork();
            double p0 = c.Sumon.Pts, s0 = c.Sumon.Spend; Give(g, MonPhoBan.THANH_VAT); Assert.IsTrue(g.UseGoods(MonPhoBan.THANH_VAT));
            Assert.AreEqual(p0 + 2, c.Sumon.Pts, 1e-9); Assert.AreEqual(s0 + 2, c.Sumon.Spend, 1e-9);
            // Bạch Câu Tiên Đơn: quỹ riêng 8 giờ, tiêu trước, kinh nghiệm nhân 2
            c.Mats[Economy.OFFLINE_S] = 0; c.Mats[Economy.OFFLINE_DAI_S] = 0; Give(g, MonPhoBan.BACH_CAU_TIEN); Assert.IsTrue(g.UseGoods(MonPhoBan.BACH_CAU_TIEN));
            Assert.AreEqual(8 * 3600, g.OfflineLeft(), 1e-6); c.Mats[Economy.OFFLINE_S] = 100; Assert.AreEqual(MonPhoBan.TIEN_XP, g.SpendOffline(1), 1e-9);
            // Túi tiền: 9 vàng
            double m0 = c.Money; Give(g, MonPhoBan.TUI_TIEN); Assert.IsTrue(g.UseGoods(MonPhoBan.TUI_TIEN)); Assert.AreEqual(m0 + TrangBiBo.Money(9), c.Money, 1e-6);
            // Nhân Sâm Vạn Năm: từ cấp 60, 200 viên mỗi tháng
            Give(g, MonPhoBan.NHAN_SAM_VN, 2); double xp = c.Xp, lv = c.Lvl; Assert.IsTrue(g.UseGoods(MonPhoBan.NHAN_SAM_VN)); Assert.IsTrue(c.Lvl > lv || c.Xp > xp);
            c.Mats[MonPhoBan.K_NHAN_SAM_N] = 200; StringAssert.Contains("Tháng này", g.UseGoodsWhy(MonPhoBan.NHAN_SAM_VN));
            c.Lvl = 50; c.Mats[MonPhoBan.K_NHAN_SAM_N] = 0; StringAssert.Contains("Cấp 60", g.UseGoodsWhy(MonPhoBan.NHAN_SAM_VN)); c.Lvl = 80;
            // Nhân Sâm (Vô) (quà 8.000 bánh A, B của Sự kiện tháng): mỗi viên 1 tỉ kinh nghiệm, cấp tối đa thì không dùng
            Give(g, MonPhoBan.NHAN_SAM_VO, 2); lv = c.Lvl;
            Assert.IsTrue(g.UseGoods(MonPhoBan.NHAN_SAM_VO), g.UseGoodsWhy(MonPhoBan.NHAN_SAM_VO)); Assert.Greater(c.Lvl, lv, "1 tỉ kinh nghiệm qua cấp 80");
            Assert.AreEqual(1, Have(g, MonPhoBan.NHAN_SAM_VO), 1e-9); StringAssert.Contains("1.000.000.000", Shops.UseLine(MonPhoBan.NHAN_SAM_VO, false));
            double lvS = c.Lvl; c.Lvl = World.LEVEL_MAX; StringAssert.Contains("cấp tối đa", g.UseGoodsWhy(MonPhoBan.NHAN_SAM_VO)); c.Lvl = lvS;
            // Mảnh Thiên Môn: 200 mảnh ghép 1 Thiên Môn Kim Lệnh
            Give(g, MonPhoBan.MANH_THIEN_MON, 199); StringAssert.Contains("200", g.UseGoodsWhy(MonPhoBan.MANH_THIEN_MON));
            Give(g, MonPhoBan.MANH_THIEN_MON, 200); double k0 = Have(g, TrangBiBo.KIM); Assert.IsTrue(g.UseGoods(MonPhoBan.MANH_THIEN_MON));
            Assert.AreEqual(k0 + 1, Have(g, TrangBiBo.KIM), 1e-9); Assert.AreEqual(0, Have(g, MonPhoBan.MANH_THIEN_MON), 1e-9);
            // Mảnh Thiên Cang: dùng một mảnh là kinh nghiệm, 999 mảnh ghép 1 Thiên Cang Lệnh
            Give(g, MonPhoBan.MANH_THIEN_CANG, 1000); Assert.IsTrue(g.UseGoods(MonPhoBan.MANH_THIEN_CANG)); Assert.AreEqual(999, Have(g, MonPhoBan.MANH_THIEN_CANG), 1e-9);
            double cg = Have(g, TrangBiBo.CANG); Assert.IsTrue(g.GhepManh(MonPhoBan.MANH_THIEN_CANG)); Assert.AreEqual(cg + 1, Have(g, TrangBiBo.CANG), 1e-9);
            // Bao Thiên Thạch: 100 Thiên thạch
            double tt = Have(g, WeaponKf.THIEN_THACH); Give(g, MonPhoBan.BAO_THIEN_THACH); Assert.IsTrue(g.UseGoods(MonPhoBan.BAO_THIEN_THACH)); Assert.AreEqual(tt + 100, Have(g, WeaponKf.THIEN_THACH), 1e-9);
            // Hòa Thị Bích: 2.000 vàng, dưới cấp 76 mỗi ngày một viên, cấp 50 trở xuống không dùng
            c.Lvl = 60; Give(g, MonPhoBan.HOA_THI_BICH, 3); m0 = c.Money; Assert.IsTrue(g.UseGoods(MonPhoBan.HOA_THI_BICH)); Assert.AreEqual(m0 + TrangBiBo.Money(2000), c.Money, 1e-6);
            StringAssert.Contains("mỗi ngày", g.UseGoodsWhy(MonPhoBan.HOA_THI_BICH)); c.Lvl = 90; Assert.IsNull(g.UseGoodsWhy(MonPhoBan.HOA_THI_BICH));
            c.Lvl = 50; StringAssert.Contains("Cấp 51", g.UseGoodsWhy(MonPhoBan.HOA_THI_BICH)); c.Lvl = 80;
            // Hạt giống của bảng thưởng là hạt cây Bồ Đề; hạt riêng của bản cũ trong save được gộp vào hạt Bồ Đề khi nạp
            foreach (var kv in MonPhoBan.SEED_OF) Assert.IsTrue(Plants.ALL.Any(p => p.Seed == kv.Value), kv.Value);
            c.Mats[Shops.MatKey("hat_bat_nha_nho", true)] = 2; c.Mats["hat_tu_linh"] = 1; double bd = c.Mats[Shops.MatKey("hat_bo_de_binh_dan", true)];
            var c3 = LacKiem.Save.SaveFile.Parse(LacKiem.Save.SaveFile.Serialize(c), c.Epoch); var g3 = new Game(c3, 3);
            Assert.AreEqual(bd + 2, g3.C.Mats[Shops.MatKey("hat_bo_de_binh_dan", true)], 1e-9); Assert.AreEqual(0, g3.C.Mats[Shops.MatKey("hat_bat_nha_nho", true)], 1e-9);
            Assert.GreaterOrEqual(g3.C.Mats["hat_ho_lo"], 1);
        }

        [Test]
        public void TayTuyLinhVaThienThachLinhThach()
        {
            var g = Hero(); var c = g.C; string k = Jx2Attrs.POT5[0];
            c.Attr[k] = 37; double pts = c.AttrPts; Give(g, MonPhoBan.TAY_TUY_LINH);
            Assert.IsTrue(g.TayTuyLinh(k), g.TayTuyLinhWhy(k)); Assert.AreEqual(0, c.Attr[k], 1e-9); Assert.AreEqual(pts + 37, c.AttrPts, 1e-9);
            StringAssert.Contains("không mang theo", g.TayTuyLinhWhy(k));
            // Thiên Thạch linh thạch ở Thợ rèn Lưu: vũ khí đang cầm lên +7
            var n = World.Npc(Game.SMITH_LUU); g.Enter(n.Map, new Pt(n.X + 1, n.Y)); g.Player.X = g.Player.Px = n.X + 1; g.Player.Y = g.Player.Py = n.Y;
            Give(g, MonPhoBan.TT_LINH_THACH); var w = c.Equip["weapon"]; Assert.IsNotNull(w); w.Plus = 2;
            Assert.IsTrue(g.TtLinh(), g.TtLinhWhy()); Assert.AreEqual(7, w.Plus, 1e-9); Assert.AreEqual(0, Have(g, MonPhoBan.TT_LINH_THACH), 1e-9);
        }
    }
}
