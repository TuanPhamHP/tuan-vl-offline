// Trang bị theo bộ dòng Sư môn và dòng Chiến trường (docs/thiet-ke/trang-bi-su-mon-chien-truong.md): đánh dấu dòng, không rơi ngẫu nhiên,
// trị dòng đúng bảng server, yêu cầu mặc (điểm sư môn, phe, quân hàm, công trạng), cửa hàng sư môn, điểm và thưởng chiến trường, đổi thưởng.
using System.Linq;
using System.Reflection;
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
            Assert.AreEqual(2, c.Equip["helm"].Q, 1e-9, "nón bộ 1 màu xanh dương");
        }

        [Test]
        public void MauTheoBo()
        {
            // Chủ dự án 26/12/2026: sư môn bộ 1, 2 xanh dương (2), bộ 3 tím (3), bộ 4, 5 vàng (4); chiến trường Đô Thống tím, nhánh khác vàng
            double[] sm = { 0, 2, 2, 3, 4, 4 }; int n = 0;
            foreach (var t in Jx2Items.ALL)
            {
                if (t.Line == "sm") { Assert.AreEqual(sm[(int)t.LTier], TrangBiBo.SetQ(t), 1e-9, t.Id); n++; }
                else if (t.Line == "ct") { Assert.AreEqual(t.LBranch == "ĐôThống" ? 3 : 4, TrangBiBo.SetQ(t), 1e-9, t.Id); n++; }
                // Bộ Cửu Châu, trang sức Thái Hư: màu theo bảng bộ server (CuuChauThaiHuTests)
                else if (TrangBiBo.FixedOnly(t)) Assert.GreaterOrEqual(TrangBiBo.SetQ(t), 2, t.Id);
                else Assert.AreEqual(0, TrangBiBo.SetQ(t), 1e-9, t.Id);
            }
            Assert.Greater(n, 3000);
            // Món sinh ra mang màu của bộ, nhưng chỉ số, độ bền, dòng vẫn như món phẩm Thường (không thêm dòng ngẫu nhiên theo phẩm chất)
            var ct = Items.FromTpl(Jx2Items.ALL.First(t => t.Line == "ct" && t.LBranch == "Soái"), 1, "vodang");
            Assert.AreEqual(4, ct.Q, 1e-9); Assert.AreEqual(Items.DUR_MAX(0), ct.DurMax, 1e-9); Assert.AreEqual(0, ct.Affix.Count);
            Assert.AreEqual(3, Items.FromTpl(Jx2Items.Get("100_2231"), 2, "vodang").Q, 1e-9, "Tống Đô Thống chiến bào màu tím");
            // Đồ theo bộ trong save cũ (phẩm Thường) đổi sang màu của bộ lúc dựng Game; auto không bán, không phân giải
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot());
            var old = Items.FromTpl(Jx2Items.Get("100_1401"), c.NextId++, c.Sect); old.Q = 0; c.Bag.Add(old);
            new Game(c, 7); Assert.AreEqual(2, old.Q, 1e-9);
            Assert.IsTrue(TrangBiBo.IsSet(old)); Assert.IsFalse(TrangBiBo.IsSet(new Item { T = Jx2Items.Candidates("armor", 10, null, "nam", "daogia").First().Id }));
        }

        [Test]
        public void CuaHangSuMon()
        {
            // Võ Đang: ba bậc (78, 79, 80); bộ 2 cần 150 điểm sư môn để mua; bậc Tuyệt thế bán áo, vũ khí bộ 3 với giá công thức, cần 4000
            var s = Jx2Shops.SectShop("vodang"); Assert.IsNotNull(s);
            Assert.IsTrue(System.Array.Exists(s.Wares, w => Jx2Items.Get(w.T)?.Line == "sm" && Jx2Items.Get(w.T).LTier == 2 && w.Sumon == 150));
            var ao3 = System.Array.Find(s.Wares, w => Jx2Items.Get(w.T)?.LTier == 3 && Jx2Items.Get(w.T).Slot == "armor");
            Assert.IsNotNull(ao3); Assert.AreEqual(4000, ao3.Sumon, 1e-9);
            StringAssert.StartsWith("Dòng sư môn, bộ 3, cần 4.000 điểm sư môn", Chars.LineReq(Jx2Items.Get(ao3.T)));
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
        public void BoBonNamBangMaTinh()
        {
            // Giá server: bộ 4 món thường 120 Ma Tinh + 20 vàng, vũ khí 200 + 30; bộ 5 180 + 30, vũ khí 300 + 40
            var ao4 = Jx2Items.Get("100_1431"); var ao5 = Jx2Items.Get("100_1441");
            Assert.AreEqual(120, TrangBiBo.MaTinhOf(ao4), 1e-9); Assert.AreEqual(20, TrangBiBo.VangOf(ao4), 1e-9);
            Assert.AreEqual(180, TrangBiBo.MaTinhOf(ao5), 1e-9); Assert.AreEqual(0, TrangBiBo.MaTinhOf(Jx2Items.Get("100_1401")), 1e-9);
            Assert.IsNotNull(ItemLooks.Goods(TrangBiBo.MA_TINH), "Ma Tinh thiếu thẻ");
            var g = Vd(); var c = g.C; var envoy = "jx100_23";
            // Thưởng 7 lượt Tàng Kiếm cho 10 Ma Tinh, mỗi ngày một lần
            c.Daily.Tk = TangKiem.DAILY_MAX; Assert.IsTrue(g.ClaimSeven()); Assert.AreEqual(10, g.MaTinhHave(), 1e-9); Assert.IsFalse(g.ClaimSeven());
            // Sứ giả bày bộ 4, bộ 5 của nhánh, hợp giới tính; đổi cần đủ Ma Tinh và vàng, không cần điểm sư môn
            var s = g.ShopOf(envoy); var w4 = System.Array.Find(s.Wares, w => w.T == "100_1431");
            Assert.IsNotNull(w4); Assert.AreEqual(TrangBiBo.Money(20), w4.Price, 1e-6); Assert.AreEqual(0, w4.Sumon, 1e-9);
            Assert.IsTrue(System.Array.Exists(s.Wares, w => w.T == "100_1441")); Assert.IsFalse(System.Array.Exists(s.Wares, w => Jx2Items.Get(w.T)?.LTier >= 4 && Jx2Items.Get(w.T).Branch != "daogia"));
            var n = World.Npc(envoy); g.Enter(n.Map, new Pt(n.X, n.Y)); g.Player.X = n.X; g.Player.Y = n.Y + 1; g.Events.Clear();
            c.Money = w4.Price; c.Sumon.Pts = 0; StringAssert.Contains("Ma Tinh", g.BuyWareWhy(envoy, w4.T));
            c.Mats[TrangBiBo.MA_TINH] = 120; var it = g.BuyWare(envoy, w4.T); Assert.IsNotNull(it, g.BuyWareWhy(envoy, w4.T));
            Assert.AreEqual(0, g.MaTinhHave(), 1e-9); Assert.AreEqual(0, c.Money, 1e-9);
            c.Lvl = 90; StringAssert.Contains("10.000 điểm sư môn", Chars.EquipWhy(c, it));
        }

        [Test]
        public void HongBaoVaNangBoBaLenBon()
        {
            // Hoàng Kim Đại Hồng Bao: bản trống ở Ngự Các 20 xu (40 linh thạch); dùng thì trả 999 vàng thành bản đầy, dùng bản đầy lấy lại vàng
            Assert.IsTrue(System.Array.IndexOf(Shops.NGU_CAC_GOODS, TrangBiBo.HB_TRONG) >= 0); Assert.AreEqual(40, Shops.LsTOf(TrangBiBo.HB_TRONG), 1e-9);
            var g = Vd(); var c = g.C; double hb = TrangBiBo.Money(TrangBiBo.HB_VANG);
            c.Mats[TrangBiBo.HB_TRONG] = 1; c.Money = hb - 1; StringAssert.Contains("nạp", g.UseGoodsWhy(TrangBiBo.HB_TRONG));
            c.Money = hb; Assert.IsTrue(g.UseGoods(TrangBiBo.HB_TRONG)); Assert.AreEqual(0, c.Money, 1e-6); Assert.AreEqual(1, c.Mats[TrangBiBo.HB_DAY], 1e-9);
            Assert.IsTrue(g.UseGoods(TrangBiBo.HB_DAY)); Assert.AreEqual(hb, c.Money, 1e-6);
            // Bảng cặp món của server: 278 cặp, Võ Đang đạo gia áo, kiếm bộ 3 → bộ 4
            Assert.AreEqual("100_1431", TrangBiBo.Up34("100_1421")); Assert.AreEqual("2_1431", TrangBiBo.Up34("2_1421")); Assert.IsNull(TrangBiBo.Up34("100_1431"));
            // Học trò Thợ rèn Lưu đứng ở Tương Dương; áo bộ 3 +7 với 4 Nữ Oa, 12 hồng bao, 1.200 vàng thành áo bộ 4 +0, không giao dịch được
            var n = World.Npc(TrangBiBo.UP_NPC); Assert.IsNotNull(n); Assert.AreEqual("Học trò Thợ rèn Lưu", n.Name);
            g.Enter(n.Map, new Pt(n.X, n.Y)); g.Player.X = n.X; g.Player.Y = n.Y + 1; g.Events.Clear();
            var ao = Items.FromTpl(Jx2Items.Get("100_1421"), c.NextId++, c.Sect); c.Bag.Add(ao); ao.Plus = 6;
            c.Money = TrangBiBo.Money(TrangBiBo.UP_VANG); c.Mats[TrangBiBo.HB_DAY] = 12; c.Mats[Jx2Books.K_NU_OA] = 4;
            StringAssert.Contains("+7", g.SumonUpWhy(ao)); ao.Plus = 7;
            // Đá quý đang khảm (docs/thiet-ke/da-quy.md vòng 2): món mới không có lỗ thì đá trả về hành trang bản khóa
            ao.Gem = new System.Collections.Generic.List<double> { 306, 1 };
            var ni = g.SumonUp(ao); Assert.IsNotNull(ni, g.SumonUpWhy(ao));
            Assert.IsNull(ni.Gem); Assert.AreEqual(1, g.GoodsHave(Gem.Key(3, 6), true), 1e-9);
            Assert.AreEqual("100_1431", ni.T); Assert.AreEqual(0, ni.Plus, 1e-9); Assert.AreEqual(true, ni.Bind); Assert.IsFalse(c.Bag.Contains(ao));
            Assert.AreEqual(0, c.Money, 1e-6); Assert.AreEqual(0, c.Mats[TrangBiBo.HB_DAY], 1e-9); Assert.AreEqual(0, g.NuOaHave(), 1e-9);
            // Ngọc bội không cần cường hóa: 1 Nữ Oa, 15 hồng bao
            var nb = Items.FromTpl(Jx2Items.Get("102_1421"), c.NextId++, c.Sect); c.Bag.Add(nb);
            c.Money = TrangBiBo.Money(TrangBiBo.UP_VANG); c.Mats[TrangBiBo.HB_DAY] = 14; c.Mats[Jx2Books.K_NU_OA] = 1;
            StringAssert.Contains("15 Hoàng Kim", g.SumonUpWhy(nb)); c.Mats[TrangBiBo.HB_DAY] = 15; Assert.AreEqual("102_1431", g.SumonUp(nb)?.T);
        }

        /// <summary>Học trò Thợ rèn Lưu nâng Tàng Kiếm vàng lên Thiên Chi (công thức 45–50, server tắt, chủ dự án mở 26/12/2026)</summary>
        [Test]
        public void NangThienChi()
        {
            var g = Vd(); var c = g.C; var n = World.Npc(TrangBiBo.UP_NPC);
            g.Enter(n.Map, new Pt(n.X, n.Y)); g.Player.X = n.X; g.Player.Y = n.Y + 1; g.Events.Clear();
            // Mão vàng: cần +7, tỉ lệ 2% cộng theo cường hóa (+10 thêm 5), món khóa không nâng được
            var mao = Items.FromTpl(Jx2Items.Get("103_95"), c.NextId++, c.Sect); c.Bag.Add(mao); mao.Plus = 6;
            var p = g.CtPairOf(mao, TrangBiBo.UP_NPC); Assert.IsNotNull(p); Assert.AreEqual("103_30001", p.To);
            c.Money = TrangBiBo.Money(100) * 400; c.Mats[TrangBiBo.HB_DAY] = 400; c.Mats[Jx2Books.K_NU_OA] = 400;
            StringAssert.Contains("+7", g.CtUpWhy(mao, TrangBiBo.UP_NPC)); mao.Plus = 7;
            Assert.AreEqual(2, g.CtRate(p, mao), 1e-9); mao.Plus = 10; Assert.AreEqual(7, g.CtRate(p, mao), 1e-9);
            mao.Bind = true; StringAssert.Contains("khóa", g.CtUpWhy(mao, TrangBiBo.UP_NPC)); mao.Bind = null;
            Assert.IsNull(g.CtUpWhy(mao, TrangBiBo.UP_NPC));
            // Trượt thì mất đúng 1 Hồng Bao hay 1 Nữ Oa, món giữ; thành thì ra Thiên Chi +6
            Item ni = null;
            for (int i = 0; i < 400 && ni == null; i++)
            {
                double have = c.Mats[TrangBiBo.HB_DAY] + c.Mats[Jx2Books.K_NU_OA];
                ni = g.CtUp(mao, TrangBiBo.UP_NPC);
                if (ni == null) { Assert.AreEqual(have - 1, c.Mats[TrangBiBo.HB_DAY] + c.Mats[Jx2Books.K_NU_OA], 1e-9); Assert.IsTrue(c.Bag.Contains(mao)); }
            }
            Assert.IsNotNull(ni); Assert.AreEqual("103_30001", ni.T); Assert.AreEqual(6, ni.Plus, 1e-9); Assert.IsFalse(c.Bag.Contains(mao));
            // Trang sức không cần cường hóa, ra theo dáng người làm: nữ là 102_30007..30009; mọi món ra đều có mẫu
            foreach (var from in new[] { "103_95", "103_97", "100_95", "100_97", "101_95", "101_97", "102_38", "102_39", "102_40" })
                foreach (var sx in new[] { "nam", "nu" })
                {
                    var pr = TrangBiBoCt.PairsOf(from).Single(x => TrangBiBoCt.IsThienChi(x.Recipe));
                    var to = Jx2Items.Get(TrangBiBoCt.TcTo(pr, sx)); Assert.IsNotNull(to, from + sx); StringAssert.StartsWith("Thiên Chi Tàng Kiếm", to.Name);
                    Assert.AreEqual(Jx2Items.Get(from).Slot, to.Slot);
                }
            Assert.AreEqual("102_30007", TrangBiBoCt.TcTo(TrangBiBoCt.PairsOf("102_38")[0], "nu")); Assert.AreEqual(0, TrangBiBoCt.CostOf(TrangBiBoCt.PairsOf("102_40")[0]).NeedPlus, 1e-9);
        }

        [Test]
        public void CoLinhThachVaThaiNhatLenh()
        {
            // Bảng nhóm đại tệ của Vạn Kiếm Trũng: trọng số đủ 10.000, tỉ lệ 90% của 30/40/50%
            Assert.AreEqual(10000, TrangBiBo.CL_W.Sum(), 1e-9); Assert.AreEqual(0.27, TrangBiBo.ClChance(1), 1e-9); Assert.AreEqual(0.45, TrangBiBo.ClChance(5), 1e-9);
            var g = Vd(); var c = g.C;
            // Lá miễn phí: Cổ Linh Thạch khóa, mỗi ngày tối đa 30 viên
            double got = 0; for (int i = 0; i < 200; i++) got += g.ClCard(3);
            Assert.AreEqual(30, got, 1e-9); Assert.AreEqual(30, c.Mats[Shops.MatKey(TrangBiBo.CO_LINH, true)], 1e-9); Assert.AreEqual(0, g.ClCard(3), 1e-9);
            c.Epoch += 86400e3; Assert.Greater(Enumerable.Range(0, 50).Sum(i => g.ClCard(1)), 0);
            // Dùng Cổ Linh Thạch là mở cửa hàng đổi, không mất viên; đổi áo bộ 4 300 viên, món không giao dịch được
            Assert.IsTrue(Shops.Usable(TrangBiBo.CO_LINH)); g.Events.Clear();
            double have = g.CoLinhHave();
            Assert.IsTrue(g.UseGoods(TrangBiBo.CO_LINH)); Assert.IsTrue(g.Events.Exists(e => e is NpcEvent n && n.Id == TrangBiBo.CL_SHOP)); Assert.AreEqual(have, g.CoLinhHave(), 1e-9);
            var s = g.ShopOf(TrangBiBo.CL_SHOP); var w = System.Array.Find(s.Wares, x => x.T == "100_1431"); Assert.IsNotNull(w); Assert.AreEqual(0, w.Price, 1e-9);
            Assert.AreEqual(375, TrangBiBo.ClOf(Jx2Items.Get("2_1431")), 1e-9); Assert.AreEqual(600, TrangBiBo.ClOf(Jx2Items.Get("100_1441")), 1e-9);
            StringAssert.Contains("300 Cổ Linh Thạch", g.BuyWareWhy(TrangBiBo.CL_SHOP, w.T));
            c.Mats[TrangBiBo.CO_LINH] = 300 - c.Mats[Shops.MatKey(TrangBiBo.CO_LINH, true)]; var it = g.BuyWare(TrangBiBo.CL_SHOP, w.T); Assert.IsNotNull(it, g.BuyWareWhy(TrangBiBo.CL_SHOP, w.T));
            Assert.AreEqual(true, it.Bind); Assert.AreEqual(0, g.CoLinhHave(), 1e-9);
        }

        [Test]
        public void CangKimVaHoaPhungLinh()
        {
            // Rương Vàng Boss thế giới: một lần rút, 8% Thiên Cang Lệnh, 30% Thiên Môn Kim Lệnh
            var g = Bf(); var c = g.C;
            for (int i = 0; i < 2000; i++) g.TbbBossRoll("thử");
            Assert.That(c.Mats[TrangBiBo.CANG], Is.InRange(110, 210)); Assert.That(c.Mats[TrangBiBo.KIM], Is.InRange(520, 680));
            // Hỏa Phụng Linh tuần ở NPC báo danh phe mình: Nguyên Soái 3, Tướng Quân 1, khóa, mỗi tuần một lần
            Assert.AreEqual(3, TrangBiBo.HplOf(6), 1e-9); Assert.AreEqual(1, TrangBiBo.HplOf(5), 1e-9); Assert.AreEqual(0, TrangBiBo.HplOf(4), 1e-9);
            var n = World.Npc(ChienTruong.SIGNUP_TONG); g.Enter(n.Map, new Pt(n.X, n.Y)); g.Player.X = n.X; g.Player.Y = n.Y + 1; g.Events.Clear();
            c.Merit = Points.RANK_MARKS[3]; StringAssert.Contains("Tướng Quân", g.HplWhy(ChienTruong.SIGNUP_TONG));
            c.Merit = Points.RANK_MARKS[5]; Assert.IsTrue(g.HplClaim(ChienTruong.SIGNUP_TONG));
            Assert.AreEqual(3, c.Mats[Shops.MatKey(TrangBiBo.HPL, true)], 1e-9); StringAssert.Contains("Tuần này", g.HplWhy(ChienTruong.SIGNUP_TONG));
            c.Epoch += 7 * 86400e3; Assert.IsNull(g.HplWhy(ChienTruong.SIGNUP_TONG));
            Assert.IsNotNull(g.HplWhy(ChienTruong.SIGNUP_LIEU));
        }

        [Test]
        public void NangDoChienTruong()
        {
            var g = Bf(); var c = g.C;
            void Near(string id) { var n = World.Npc(id); Assert.IsNotNull(n, id); g.Enter(n.Map, new Pt(n.X, n.Y)); g.Player.X = n.X; g.Player.Y = n.Y + 1; g.Events.Clear(); }
            // Bảng: 40 dòng giá (39b, 40 từ khi có chuỗi Hỏa Phụng), cặp Tướng Quân → Thương Ưng theo server
            Assert.AreEqual(40, TrangBiBoCtGen.COSTS.Length);
            // 35, 36 có hai cách trả: Huân chương anh hùng hay Lôi Hổ Tinh Phách (thưởng Vạn Kiếm Trũng)
            var two = TrangBiBoCt.PairsOf("103_30033").FindAll(p => p.Recipe == "35"); Assert.AreEqual(2, two.Count);
            Assert.IsTrue(two.Exists(p => TrangBiBoCt.CostOf(p).Mats.Contains(TrangBiBoCt.LHTP)) && two.Exists(p => TrangBiBoCt.CostOf(p).Mats.Contains(VanSuc.HUAN_CHUONG))); Assert.IsTrue(TrangBiBoCt.PairsOf("100_2241").Exists(p => p.Recipe == "17" && p.To == "100_30033"));
            // 17 ở Học trò Thợ rèn Lưu: chiến bào Tướng Quân +7 trong hành trang, 13 Thiên Cang, 13 Thiên Môn, 3 Nữ Oa, 60 Thiên Thạch Tinh Thạch, 6.000 vàng
            Near(TrangBiBo.UP_NPC);
            var tq = Items.FromTpl(Jx2Items.Get("100_2241"), c.NextId++, c.Sect); c.Bag.Add(tq); tq.Plus = 7;
            c.Mats[TrangBiBo.CANG] = 13; c.Mats[TrangBiBo.KIM] = 13; c.Mats[Jx2Books.K_NU_OA] = 3; c.Mats[TrangBiBoCt.TTTT] = 59; c.Money = TrangBiBo.Money(6000);
            StringAssert.Contains("Thiên Thạch Tinh Thạch", g.CtUpWhy(tq, TrangBiBo.UP_NPC)); c.Mats[TrangBiBoCt.TTTT] = 60;
            var tu = g.CtUp(tq, TrangBiBo.UP_NPC); Assert.IsNotNull(tu, g.CtUpWhy(tq, TrangBiBo.UP_NPC));
            Assert.AreEqual("100_30033", tu.T); Assert.AreEqual(0, tu.Plus, 1e-9); Assert.IsTrue(c.Bag.Contains(tu));
            // Script không khóa món ra, nhưng bảng đồ ghi Thương Ưng không giao dịch được (cột giao dịch 1) nên món là đồ khóa (TrangBiBo.Locked, chủ dự án 28/12/2026)
            Assert.AreEqual(1, Jx2Items.Get("100_30033").Trade, 1e-9); Assert.AreEqual(true, tu.Bind); Assert.AreEqual(0, c.Money, 1e-6);
            // 25: tỉ lệ nón 2% cộng thưởng cường hóa +12 (3) và công trạng 900 nghìn (7)
            var ns = Items.FromTpl(Jx2Items.Get("103_2251"), c.NextId++, c.Sect); ns.Plus = 12; c.Bag.Add(ns); c.Merit = 900000;
            var p25 = g.CtPairOf(ns, TrangBiBo.UP_NPC); Assert.AreEqual("25", p25.Recipe); Assert.AreEqual(12, g.CtRate(p25, ns), 1e-9);
            // 37 ở Hỏa Phụng Tử: Lôi Hổ Tướng khôi +7 đang mặc, theo lưu phái người chơi (Võ Đang Đạo gia); trượt giữ món và được Hỏa Phụng Tinh Hoa
            Near(TrangBiBoCt.HPT_NPC);
            var lh = Items.FromTpl(Jx2Items.Get("103_30215"), c.NextId++, c.Sect); lh.Plus = 7; c.Equip["helm"] = lh;
            Assert.AreEqual("103_30333", g.CtPairOf(lh, TrangBiBoCt.HPT_NPC)?.To);
            c.Mats[TrangBiBo.HPL] = 100; c.Mats[TrangBiBo.CANG] = 200; c.Mats[TrangBiBo.KIM] = 400; c.Mats[TrangBiBo.THAI_NHAT] = 4000;
            Item hp = null; int fails = 0;
            for (int i = 0; i < 100 && hp == null; i++) { hp = g.CtUp(c.Equip["helm"], TrangBiBoCt.HPT_NPC); if (hp == null) fails++; }
            Assert.IsNotNull(hp); Assert.AreEqual("103_30333", hp.T); Assert.AreEqual(true, hp.Bind); Assert.AreSame(hp, c.Equip["helm"]);
            Assert.AreEqual(fails, c.Mats[TrangBiBoCt.TINH_HOA], 1e-9); Assert.AreEqual(100 - fails - 1, c.Mats[TrangBiBo.HPL], 1e-9);
            // Vũ khí Hỏa Phụng sơ cấp Tướng của Đạo gia phe Tống: 40 Hỏa Phụng Tinh Hoa, 200 Thái Nhất Lệnh, món khóa
            var s = g.ShopOf(TrangBiBoCt.HPT_NPC); Assert.IsTrue(System.Array.Exists(s.Wares, w => w.T == "2_30296"));
            c.Mats[TrangBiBoCt.TINH_HOA] = 40; var wpn = g.BuyWare(TrangBiBoCt.HPT_NPC, "2_30296"); Assert.IsNotNull(wpn, g.BuyWareWhy(TrangBiBoCt.HPT_NPC, "2_30296"));
            Assert.AreEqual(true, wpn.Bind); Assert.AreEqual(0, c.Mats[TrangBiBoCt.TINH_HOA], 1e-9);
            // Thợ rèn Lưu tách đồ Tàng Kiếm: 10 Phi Yên Thạch, tốn 1 Nữ Oa và 1 Hoàng Kim Đại Hồng Bao; chế Thiên Quái Thạch 3 Phi Yên chắc chắn
            Near(Game.SMITH_LUU);
            var tk = Items.FromTpl(Jx2Items.Get("103_95"), c.NextId++, c.Sect); c.Bag.Add(tk); c.Mats[Jx2Books.K_NU_OA] = 1; c.Mats[TrangBiBo.HB_DAY] = 1;
            Assert.AreEqual(10, g.PhiYen(tk), 1e-9); Assert.AreEqual(10, c.Mats[TrangBiBoCt.PHI_YEN], 1e-9);
            Near(TrangBiBo.UP_NPC); c.Money = TrangBiBo.Money(100);
            Assert.IsTrue(g.TqMake(true)); Assert.AreEqual(1, c.Mats[TrangBiBoCt.THIEN_QUAI], 1e-9); Assert.AreEqual(7, c.Mats[TrangBiBoCt.PHI_YEN], 1e-9);
            // Nguyên liệu dùng trong hành trang
            c.Mats[TrangBiBoCt.TUI_TTTT] = 1; double t0 = c.Mats[TrangBiBoCt.TTTT]; Assert.IsTrue(g.UseGoods(TrangBiBoCt.TUI_TTTT)); Assert.AreEqual(t0 + 8, c.Mats[TrangBiBoCt.TTTT], 1e-9);
            c.Mats[TrangBiBoCt.NGAN_PHIEU] = 1; Assert.IsTrue(g.UseGoods(TrangBiBoCt.NGAN_PHIEU)); Assert.AreEqual(1000, c.Mats[TrangBiBoCt.XU], 1e-9);
            c.Mats[TrangBiBoCt.BKHB_TRONG] = 1; c.Money = TrangBiBo.Money(4000); Assert.IsTrue(g.UseGoods(TrangBiBoCt.BKHB_TRONG)); Assert.AreEqual(1, c.Mats[TrangBiBoCt.BKHB], 1e-9);
        }

        [Test]
        public void CuuThienVoCucDon()
        {
            // Dùng một lần mỗi nhân vật: lên cấp 73, danh vọng 3.000, điểm sư môn 4.000, công trạng 50.000 nếu đang thấp hơn (jiutianwujidan.lua)
            var g = Bf(); var c = g.C; c.Lvl = 40; c.Fame = 100; c.Sumon.Pts = 500; c.Merit = 0; c.Mats[TrangBiBoCt.CUU_THIEN] = 2;
            c.Side = null; StringAssert.Contains("phe", g.UseGoodsWhy(TrangBiBoCt.CUU_THIEN)); c.Side = Points.SIDE_TONG;
            double pts = c.AttrPts; Assert.IsTrue(g.UseGoods(TrangBiBoCt.CUU_THIEN));
            Assert.AreEqual(73, c.Lvl, 1e-9); Assert.AreEqual(3000, c.Fame, 1e-9); Assert.AreEqual(4000, c.Sumon.Pts, 1e-9); Assert.AreEqual(50000, c.Merit, 1e-9);
            Assert.Greater(c.AttrPts, pts); Assert.AreEqual(3, Chars.RankOf(c));
            StringAssert.Contains("đã dùng", g.UseGoodsWhy(TrangBiBoCt.CUU_THIEN)); Assert.AreEqual(1, c.Mats[TrangBiBoCt.CUU_THIEN], 1e-9);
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

        [TearDown] public void Legacy() => World.JX2_ONLY = false;
        /// <summary>Cấp 80 Võ Đang Đạo Gia phe Tống ở Biện Kinh, thế giới JX2 (như ChienTruongTests.Ready)</summary>
        static Game Bf()
        {
            World.JX2_ONLY = true;
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); c.Lvl = 80; c.Sect = "vodang"; c.Branch = "daogia"; c.Side = Points.SIDE_TONG;
            c.Skills = new JsMap<double> { [Skills.Basic("vodang", "daogia").Id] = 1 };
            var g = new Game(c, 11); g.Enter(World.HubOf(ChienTruong.MAP)); g.Refresh(); return g;
        }

        [Test]
        public void QuanHamVaThuongTranTheoServer()
        {
            Assert.AreEqual(new[] { 0.0, 15000, 50000, 80000, 120000, 250000 }, Points.RANK_MARKS);
            Assert.AreEqual("Đô Thống", Points.RANKS[2]); Assert.AreEqual("Tướng Quân", Points.RANKS[4]);
            // Thắng, tích cực 100, phe 20 người đấu 25, điểm công cộng phe 400: cân bằng 45/40; công cộng ⌊⌊20 × 1⌋ × 1,125⌋ = 22,
            // thắng ⌊600 × 1,125⌋ = 675; điểm tích lũy 697, công trạng 3 × 697
            var a = ChienTruong.Award(1, 100, 400, 20, 25, 0, 1);
            Assert.AreEqual(22, a.Public, 1e-9); Assert.AreEqual(675, a.Result, 1e-9); Assert.AreEqual(697, a.Pts, 1e-9); Assert.AreEqual(2091, a.Merit, 1e-9);
            Assert.AreEqual(0.35 * 1.125, a.Xp, 1e-9);
            // Thua, chỉ có tích cực đầu trận 20: ⌊⌊200 × 0,2⌋ × 1,125⌋ = 45; điểm trận đã 900 thì điểm tích lũy chỉ còn 100, công trạng không bị trần đó
            var b = ChienTruong.Award(-1, 20, 0, 20, 25, 0, 1); Assert.AreEqual(45, b.Pts, 1e-9); Assert.AreEqual(135, b.Merit, 1e-9);
            Assert.AreEqual(1, ChienTruong.HuanChuong(1), 1e-9); Assert.AreEqual(0, ChienTruong.HuanChuong(0), 1e-9); Assert.AreEqual(0, ChienTruong.HuanChuong(-1), 1e-9);
            var d = ChienTruong.Award(1, 100, 400, 20, 25, 900, 6); Assert.AreEqual(100, d.Pts, 1e-9); Assert.AreEqual(2091, d.Merit, 1e-9); Assert.AreEqual(0.35 * 1.125 * 3, d.Xp, 1e-9);
        }

        [Test]
        public void DiemTrongTran()
        {
            var g = Bf(); var c = g.C; Assert.IsTrue(g.EnterBattle());
            var down = typeof(Game).GetMethod("BfDown", BindingFlags.NonPublic | BindingFlags.Instance);
            var foes = g.Mobs.Where(m => m.Kind == "bf").ToList(); double me = g.Player.Id;
            // Hạ hai bot (Binh sĩ, 1 điểm): mạng thứ hai có thêm 2 điểm liên kích (chủ dự án chốt 30/12/2026, trước ⌊2/2⌋); điểm cá nhân vào điểm
            // trận, công trạng, điểm tích lũy; mỗi mạng một dòng báo
            g.Events.Clear();
            down.Invoke(g, new object[] { foes[0], me }); down.Invoke(g, new object[] { foes[1], me });
            Assert.AreEqual(4, g.Bf.Pts, 1e-9); Assert.AreEqual(4, c.MeritSpend, 1e-9); Assert.AreEqual(4, c.Merit, 1e-9); Assert.AreEqual(4, g.Bf.PubMine, 1e-9);
            Assert.AreEqual(60, g.Bf.Act, 1e-9);
            var logs = g.Events.OfType<LogEvent>().Select(e => e.Text).ToList();
            Assert.Contains($"Hạ gục {foes[0].Name}, tổng hạ gục: 1, liên kích: 1, tổng điểm: 1", logs);
            Assert.Contains($"Hạ gục {foes[1].Name}, tổng hạ gục: 2, liên kích: 2, tổng điểm: 4", logs);
            // Liên kích 4 được 1 + 4 điểm; mạng đầu không thêm
            Assert.AreEqual(0, ChienTruong.SeriesPt(1)); Assert.AreEqual(4, ChienTruong.SeriesPt(4));
            // Bị bot địch hạ: Binh sĩ mất ⌈1/3⌉ điểm trận và điểm tích lũy, công trạng ⌈1/3⌉; tích cực thêm 10; liên kích về 0
            down.Invoke(g, new object[] { g.Player, (double)foes[2].Id });
            Assert.AreEqual(3, g.Bf.Pts, 1e-9); Assert.AreEqual(3, c.MeritSpend, 1e-9); Assert.AreEqual(3, c.Merit, 1e-9); Assert.AreEqual(70, g.Bf.Act, 1e-9);
            Assert.AreEqual(1, g.Bf.PubTheirs, 1e-9);
            down.Invoke(g, new object[] { foes[3], me }); Assert.AreEqual(4, g.Bf.Pts, 1e-9);
            Assert.AreEqual("bfaward", ChatCmd.Parse("ctdoi", null).Kind); Assert.AreEqual("bfaward", ChatCmd.Parse("đổi thưởng chiến trường", null).Kind);
        }

        [Test]
        public void DoiThuongChienTruong()
        {
            var g = Bf(); var c = g.C; string npc = ChienTruong.AWARD_NPC;
            var s = g.ShopOf(npc); Assert.IsNotNull(s);
            // Mỗi giới tính: Đô Thống 3 món, Tiên Phong 2, Tướng Quân 6, Nguyên Soái 7, chỉ đồ phe mình
            // cùng 5 món Lôi Hổ Dũng Sĩ của cửa hàng Huân chương 3029
            Assert.AreEqual(23, s.Wares.Length); Assert.IsTrue(s.Wares.All(w => Jx2Items.Get(w.T).Side == Points.SIDE_TONG));
            var dt = s.Wares.First(w => Jx2Items.Get(w.T).LTier == 1); Assert.AreEqual(500 * 10000 * HanhCuoc.JX, dt.Price, 1e-6);
            StringAssert.Contains("Quân hàm", g.BuyWareWhy(npc, dt.T));
            c.Merit = 50000; StringAssert.Contains("điểm tích lũy", g.BuyWareWhy(npc, dt.T));
            c.MeritSpend = 15000; c.Money = dt.Price - 1; Assert.AreEqual("Không đủ tiền.", g.BuyWareWhy(npc, dt.T));
            c.Money = dt.Price; StringAssert.Contains("Nữ Oa", g.BuyWareWhy(npc, dt.T));
            c.Mats[Shops.MatKey(Jx2Books.K_NU_OA, true)] = 1;
            var it = g.BuyWare(npc, dt.T); Assert.IsNotNull(it, g.BuyWareWhy(npc, dt.T));
            Assert.AreEqual(0, c.MeritSpend, 1e-9); Assert.AreEqual(0, c.Money, 1e-9); Assert.AreEqual(0, g.NuOaHave(), 1e-9); Assert.AreEqual(50000, c.Merit, 1e-9);
            Assert.IsNull(Chars.EquipWhy(c, it), "đồ Đô Thống vừa đổi phải mặc được");
            // Tiên Phong cần quân hàm Tiên Phong (80.000 công trạng)
            var tp = s.Wares.First(w => Jx2Items.Get(w.T).LTier == 2); StringAssert.Contains("Tiên Phong", g.BuyWareWhy(npc, tp.T));
            // Lôi Hổ Dũng Sĩ: 180 Huân chương anh hùng và 4.444 vàng, không xét quân hàm; mặc cần 120.000 công trạng
            var ls = s.Wares.First(w => Jx2Items.Get(w.T).LBranch == "DũngSĩ"); Assert.AreEqual(4444 * 10000 * HanhCuoc.JX, ls.Price, 1e-6);
            c.Merit = 0; c.Money = ls.Price; StringAssert.Contains("Huân chương", g.BuyWareWhy(npc, ls.T));
            c.Mats[VanSuc.HUAN_CHUONG] = 180; var li = g.BuyWare(npc, ls.T); Assert.IsNotNull(li, g.BuyWareWhy(npc, ls.T));
            Assert.AreEqual(0, g.HcHave(), 1e-9); StringAssert.Contains("công trạng", Chars.EquipWhy(c, li));
        }

        [Test]
        public void BaoDanhOBienKinh()
        {
            var g = Bf(); var c = g.C; c.Side = null; string tong = ChienTruong.SIGNUP_TONG, lieu = ChienTruong.SIGNUP_LIEU;
            void Near(string id) { var n = World.Npc(id); g.Enter(n.Map, new Pt(n.X, n.Y)); g.Player.X = n.X; g.Player.Y = n.Y + 1; g.Events.Clear(); }
            // Hai NPC báo danh của server có sẵn ở Biện Kinh: Triệu Diên Niên phe Tống, Tiêu Viễn Lâu phe Liêu
            Assert.AreEqual("Triệu Diên Niên", World.Npc(tong).Name); Assert.AreEqual("Tiêu Viễn Lâu", World.Npc(lieu).Name);
            Assert.AreEqual(World.HubOf(ChienTruong.MAP), World.Npc(tong).Map);
            Near(tong); StringAssert.Contains("phe", g.SignUpWhy(tong)); Assert.IsNull(g.ShopOf(tong));
            Assert.IsFalse(g.JoinSideAt(lieu), "đứng xa mà chọn được phe");
            Near(lieu); Assert.IsTrue(g.JoinSideAt(lieu)); Assert.AreEqual(Points.SIDE_LIEU, c.Side); Assert.IsFalse(g.JoinSideAt(lieu), "phe chỉ chọn một lần");
            Assert.AreEqual("ct:lieu", g.ShopOf(lieu)?.Id);
            Near(tong); StringAssert.Contains("Tiêu Viễn Lâu", g.SignUpWhy(tong)); Assert.IsNull(g.ShopOf(tong)); Assert.IsFalse(g.SignUp(tong));
            Near(lieu); Assert.IsNull(g.SignUpWhy(lieu)); Assert.IsTrue(g.SignUp(lieu)); Assert.IsNotNull(g.Bf); Assert.AreEqual(Points.SIDE_LIEU, g.Bf.Side);
        }
    }
}
