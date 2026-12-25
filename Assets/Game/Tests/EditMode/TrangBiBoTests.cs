// Trang bị theo bộ dòng Sư môn và dòng Chiến trường (docs/thiet-ke/trang-bi-su-mon-chien-truong.md): đánh dấu dòng, không rơi ngẫu nhiên,
// trị dòng đúng bảng server, yêu cầu mặc (điểm sư môn, phe, quân hàm, công trạng).
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class TrangBiBoTests
    {
        static Game Vd()
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 7); g.StartTest("vodang", "daogia");
            g.Refresh(); g.Events.Clear(); return g;
        }

        [Test]
        public void DanhDauVaKhongRoi()
        {
            Assert.IsTrue(Jx2Items.Loaded);
            // Võ Đang Đạo gia sư môn bộ 1: Thanh Tu cân, Thanh Tu bào; Tống Đô Thống chiến bào
            var non = Jx2Items.Get("103_1401"); var ao = Jx2Items.Get("100_1401"); var dt = Jx2Items.Get("100_2231");
            Assert.AreEqual("sm", non.Line); Assert.AreEqual(1, non.LTier, 1e-9); Assert.AreEqual(200, ao.ReqSumon, 1e-9);
            Assert.AreEqual("ct", dt.Line); Assert.AreEqual("tong", dt.Side); Assert.AreEqual(3, dt.ReqRank, 1e-9);
            // không mẫu nào của hai dòng vào danh sách chọn đồ rơi, chợ bot, Khí Phường
            foreach (var slot in Items.SLOTS)
                for (int lv = 10; lv <= 120; lv += 10)
                    foreach (var t in Jx2Items.Candidates(slot, lv, null, "nam", "daogia")) Assert.IsNull(t.Line, t.Id);
        }

        [Test]
        public void TriDongTheoServer()
        {
            // Thanh Tu cân: Tăng tốc độ xuất chiêu 10% (276:1), Nội công tăng 10 (267:1): trị bảng chia 10, không nhân FIXED_K
            var live = Jx2Attrs.FixedLive(Jx2Items.Get("103_1401"));
            Assert.IsTrue(System.Array.Exists(live, a => a.K == "noinang" && System.Math.Abs(a.V - 10) < 1e-9), string.Join(",", System.Array.ConvertAll(live, a => a.K + "=" + a.V)));
            // bộ của Thanh Tu: dòng thưởng cũng theo trị bảng
            var d = Jx2Attrs.SuitOf(Jx2Items.Get("103_1401")); Assert.IsNotNull(d);
            foreach (var a in Jx2Attrs.SuitLive(d, 0)) Assert.AreNotEqual(0, a.V);
        }

        [Test]
        public void BaiSuNhanBo1()
        {
            // Tân Thủ cấp 10 vào Võ Đang Đạo gia: nhận nón, quần, vũ khí bộ 1 mặc luôn; áo cần 200 điểm sư môn nên vào hành trang
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 7);
            g.GoNpc("sugia"); for (int i = 0; i < 400 && !g.Near("sect"); i++) { g.Tick(0.05); g.Events.Clear(); }
            c.Lvl = Skills.SECT_JOIN_LVL; Assert.IsTrue(g.JoinSect("vodang", "daogia"));
            Assert.AreEqual("sm", Jx2Items.Get(c.Equip["helm"]?.T)?.Line); Assert.AreEqual("sm", Jx2Items.Get(c.Equip["weapon"]?.T)?.Line);
            Assert.IsTrue(c.Bag.Exists(x => Jx2Items.Get(x.T)?.Line == "sm" && x.Slot == "armor"), "áo bộ 1 vào hành trang");
        }

        [Test]
        public void CuaHangSuMon()
        {
            // Võ Đang: ba bậc (78, 79, 80); bộ 2 cần 150 điểm sư môn để mua; bậc Tuyệt thế bán áo, vũ khí bộ 3 với giá công thức, cần 4000
            var s = Jx2Shops.SectShop("vodang"); Assert.IsNotNull(s);
            Assert.IsTrue(System.Array.Exists(s.Wares, w => Jx2Items.Get(w.T)?.Line == "sm" && Jx2Items.Get(w.T).LTier == 2 && w.Sumon == 150));
            var ao3 = System.Array.Find(s.Wares, w => Jx2Items.Get(w.T)?.LTier == 3 && Jx2Items.Get(w.T).Slot == "armor");
            Assert.IsNotNull(ao3); Assert.AreEqual(4000, ao3.Sumon, 1e-9);
            StringAssert.StartsWith("Dòng sư môn, bộ 3, cần 4000 điểm sư môn", Chars.LineReq(Jx2Items.Get(ao3.T)));
            // Sứ giả môn phái mở cửa hàng sư môn của phái người chơi; mua cần đủ điểm sư môn tích lũy, không trừ điểm
            var g = Vd(); var c = g.C; var envoy = "jx100_23";
            Assert.AreEqual("sect:vodang", g.ShopOf(envoy)?.Id);
            var b2 = System.Array.Find(s.Wares, w => w.Sumon == 150);
            var n = World.Npc(envoy); g.Enter(n.Map, new Pt(n.X, n.Y)); g.Player.X = n.X; g.Player.Y = n.Y + 1; g.Events.Clear();
            c.Sumon.Pts = 0; StringAssert.Contains("điểm sư môn", g.BuyWareWhy(envoy, b2.T) ?? "mua được");
            c.Sumon.Pts = 150; c.Money = b2.Price; var it = g.BuyWare(envoy, b2.T);
            Assert.IsNotNull(it, g.BuyWareWhy(envoy, b2.T)); Assert.AreEqual(150, c.Sumon.Pts, 1e-9, "điểm sư môn là điều kiện, không bị trừ");
        }

        [Test]
        public void YeuCauMac()
        {
            var g = Vd(); var c = g.C;
            var ao = Items.FromTpl(Jx2Items.Get("100_1401"), c.NextId++, c.Sect);
            c.Sumon.Pts = 100; StringAssert.Contains("200 điểm sư môn", Chars.EquipWhy(c, ao));
            c.Sumon.Pts = 200; Assert.IsNull(Chars.EquipWhy(c, ao));
            // Đô Thống phe Tống: cần đúng phe và quân hàm Đô thống (số 3 của server)
            var dt = Items.FromTpl(Jx2Items.Get("100_2231"), c.NextId++, c.Sect); c.Lvl = 80;
            c.Side = Points.SIDE_LIEU; StringAssert.Contains("Tống", Chars.EquipWhy(c, dt));
            c.Side = Points.SIDE_TONG; c.Merit = 0; StringAssert.Contains("quân hàm", Chars.EquipWhy(c, dt));
            c.Merit = Points.RANK_MARKS[2]; Assert.AreEqual(3, Chars.RankOf(c)); Assert.IsNull(Chars.EquipWhy(c, dt));
        }
    }
}
