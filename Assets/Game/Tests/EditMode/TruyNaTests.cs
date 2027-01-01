// Truy nã quái (chủ dự án 25/12/2026, Economy.BOUNTY_*): không giới hạn số lần mỗi ngày (26/12/2026), bộ đếm về 0 lúc 00:00 và lệnh dở qua
// nửa đêm tính cho ngày mới; lần bội của 5 phải hạ 20 × số lần con và thêm 22 bạc × số lần, kinh nghiệm bằng số con phải hạ nhân kinh
// nghiệm một con quái cùng cấp; auto tự làm truy nã quái (Bot.Hunt), dừng khi người chơi tự đi. Chủ dự án 28/12/2026: tự làm truy nã quái
// không xen truy nã sát thủ; sát thủ là nút riêng (Bot.KillerRun) đi đúng một lượt rồi làm tiếp việc cũ.
using System;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class TruyNaTests
    {
        static Game NewGame(double lvl = 30)
        {
            var c = Chars.NewChar("Thử", new NewLook { Species = "cao" }, BotConfig.DefaultBot(), Economy.SIM_EPOCH);
            var g = new Game(c, 3); c.Lvl = lvl; g.Refresh(); return g;
        }
        /// <summary>Đứng cạnh Bổ đầu của thành đang đứng (không có thì của thành đầu)</summary>
        static void AtBounty(Game g)
        {
            var n = World.NpcOfRole(g.Map.Def.Id, "bounty") ?? World.NpcOfRole(World.HOME, "bounty");
            if (g.Map.Def.Id != n.Map) g.Enter(n.Map);
            g.Player.X = n.X; g.Player.Y = n.Y + 1;
        }
        static double NextMidnight(Game g) => (Economy.DayOf(g.C.Epoch) + 1) * 86400e3 - Economy.TZ_OFFSET_H * 3600e3;
        [Test]
        public void KhongGioiHanLanMoiNgayVaLenhLon()
        {
            var g = NewGame(); var c = g.C;
            Assert.AreEqual(Economy.Vang(1) + Economy.Bac(76), Economy.Bac(22 * 50), "lần 50 thêm 1.100 bạc, tức 1 vàng 76 bạc");
            // Không giới hạn số lần mỗi ngày (chủ dự án 26/12/2026): quá lần 50 vẫn nhận được, lần lớn vẫn theo bội của 5
            for (int a = 1; a <= 55; a++)
            {
                AtBounty(g); Assert.IsTrue(g.AcceptBounty(), "lần " + a); Assert.AreEqual(a, g.BountyNth());
                var b = c.Bounty;
                if (a % 5 == 0) Assert.AreEqual(20 * a, b.Need, "lần lớn " + a + " hạ 20 × số lần");
                else Assert.That(b.Need, Is.InRange(20, 30), "lần " + a);
                b.N = b.Need; var r = g.BountyReward();
                // Chủ dự án 28/12/2026: kinh nghiệm nhân 1,15; chủ dự án chốt 31/12/2026: thêm 1% kinh nghiệm của cấp, lệnh lớn (bội của 5) 3%
                bool big = a % 5 == 0;
                Assert.AreEqual(Js.Round(World.MobXpAt(c.Lvl) * b.Need * 1.15) + Js.Round(World.XpNeed(c.Lvl, c.Rebirth) * (big ? 0.03 : 0.01)), r.Xp, "kinh nghiệm lần " + a);
                // Chủ dự án 27/12/2026: lệnh thường gấp ba tiền, lệnh lớn thêm 30% tiền cùng 5 hộp nguyên liệu, 50 điểm luyện, 3 Điểm Tiếu Y. Chủ dự án
                // 28/12/2026: mỗi lệnh 2 linh thạch, lệnh lớn thứ a được max(floor(1 + a / 20), 4)
                Assert.AreEqual(Js.Round((40 + 26 * c.Lvl + (big ? Economy.Bac(22 * a) : 0)) * (big ? 1.3 : 3)), r.Money, "tiền lần " + a);
                Assert.AreEqual(big ? Math.Max(Math.Floor(1 + a / 20.0), 4) : 2, r.LsT, "linh thạch lần " + a);
                // Hộp Hên Xui (chủ dự án 01/01/2027): lệnh thường 3, lệnh lớn 25
                Assert.IsTrue(big ? r.Boxes == 25 && r.TuVi == 50 && r.TieuY == 3 : r.Boxes == 3 && r.TuVi == 0 && r.TieuY == 0, "quà thêm lần " + a);
                // Chủ dự án chốt 29/12/2026: mỗi lệnh 1 danh vọng, lệnh lớn (bội của 5) 3 danh vọng thay cho 1
                Assert.AreEqual(big ? 3 : 1, r.Fame, "danh vọng lần " + a);
                // Chủ dự án chốt 30/12/2026: lệnh lớn 3 Túi Quà Võ Lâm (11 lệnh lớn là 33 túi, chưa chạm trần ngày)
                Assert.AreEqual(big ? 3 : 0, r.Tq, "Túi Quà Võ Lâm lần " + a); double tq0 = g.TqHave();
                double m0 = c.Money, lst0 = c.LsT, tv0 = c.TuVi, ty0 = c.Mats[ThoiTrang.K_PTS], bx0 = g.GoodsHave(SuKienThang.HOP, false), fm0 = c.Fame;
                Assert.IsTrue(g.TurnInBounty()); Assert.AreEqual(m0 + r.Money, c.Money); Assert.AreEqual(fm0 + (big ? 3 : 1), c.Fame, "cộng danh vọng lần " + a);
                Assert.AreEqual(lst0 + r.LsT, c.LsT); Assert.AreEqual(Math.Min(g.TuViMax, tv0 + r.TuVi), c.TuVi); Assert.AreEqual(ty0 + r.TieuY, c.Mats[ThoiTrang.K_PTS]);
                Assert.AreEqual(bx0 + r.Boxes, g.GoodsHave(SuKienThang.HOP, false), "hộp đúng số, không nhân ba");
                Assert.AreEqual(tq0 + r.Tq, g.TqHave(), "cộng Túi Quà Võ Lâm lần " + a);
                Assert.AreEqual(a, g.BountyToday()); Assert.AreEqual(0, g.BountyNth(), "trả xong thì xóa thứ tự");
            }
            // Qua 00:00 giờ Việt Nam: đếm lại từ lần 1
            double mid = NextMidnight(g);
            c.Epoch = mid - 1000; Assert.AreEqual(55, g.BountyToday(), "23:59:59 vẫn là hôm nay");
            c.Epoch = mid + 1000; Assert.AreEqual(0, g.BountyToday()); Assert.IsNull(g.BountyWhy());
            AtBounty(g); Assert.IsTrue(g.AcceptBounty()); Assert.AreEqual(1, g.BountyNth());
            // Hai ví dụ chủ dự án đưa: lệnh 10 được 4 linh thạch, lệnh 100 được 6
            Assert.AreEqual(4, Economy.BountyLsT(10, true)); Assert.AreEqual(6, Economy.BountyLsT(100, true)); Assert.AreEqual(2, Economy.BountyLsT(7, false));
        }

        [Test]
        public void LenhDoQuaNuaDemTinhChoNgayMoi()
        {
            // Lệnh lần 37 của ngày n mà 00:02 ngày n+1 mới xong: không bị hủy, trả thì tính là lần 1 của ngày n+1 (chủ dự án 26/12/2026)
            var g = NewGame(); var c = g.C;
            c.Mats[Economy.K_BOUNTY_DAY] = Economy.DayOf(c.Epoch); c.Mats[Economy.K_BOUNTY_N] = 36;
            AtBounty(g); Assert.IsTrue(g.AcceptBounty()); Assert.AreEqual(37, g.BountyNth());
            c.Epoch = NextMidnight(g) + 2 * 60e3;
            for (int i = 0; i < 20; i++) { g.Tick(0.05); g.Events.Clear(); }
            Assert.IsTrue(c.Bounty.On, "qua nửa đêm mà lệnh đang làm bị hủy");
            Assert.AreEqual(0, g.BountyToday(), "qua nửa đêm bộ đếm về 0");
            c.Bounty.N = c.Bounty.Need; AtBounty(g); Assert.IsTrue(g.TurnInBounty());
            Assert.AreEqual(1, g.BountyToday(), "trả sau nửa đêm tính là lần 1 của ngày mới");
            AtBounty(g); Assert.IsTrue(g.AcceptBounty()); Assert.AreEqual(2, g.BountyNth());
        }

        [Test]
        public void LenhNhanTuBanCuKhongTinhLaLenhLon()
        {
            var g = NewGame(); var c = g.C;
            AtBounty(g); Assert.IsTrue(g.AcceptBounty());
            // Save cũ: lệnh nhận trước khi có giới hạn ngày không có thứ tự, thưởng như lệnh thường và vẫn tính một lần hôm nay
            c.Mats.Delete(Economy.K_BOUNTY_NTH); c.Bounty.N = c.Bounty.Need;
            Assert.AreEqual(Js.Round((40 + 26 * c.Lvl) * 3), g.BountyReward().Money); Assert.AreEqual(Economy.BOUNTY_BOX, g.BountyReward().Boxes, "hộp của lệnh thường");
            Assert.IsTrue(g.TurnInBounty()); Assert.AreEqual(1, g.BountyToday());
        }

        [Test]
        public void AutoTuLamTruyNaRoiDungKhiTuDi()
        {
            var c = Chars.SimChar("Bổ khoái", BotConfig.DefaultBot(), "tho"); c.Bot.AutoQuest = false; var g = new Game(c, 7);
            c.Lvl = 20; Assert.IsTrue(g.TestBoost("duonggia")); c.Lvl = 20; g.Refresh();
            var b = new LacKiem.Bot.Bot(g);
            Assert.IsNull(b.StartHunt()); Assert.IsTrue(b.On && b.Hunt);
            int stuck = 0;
            for (int i = 0; i < 72000 * 2 && g.BountyToday() < 2; i++)
            {
                g.Tick(0.05); b.Tick(0.05);
                foreach (var e in g.Events) { b.OnEvent(e); if (e is LogEvent l && l.Text.StartsWith("Bị kẹt", StringComparison.Ordinal)) stuck++; }
                g.Events.Clear();
            }
            Assert.GreaterOrEqual(g.BountyToday(), 2, "auto chạy 2 giờ mà chưa trả đủ 2 lệnh truy nã (đang: " + b.Status + ")");
            Assert.IsTrue(b.Hunt, "auto tự dừng truy nã giữa chừng"); Assert.LessOrEqual(stuck, 1, "auto bị kẹt khi làm truy nã");
            // Người chơi tự di chuyển: dừng hẳn, không chỉ nhường tay lái
            b.Moved(); Assert.IsFalse(b.Hunt); Assert.IsFalse(b.On);
            // Không giới hạn số lần mỗi ngày (26/12/2026): đã trả 60 lần hôm nay vẫn bắt đầu được
            c.Bounty.On = false; c.Mats[Economy.K_BOUNTY_DAY] = Economy.DayOf(c.Epoch); c.Mats[Economy.K_BOUNTY_N] = 60;
            Assert.IsNull(b.StartHunt()); Assert.IsTrue(b.On && b.Hunt);
        }
    }

    /// <summary>
    /// Tự làm truy nã quái và nút một lượt truy nã sát thủ trên thế giới JX2 (Bộ đầu ở năm thành, điểm sát thủ theo killer_pos.txt; chủ dự án
    /// 28/12/2026): Bot.Hunt không xen sát thủ, Bot.KillerRun đi đúng một lượt rồi làm tiếp việc cũ
    /// </summary>
    public class TruyNaAutoJx2Tests
    {
        bool jx2Was;
        [SetUp] public void Jx2() { jx2Was = World.JX2_ONLY; World.JX2_ONLY = true; }
        [TearDown] public void Restore() => World.JX2_ONLY = jx2Was;
        static double At(int y, int mo, int d, int h, int mi) => new DateTimeOffset(y, mo, d, h, mi, 0, TimeSpan.FromHours(7)).ToUnixTimeMilliseconds();
        /// <summary>Nhân vật thử nhanh Dương Gia cấp 20, auto chỉ đánh và nhặt (như AutoTuLamTruyNaRoiDungKhiTuDi), đồng hồ game đặt ở epoch</summary>
        static (Game G, LacKiem.Bot.Bot B) HuntChar(double epoch)
        {
            var c = Chars.SimChar("Bổ khoái", BotConfig.DefaultBot(), "tho"); c.Bot.AutoQuest = false; var g = new Game(c, 7);
            c.Lvl = 20; Assert.IsTrue(g.TestBoost("duonggia")); c.Lvl = 20; c.Epoch = epoch; g.Refresh();
            return (g, new LacKiem.Bot.Bot(g));
        }
        /// <summary>Chạy game và auto từng nhịp 0,05 giây tới khi until đúng hay hết max nhịp; each chạy sau mỗi nhịp</summary>
        static void Run(Game g, LacKiem.Bot.Bot b, Func<bool> until, int max, Action each = null)
        {
            for (int i = 0; i < max && !until(); i++) { g.Tick(0.05); b.Tick(0.05); foreach (var e in g.Events) b.OnEvent(e); g.Events.Clear(); each?.Invoke(); }
        }

        [Test]
        public void TruyNaQuaiKhongXenTruyNaSatThu()
        {
            // Chủ dự án 28/12/2026 ("tôi dùng auto truy nã nó cứ làm lộn xộn"): tự làm truy nã quái lúc Bộ đầu đang công bố sát thủ (thứ Hai
            // 20:30) không tự nhận sát thủ, vẫn nhận, hạ đủ và trả lệnh quái; cả lượt chỉ ghé thành của bãi, không chạy sang thành khác
            var (g, b) = HuntChar(At(2026, 12, 28, 20, 30)); var c = g.C;
            Assert.IsTrue(SatThu.KillerOpen(c.Epoch)); Assert.GreaterOrEqual(c.Lvl, SatThu.LVL_MIN);
            Assert.IsNull(b.StartHunt());
            bool took = false; var towns = new System.Collections.Generic.HashSet<string>();
            Run(g, b, () => g.BountyToday() >= 2, 72000 * 2, () => { took |= g.StState != 0; if (g.Town) towns.Add(g.Map.Def.Id); });
            Assert.GreaterOrEqual(g.BountyToday(), 2, "chưa trả đủ 2 lệnh truy nã quái (đang: " + b.Status + ")");
            Assert.IsFalse(took, "tự làm truy nã quái mà auto tự nhận truy nã sát thủ");
            Assert.IsTrue(SatThu.KillerOpen(c.Epoch), "hết giờ công bố trước khi trả xong, thử lại với giờ sớm hơn");
            Assert.IsTrue(b.Hunt && !b.KillerRun);
            Assert.LessOrEqual(towns.Count, 2, "truy nã quái chạy qua nhiều thành: " + string.Join(", ", towns));
        }

        [Test]
        public void NutSatThuLamMotLuotRoiQuayLaiTruyNaQuai()
        {
            // Nút sát thủ riêng (chủ dự án 28/12/2026): đang tự làm truy nã quái mà bấm thì auto nhận, đi hạ, về trả đúng một lượt sát thủ, rồi
            // tự tắt cờ và làm tiếp truy nã quái; sau đó không nhận sát thủ mới dù vẫn trong giờ công bố và đã qua 5 phút
            var (g, b) = HuntChar(At(2026, 12, 28, 20, 30)); var c = g.C;
            Assert.IsNull(b.StartHunt()); Assert.IsNull(b.StartKiller()); Assert.IsTrue(b.On && b.Hunt && b.KillerRun);
            // Sát thủ dựng theo mẫu server nên có thể mạnh hơn nhân vật thử: hắn đã đứng trên map thì hạ máu hắn, test luồng của auto chứ không
            // test sức đánh
            Run(g, b, () => !b.KillerRun, 72000, () =>
            {
                var k = g.Mobs.Find(m => m.Hp > 0 && m.Name == g.StKillerName);
                if (k != null && k.Hp > k.St.HpMax * 0.05) k.Hp = k.St.HpMax * 0.05;
            });
            Assert.IsFalse(b.KillerRun, "chưa xong lượt sát thủ (đang: " + b.Status + ")");
            Assert.AreEqual(1, c.Mats[SatThu.K_DONE], "trả đúng một lần sát thủ");
            Assert.AreEqual(0, g.StState); Assert.IsTrue(b.On && b.Hunt, "xong lượt sát thủ mà không quay lại truy nã quái");
            double at0 = c.Mats[SatThu.K_AT]; bool again = false;
            // Chạy tới khi đã trả lệnh quái và đã qua 5 phút cách nhau giữa hai lần nhận sát thủ thêm một phút
            Run(g, b, () => g.BountyToday() >= 1 && c.Epoch - at0 >= (SatThu.COOLDOWN + 60) * 1000, 72000, () => again |= g.StState != 0);
            Assert.GreaterOrEqual(g.BountyToday(), 1, "quay lại truy nã quái mà chưa trả được lệnh quái (đang: " + b.Status + ")");
            Assert.IsFalse(again, "xong lượt mà auto lại nhận sát thủ"); Assert.AreEqual(at0, c.Mats[SatThu.K_AT]); Assert.AreEqual(1, c.Mats[SatThu.K_DONE]);
            Assert.IsTrue(SatThu.KillerOpen(c.Epoch), "hết giờ công bố trước khi trả xong, thử lại với giờ sớm hơn");
            Assert.IsTrue(c.Epoch - at0 >= SatThu.COOLDOWN * 1000, "chưa qua 5 phút nên không thử được việc không nhận lại");
        }

        [Test]
        public void NutSatThuKhiAutoTatVaNgoaiGioCongBo()
        {
            // Ngoài giờ công bố (thứ Sáu): nút báo lý do của Bộ đầu, không bật auto
            var (g, b) = HuntChar(At(2027, 1, 1, 21, 0));
            Assert.AreEqual(SatThu.SAY_CLOSED, b.StartKiller()); Assert.IsFalse(b.On || b.KillerRun);
            // Bấm lúc auto đang tắt: auto bật để đi lượt sát thủ, không bật truy nã quái; người chơi tự di chuyển thì thôi lượt và tắt auto
            var (g2, b2) = HuntChar(At(2026, 12, 28, 20, 30));
            Assert.IsNull(b2.StartKiller()); Assert.IsTrue(b2.On && b2.KillerRun && !b2.Hunt);
            b2.Moved(); Assert.IsFalse(b2.On || b2.KillerRun);
            // Đang tự làm truy nã quái: tự di chuyển thì dừng cả lượt sát thủ lẫn truy nã quái như trước
            Assert.IsNull(b2.StartHunt()); Assert.IsNull(b2.StartKiller()); b2.Moved(); Assert.IsFalse(b2.On || b2.KillerRun || b2.Hunt);
        }
    }
}
