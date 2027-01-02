// Chuyển môn phái bằng Tu Luyện Châu (Data/ChuyenPhai.cs, Sim/Game.ChuyenPhai.cs, docs/thiet-ke/chuyen-phai.md; chủ dự án chốt 02/01/2027)
using System.Linq;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class ChuyenPhaiTests
    {
        bool jx2Was;
        [SetUp]
        public void Nap()
        {
            jx2Was = World.JX2_ONLY; World.JX2_ONLY = true;
            if (!Jx2Items.LoadDefault()) Assert.Ignore("chưa có Jx2Data/items.tsv");
        }
        [TearDown] public void Bo() => World.JX2_ONLY = jx2Was;

        static void Give(Game g, string id, double n, bool locked = false) => g.C.Mats[Shops.MatKey(id, locked)] = n;
        static double Have(Game g, string id) => g.GoodsHave(id, true) + g.GoodsHave(id, false);
        static void Stand(Game g, string npc) { var n = World.Npc(npc); Assert.IsNotNull(n, npc); g.Enter(n.Map, new Pt(n.X + 1, n.Y)); g.Player.X = g.Player.Px = n.X + 1; g.Player.Y = g.Player.Py = n.Y; }
        /// <summary>Thiếu Lâm Võ Tông cấp 90 đã trùng sinh một lần, mặc đồ thử, ngoài trận</summary>
        static Game Hero()
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 5);
            Assert.IsTrue(g.TestBoost("thieulam", "votong")); c.Lvl = 90; c.Rebirth = 1; g.Refresh(); g.CombatT = 99;
            return g;
        }
        static int Worn(Char c) { int n = 0; foreach (var kv in c.Equip) if (kv.Value != null && !ThoiTrang.Is(kv.Value)) n++; return n; }

        [Test]
        public void DoiOSuGia()
        {
            var g = Hero(); var c = g.C; Stand(g, "jx100_23");
            Assert.AreEqual("Tu Luyện Châu", ItemLooks.Goods(ChuyenPhai.TLC).Name); Assert.IsTrue(Shops.IsHeld(ChuyenPhai.TLC));
            StringAssert.Contains("chuyển sang phái", Shops.UseLine(ChuyenPhai.TLC, false));
            StringAssert.Contains(ItemLooks.Goods(TrangBiBo.KIM).Name, g.CpBuyWhy());
            foreach (var (id, n) in ChuyenPhai.COST) Give(g, id, n, true);
            Give(g, "nu_oa_tinh_thach", 2, true); StringAssert.Contains(ItemLooks.Goods("nu_oa_tinh_thach").Name, g.CpBuyWhy());
            Give(g, "nu_oa_tinh_thach", 3, true);
            Assert.IsTrue(g.CpBuy(), g.CpBuyWhy());
            foreach (var (id, _) in ChuyenPhai.COST) Assert.AreEqual(0, Have(g, id), id);
            Assert.AreEqual(1, g.GoodsHave(ChuyenPhai.TLC, true), "Tu Luyện Châu luôn khóa");
        }

        [Test]
        public void ChuyenPhaiVaQuayLai()
        {
            var g = Hero(); var c = g.C; Give(g, ChuyenPhai.TLC, 1, true);
            string vb = Skills.BranchesOf("vodang")[0].Id;
            // Chưa trùng sinh thì không cho
            c.Rebirth = 0; StringAssert.Contains("trùng sinh", g.CpWhy("vodang", vb)); c.Rebirth = 1;
            // Danh sách bỏ nhánh đang theo, có nhánh khác cùng phái
            var ts = g.CpTargets();
            Assert.IsFalse(ts.Contains(("thieulam", "votong"))); Assert.IsTrue(ts.Exists(x => x.Sect == "thieulam" && x.Branch != "votong")); Assert.IsTrue(ts.Contains(("vodang", vb)));
            StringAssert.Contains("Không chuyển sang", g.CpWhy("thieulam", "votong"));
            g.CombatT = 0; StringAssert.Contains("chiến đấu", g.CpWhy("vodang", vb)); g.CombatT = 99;
            // Hành trang phải đủ chỗ cho mọi trang bị đang mặc
            int worn = Worn(c); Assert.Greater(worn, 3);
            while (Chars.BagFree(c) >= worn) c.Bag.Add(Items.MakeItem(new Rng(c.NextId), c.NextId++, "vodang", c.Lvl, 1, "ring", null, null));
            StringAssert.Contains("ô trống", g.CpWhy("vodang", vb));
            while (Chars.BagFree(c) < worn) c.Bag.RemoveAt(c.Bag.Count - 1);
            // Chiêu trấn phái của Võ Tông lên cấp 7 (luyện bằng số lần tung) để kiểm lưu riêng
            var tran = Skills.Of("thieulam", "votong").First(s => (s.Sk ?? 0) > 0); c.Skills[tran.Id] = 7;
            int bag0 = c.Bag.Count; double fame = c.Fame;

            Assert.IsNull(g.CpWhy("vodang", vb));
            Assert.IsTrue(g.CpChange("vodang", vb), g.CpWhy("vodang", vb));
            Assert.AreEqual("vodang", c.Sect); Assert.AreEqual(vb, c.Branch); Assert.AreEqual(0, Have(g, ChuyenPhai.TLC));
            Assert.AreEqual(0, Worn(c), "cởi hết trang bị"); Assert.AreEqual(bag0 + worn, c.Bag.Count, "trang bị vào hành trang");
            Assert.IsFalse(c.Skills.Keys().Any(k => Skills.SKILL[k]?.Sect == "thieulam"), "bỏ võ công phái cũ");
            Assert.AreEqual(7, c.Mats[ChuyenPhai.K_TRAN + tran.Id], "lưu cấp trấn phái");
            // Võ công phái mới học sẵn tới cấp cao nhất đủ điều kiện (chỉ còn thiếu kinh nghiệm, tiền hay luật khác), không tốn gì
            var mine = Skills.Of("vodang", vb); Assert.Greater(c.Skills[mine[0].Id], 0);
            foreach (var s in mine) if (Skills.IsNew(s)) { var w = g.LearnWhy(s.Id); Assert.IsTrue(w != null && w != "xp" && w != "money", s.Id + " còn học được: " + w); }
            Assert.Greater(mine.Count(s => c.Skills[s.Id] > 1), 3, "nhiều chiêu đã lên cấp");
            // Tẩy tiềm năng; danh vọng giữ nguyên
            Assert.AreEqual(g.PotTotal(), c.AttrPts, 1e-9); Assert.AreEqual(fame, c.Fame);

            // Quay lại Thiếu Lâm Võ Tông: trấn phái lấy lại cấp 7
            Give(g, ChuyenPhai.TLC, 1, true);
            Assert.IsTrue(g.CpChange("thieulam", "votong"), g.CpWhy("thieulam", "votong"));
            Assert.AreEqual(7, c.Skills[tran.Id]); Assert.IsFalse(c.Skills.Keys().Any(k => Skills.SKILL[k]?.Sect == "vodang"));
        }
    }
}
