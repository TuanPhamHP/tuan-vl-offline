// Dung Luyện (docs/thiet-ke/dung-luyen.md): bảng client, điều kiện mở, dung luyện qua nhiều cấp và dừng ở cấp tối đa của bậc không trừ món thừa,
// món khóa dùng trước, luyện nhanh, tăng bậc, thuộc tính chỉ có khi mặc đồ ở ô đó, nguồn tạm Ly Đảo.
using System.Linq;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class DungLuyenTests
    {
        static Game Make(bool open = true)
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); c.Sect = "thieulam"; c.Branch = Skills.BranchesOf("thieulam").FirstOrDefault()?.Id ?? "";
            if (open) { c.Rebirth = 9; c.Lvl = 90; }
            return new Game(c, 1);
        }
        static void Give(Game g, string id, double n, bool locked) { var k = Shops.MatKey(id, locked); g.C.Mats[k] = g.C.Mats[k] + n; }

        [Test]
        public void BangClient()
        {
            // Tổng kinh nghiệm một chu kỳ 50 cấp: Đầu 1.860.000, Y phục 2.325.000, Hạ y và Vũ khí 2.790.000; cấp 51 lặp lại cấp 1
            double[] cyc = { 1860000, 2325000, 2790000, 2790000 };
            for (int p = 0; p < 4; p++)
            {
                Assert.AreEqual(cyc[p], Enumerable.Range(1, 50).Sum(l => DungLuyen.ExpOf(p, l)), p.ToString());
                Assert.AreEqual(DungLuyen.ExpOf(p, 1), DungLuyen.ExpOf(p, 51));
            }
            Assert.AreEqual(10000, DungLuyen.V2At(0, 50), "Đầu cấp 50 sinh lực +10.000");
            Assert.AreEqual(400, DungLuyen.V1At(1, 50), "Y phục cấp 50 vô cụ 400");
            Assert.AreEqual(50, DungLuyen.CapOf(0, DungLuyen.MAX_RANK));
            Assert.IsFalse(DungLuyen.LiveMagic("state_defend_block_add"), "đỡ đòn chưa có cơ chế");
            Assert.IsTrue(DungLuyen.LiveMagic("state_life_max_point_add"));
        }

        [Test]
        public void DieuKienMo()
        {
            var g = Make(false); Assert.IsNotNull(g.DlOpenWhy());
            g.C.Rebirth = 9; g.C.Lvl = 89; Assert.IsNotNull(g.DlOpenWhy(), "cần cấp 90");
            g.C.Lvl = 90; Assert.IsNull(g.DlOpenWhy());
            g.C.Sect = "tanthu"; Assert.IsNotNull(g.DlOpenWhy(), "cần vào phái");
        }

        [Test]
        public void DungLuyenQuaNhieuCapDungOTranBac()
        {
            var g = Make(); var c = g.C;
            // Đầu bậc 0 tối đa cấp 10; đủ kinh nghiệm tới cấp 10 cần Σ exp[1..10]
            double need = Enumerable.Range(1, 10).Sum(l => DungLuyen.ExpOf(0, l));
            Give(g, "dl_265", 100000, false); Give(g, "dl_265", 30, true);
            Assert.IsTrue(g.DlFeed(0, "dl_265"));
            Assert.AreEqual(10, g.DlLvl(0)); Assert.AreEqual(0, g.DlXp(0), "chạm trần bậc thì bỏ kinh nghiệm dư");
            double used = System.Math.Ceiling(need / 10);
            Assert.AreEqual(0, g.GoodsHave("dl_265", true), "món khóa dùng trước");
            Assert.AreEqual(100000 + 30 - used, g.GoodsHave("dl_265", false), "món thừa không bị trừ");
            Assert.IsNotNull(g.DlFeedWhy(0, "dl_265"), "chạm trần bậc thì phải tăng bậc");
            Assert.IsNotNull(g.DlFeedWhy(0, "dl_268"), "nguyên liệu của vị trí khác");
        }

        [Test]
        public void TangBac()
        {
            var g = Make(); var c = g.C; c.Mats[DungLuyen.LvlKey(2)] = 10;
            Assert.IsNotNull(g.DlRankUpWhy(2), "thiếu vật liệu");
            foreach (var (id, n) in DungLuyen.PARTS[2].Up[0]) Give(g, id, n, false);
            Assert.IsTrue(g.DlRankUp(2)); Assert.AreEqual(1, g.DlRank(2)); Assert.AreEqual(20, g.DlCap(2));
            foreach (var (id, _) in DungLuyen.PARTS[2].Up[0]) Assert.AreEqual(0, g.GoodsHave(id, false));
            c.Mats[DungLuyen.RankKey(2)] = DungLuyen.MAX_RANK; c.Mats[DungLuyen.LvlKey(2)] = 50;
            Assert.IsNotNull(g.DlRankUpWhy(2), "bậc tối đa");
        }

        [Test]
        public void LuyenNhanh()
        {
            var g = Make(); var c = g.C; c.Mats[DungLuyen.LvlKey(1)] = 10;
            Give(g, "dl_263", 500, false); Give(g, "dl_266", 500, false); Give(g, "dl_272", 3, true);
            var plan = g.DlFeedAllPlan();
            Assert.AreEqual(503, plan.Sum(x => x.N), "bảng xác nhận liệt kê đúng số món");
            Assert.AreEqual(500, g.GoodsHave("dl_263", false), "xem trước không trừ món");
            double n = g.DlFeedAll();
            Assert.AreEqual(503, n, "Y phục đã chạm trần nên không lấy Bạch Ngân Khoáng");
            Assert.AreEqual(500, g.GoodsHave("dl_266", false));
            Assert.AreEqual(500, g.DlXp(0)); Assert.AreEqual(3, g.DlXp(3));
        }

        [Test]
        public void ThuocTinhChiKhiMacDo()
        {
            var g = Make(); var c = g.C; c.Mats[DungLuyen.RankKey(0)] = 4;
            double Hp(int lvl) { c.Mats[DungLuyen.LvlKey(0)] = lvl; return Chars.CalcStats(c).HpMax; }
            c.Equip["helm"] = null;
            Assert.AreEqual(Hp(0), Hp(50), "không mặc nón thì cấp dung luyện Đầu không cộng gì");
            var helm = Items.FromTpl(Jx2Items.Get("103_30215"), c.NextId++, c.Sect); c.Equip["helm"] = helm;
            Assume.That(Chars.IsActive(c, helm), "nón thử có hiệu lực");
            Assert.AreEqual(10000, Hp(50) - Hp(0), 1, "Đầu cấp 50: sinh lực +10.000");
        }

        [Test]
        public void NguonTamLyDao()
        {
            double w = DungLuyen.LD_FREE.Sum(x => x.W);
            Assert.AreEqual(800000, w, "phần Dung Luyện của nhóm 384 là 80%");
            var g = Make(); double before = DungLuyen.LD_FREE.Select(x => x.Id).Distinct().Sum(id => g.GoodsHave(id, true));
            for (int i = 0; i < 50; i++) g.DlDungeonDraw("Thử");
            double after = DungLuyen.LD_FREE.Select(x => x.Id).Distinct().Sum(id => g.GoodsHave(id, true));
            Assert.Greater(after, before, "50 lần rút phải ra món");
            var g2 = Make(false); g2.DlDungeonDraw("Thử");
            Assert.AreEqual(0, DungLuyen.LD_FREE.Select(x => x.Id).Distinct().Sum(id => g2.GoodsHave(id, true)), "chưa mở thì không rút");
        }

        /// <summary>Học trò Thợ rèn Lưu đổi vũ khí Chiến Cuồng lên Hào Hiệp (công thức hh): đủ vật liệu, trùng sinh 5 cấp 90, cường hóa +12 còn +7, món ra khóa</summary>
        [Test]
        public void ChienCuongLenHaoHiep()
        {
            var g = Make(false); var c = g.C; c.Rebirth = 5; c.Lvl = 90; var n = World.Npc(TrangBiBo.UP_NPC);
            g.Enter(n.Map, new Pt(n.X, n.Y)); g.Player.X = n.X; g.Player.Y = n.Y + 1;
            Assume.That(Jx2Items.Get("3_30724") != null, "items.tsv có vũ khí Hào Hiệp (gen_items.py)");
            var w = Items.FromTpl(Jx2Items.Get("3_30143"), c.NextId++, c.Sect); c.Bag.Add(w); w.Plus = 13;
            var p = g.CtPairOf(w, TrangBiBo.UP_NPC); Assert.IsNotNull(p); Assert.AreEqual("3_30724", p.To);
            StringAssert.Contains("Dung Luyện Thạch", g.CtUpWhy(w, TrangBiBo.UP_NPC));
            Give(g, DungLuyen.DUNG_LUYEN_THACH, 25, false); Give(g, DungLuyen.VAY_KY_LAN, 1, false); Give(g, "thien_mon_kim_lenh", 3, false); Give(g, "thien_cang_lenh", 2, false);
            c.Rebirth = 4; StringAssert.Contains("trùng sinh", g.CtUpWhy(w, TrangBiBo.UP_NPC)); c.Rebirth = 5;
            Assert.IsNull(g.CtUpWhy(w, TrangBiBo.UP_NPC));
            var ni = g.CtUp(w, TrangBiBo.UP_NPC); Assert.IsNotNull(ni);
            Assert.AreEqual("3_30724", ni.T); Assert.AreEqual(7, ni.Plus, 1e-9, "từ +12 còn +7"); Assert.AreEqual(true, ni.Bind);
            Assert.AreEqual(0, g.GoodsHave(DungLuyen.DUNG_LUYEN_THACH, false));
            Assert.AreEqual(0, TrangBiBoCt.HhPlus(11)); Assert.AreEqual(400, Shops.LsTOf(DungLuyen.DUNG_LUYEN_THACH), 1e-9, "Ngự Các 200 xu (400 linh thạch)");
        }
    }
}
