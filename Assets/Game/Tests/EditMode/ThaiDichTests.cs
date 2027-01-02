// Tiên Thiên Thái Dịch Hỗn Nguyên Công (Data/ThaiDich.cs, Sim/Game.ThaiDich.cs; docs/thiet-ke/tiem-nang.md mục 6): luật jiuzhuan_head.lua của
// server với số lần chủ dự án chốt 29/12/2026 (100 lần), đổi 1.000 Thái Dịch Hỗn Nguyên Công Đồ lấy phổ, hộp, rương ở Ngự Các, bảng thưởng Sự kiện tháng
using System.Linq;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class ThaiDichTests
    {
        bool jx2Was;
        [SetUp] public void Jx2() { jx2Was = World.JX2_ONLY; World.JX2_ONLY = true; }
        [TearDown] public void Restore() => World.JX2_ONLY = jx2Was;

        const double DT = 0.05;
        static Game NewGame(double lvl = 99)
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot());
            var g = new Game(c, 1); Assert.IsTrue(g.TestBoost("vodang")); c.Lvl = lvl; g.Refresh(); return g;
        }
        static void Stand(Game g)
        {
            var n = World.Npc(ThaiDich.NPC); Assert.IsNotNull(n);
            if (g.Map.Def.Id != n.Map) g.Enter(n.Map, new Pt(n.X, n.Y));
            g.Player.X = g.Player.Px = n.X; g.Player.Y = g.Player.Py = n.Y + 1; g.Player.Path.Clear(); g.Events.Clear();
            Assert.IsTrue(g.NearNpc(ThaiDich.NPC));
        }
        static void Give(Game g, string id, double n, bool locked = false) { var k = Shops.MatKey(id, locked); g.C.Mats[k] = g.C.Mats[k] + n; }
        static double Have(Game g, string id) => g.GoodsHave(id, true) + g.GoodsHave(id, false);

        [Test]
        public void TruongLaoVoLam()
        {
            // Trưởng lão Võ Lâm ở Biện Kinh: ô đi được, không chung ô, đi bộ tới được
            var n = World.Npc(ThaiDich.NPC); Assert.IsNotNull(n); Assert.AreEqual(ThaiDich.ROLE, n.Role); Assert.AreEqual("jx200", n.Map); Assert.AreEqual(ThaiDich.NPC_NAME, n.Name);
            var m = Jx2Maps.ALL[n.Map]; var blk = m.Block();
            Assert.AreEqual(0, blk[(int)n.Y * m.N + (int)n.X], "đứng trên ô chặn");
            Assert.AreEqual(1, World.NpcsOf(n.Map).Count(o => (int)o.X == (int)n.X && (int)o.Y == (int)n.Y), "chung ô");
            var g = NewGame(); g.Enter(n.Map); g.Events.Clear(); g.GoNpc(n.Id);
            for (int i = 0; i < 20 * 180 && !g.NearNpc(n.Id); i++) { g.Tick(DT); g.Events.Clear(); }
            Assert.IsTrue(g.NearNpc(n.Id), "đi bộ tới trưởng lão");
        }

        [Test]
        public void LuyenTheoServer()
        {
            var g = NewGame(98); var c = g.C; Stand(g);
            // Dưới cấp 99 không luyện được; từ 99 trở lên được (server chỉ đúng 99)
            Assert.AreEqual(ThaiDich.SAY_LOW, g.TdWhy()); Assert.IsFalse(g.TdLuyen());
            c.Lvl = 99; double xp = g.TdXp(); Assert.AreEqual(19800000, xp, 1e-6, "2 tỷ kinh nghiệm JX2 quy theo tỉ lệ Túi Quà ở cấp 99");
            Assert.AreEqual(0, ThaiDich.Xp(World.LEVEL_MAX), "cấp tối đa không tích được kinh nghiệm nên không phải nộp");
            c.Xp = xp - 1; StringAssert.Contains("kinh nghiệm của ngươi không đủ", g.TdWhy());
            // Lần đầu không cần phổ: trừ kinh nghiệm, +5 điểm tiềm năng chưa cộng
            c.Xp = xp + 7; double pts0 = c.AttrPts, total0 = g.PotTotal();
            Assert.IsNull(g.TdWhy()); Assert.IsTrue(g.TdLuyen());
            Assert.AreEqual(1, g.TdN); Assert.AreEqual(7, c.Xp, 1e-6); Assert.AreEqual(pts0 + 5, c.AttrPts); Assert.AreEqual(total0 + 5, g.PotTotal());
            Assert.AreEqual(5, g.TdPts()); Assert.AreEqual(g.TlAttrBonus() + 5, g.BonusPts());
            // Mỗi tuần một lần
            c.Xp = xp; Assert.AreEqual(ThaiDich.WHY_WEEK, g.TdWhy()); Assert.IsFalse(g.TdLuyen()); Assert.AreEqual(1, g.TdN);
            // Tuần sau: từ lần thứ hai cần phổ
            c.Epoch += 7 * 86400e3; Assert.AreEqual(ThaiDich.WHY_PHO, g.TdWhy());
            Give(g, ThaiDich.PHO, 1); Assert.IsNull(g.TdWhy()); Assert.IsTrue(g.TdLuyen());
            Assert.AreEqual(2, g.TdN); Assert.AreEqual(0, Have(g, ThaiDich.PHO), "nộp phổ"); Assert.AreEqual(pts0 + 10, c.AttrPts);
            // Phải đứng cạnh trưởng lão
            c.Epoch += 7 * 86400e3; Give(g, ThaiDich.PHO, 1); c.Xp = xp; g.Player.X += 10; StringAssert.Contains("Phải đứng gần", g.TdWhy()); Assert.IsNull(g.TdWhy(false));
            // Trần 100 lần (server 10)
            Stand(g); c.Mats[ThaiDich.K_N] = ThaiDich.MAX - 1; Assert.IsTrue(g.TdLuyen()); Assert.AreEqual(ThaiDich.MAX, g.TdN); Assert.AreEqual(500, g.TdPts());
            c.Epoch += 7 * 86400e3; Give(g, ThaiDich.PHO, 1); c.Xp = xp;
            Assert.AreEqual(string.Format(ThaiDich.WHY_FULL, "100"), g.TdWhy()); Assert.IsFalse(g.TdLuyen());
        }

        [Test]
        public void GiuDiemKhiTayDiemTrungSinhBaiSu()
        {
            var g = NewGame(); var c = g.C; c.Mats[ThaiDich.K_N] = 3;
            // Bái sư (đổi phái) và nút thử đặt lại tiềm năng bằng PotTotal: vẫn có 15 điểm Thái Dịch
            Assert.IsTrue(g.TestBoost("thieulam"));
            Assert.AreEqual(g.PotTotal(), Attrs.ATTR_IDS.Sum(k => c.Attr[k]) + c.AttrPts, 1e-9);
            Assert.AreEqual(Chars.TotalPotential(c.Lvl, c.Rebirth) + Attrs.RebirthPts(c.Rebirth) + g.TlAttrBonus() + 15 + Chars.FreeStart(c), g.PotTotal(), 1e-9);
            // Tẩy điểm miễn phí (dưới cấp 30) trả lại cả phần Thái Dịch đã cộng
            c.Lvl = 20; c.Attr = Chars.EmptyAttr(); c.AttrPts = g.PotTotal(); g.AddAttr("coluc", 40); Assert.IsTrue(g.ResetAttrs());
            Assert.AreEqual(g.PotTotal(), c.AttrPts, 1e-9);
            // Trùng sinh: điểm về bảng cấp 10 cộng điểm thưởng, Thái Dịch vẫn còn
            c.Lvl = 125; c.Money = Economy.Vang(3); c.Mats["loiLuanHoi"] = 1;
            g.Enter("lacha"); g.GoNpc("huyenco"); for (int i = 0; i < 600 && !g.Near("rebirth"); i++) { g.Tick(DT); g.Events.Clear(); }
            Assert.IsTrue(g.Rebirth());
            Assert.AreEqual(Chars.TotalPotential(10, 1) + Attrs.RebirthPts(1) + g.TlAttrBonus() + 15 + Chars.FreeStart(c), c.AttrPts, 1e-9);
            Assert.AreEqual(3, g.TdN);
        }

        [Test]
        public void DoiPhoVaMoHopRuong()
        {
            var g = NewGame(); var c = g.C;
            // Hộp 10 tấm, rương 100 tấm; hộp khóa mở ra tấm khóa
            Give(g, ThaiDich.HOP, 1, true); Give(g, ThaiDich.RUONG, 9);
            Assert.IsNull(g.UseGoodsWhy(ThaiDich.HOP)); Assert.IsTrue(g.UseGoods(ThaiDich.HOP));
            Assert.AreEqual(10, g.GoodsHave(ThaiDich.DO, true)); Assert.AreEqual(0, Have(g, ThaiDich.HOP));
            Assert.AreEqual(9, g.UseGoodsN(ThaiDich.RUONG, 9)); Assert.AreEqual(900, g.GoodsHave(ThaiDich.DO, false));
            // 910 tấm chưa đủ 1.000
            Assert.AreEqual(ThaiDich.WHY_DOI, g.TdDoiWhy()); Assert.AreEqual(ThaiDich.WHY_DOI, g.UseGoodsWhy(ThaiDich.DO)); Assert.IsFalse(g.TdDoi());
            Give(g, ThaiDich.DO, 95);
            // Dùng tấm đồ ở Túi đồ: trừ 1.000 tấm (khóa trước), ra 1 phổ khóa vì có tấm khóa
            Assert.IsTrue(g.UseGoods(ThaiDich.DO)); Assert.AreEqual(5, Have(g, ThaiDich.DO)); Assert.AreEqual(0, g.GoodsHave(ThaiDich.DO, true));
            Assert.AreEqual(1, g.GoodsHave(ThaiDich.PHO, true));
            // Phổ không dùng ở Túi đồ, nộp ở trưởng lão
            StringAssert.Contains(ThaiDich.NPC_NAME, g.UseGoodsWhy(ThaiDich.PHO));
            // Thẻ món: tên, lời dẫn server, có dòng công dụng; hộp, rương bày ở Ngự Các mục Thông Thiên giá 25, 250 xu (gấp đôi ra linh thạch)
            foreach (var kv in ThaiDich.LOOKS) { Assert.AreSame(kv.Value, ItemLooks.Goods(kv.Key)); Assert.IsNotNull(Shops.UseLine(kv.Key, false)); StringAssert.EndsWith(".", kv.Value.Desc); }
            Assert.IsTrue(Shops.Usable(ThaiDich.DO) && Shops.Usable(ThaiDich.HOP) && Shops.Usable(ThaiDich.RUONG) && !Shops.Usable(ThaiDich.PHO));
            Assert.AreEqual(50, Shops.LsTOf(ThaiDich.HOP)); Assert.AreEqual(500, Shops.LsTOf(ThaiDich.RUONG));
            Assert.AreEqual("Thông Thiên", Shops.NguCacTab(ThaiDich.HOP)); Assert.IsTrue(Shops.NGU_CAC_GOODS.Contains(ThaiDich.RUONG));
        }

        [Test]
        public void SuKienThangCoThaiDichDo()
        {
            // Thái Dịch Hỗn Nguyên Công Đồ về lại bảng thưởng bánh A, B (trọng số 2) và bánh C (trọng số 3); tổng phần giữ và phần bỏ vẫn 100, 101
            Assert.AreEqual(2, SuKienThang.AWARD1.Single(a => a.Id == ThaiDich.DO).W);
            Assert.AreEqual(3, SuKienThang.AWARD2.Single(a => a.Id == ThaiDich.DO).W);
            Assert.IsFalse(SuKienThang.DROP1.Concat(SuKienThang.DROP2).Any(d => d.Name.Contains("Thái Dịch")));
            Assert.AreEqual(100, SuKienThang.AWARD1.Sum(a => a.W) + SuKienThang.DROP1.Sum(d => d.W), 1e-9);
            Assert.AreEqual(101, SuKienThang.AWARD2.Sum(a => a.W) + SuKienThang.DROP2.Sum(d => d.W), 1e-9);
        }
    }
}
