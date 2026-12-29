// Phúc Lợi, mục Quà Online (docs/thiet-ke/phuc-loi.md): cộng giờ online, trạng thái mốc, nhận một lần, thưởng đúng bảng, qua ngày, lưu và nạp lại.
using System.Linq;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Save;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class WelfareTests
    {
        const double NOW = 1765900000000;

        static Game NewGame(double lvl = 20)
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); c.Lvl = lvl; c.Xp = 0; c.LsK = 0; c.LsT = 0; c.Epoch = NOW;
            return new Game(c, 1);
        }

        [Test]
        public void BangThuong()
        {
            // Mốc phút, tên bậc, hệ số kinh nghiệm nhân cấp (chủ dự án chốt 19/12/2026), linh thạch khóa, linh thạch (chủ dự án chốt 29/12/2026:
            // nhân 3 so với 10, 20, 30, 50 và 1, 2, 2, 4)
            var o = Welfare.ONLINE; Assert.AreEqual(4, o.Length);
            double[] min = { 10, 30, 45, 60 }, xp = { 300, 600, 900, 1200 }, lsK = { 30, 60, 90, 150 }, lsT = { 3, 6, 6, 12 }, box = { 10, 20, 30, 40 };
            string[] tier = { "Sơ Cấp", "Trung Cấp", "Cao Cấp", "Siêu Cấp" };
            for (int i = 0; i < 4; i++)
            {
                Assert.AreEqual(xp[i] * 37, Welfare.OnlineXp(i, 37), $"kinh nghiệm mốc {i} ở cấp 37");
                Assert.IsTrue(o[i].Minutes == min[i] && o[i].Tier == tier[i] && o[i].XpPerLvl == xp[i] && o[i].LsK == lsK[i] && o[i].LsT == lsT[i] && o[i].Boxes == box[i], $"mốc {i}");
            }
            // Chủ dự án 27/12/2026: mỗi mốc thêm 1 linh thạch, hộp nguyên liệu sự kiện cả ngày 100
            Assert.AreEqual(100, o.Sum(x => x.Boxes), "cả ngày 100 hộp");
            Assert.AreEqual(330, o.Sum(x => x.LsK), "cả ngày 330 linh thạch khóa (29/12/2026)"); Assert.AreEqual(27, o.Sum(x => x.LsT), "cả ngày 27 linh thạch (29/12/2026)");
            Assert.AreEqual(3000 * 37, Welfare.OnlineXp(0, 37) + Welfare.OnlineXp(1, 37) + Welfare.OnlineXp(2, 37) + Welfare.OnlineXp(3, 37), "cả ngày 3.000 × cấp");
            // Hạt giống kèm theo (chủ dự án 24/12/2026): mốc 1, 2 Bồ Đề Bình Dân, mốc 3, 4 Hồ Lô Hên Xui; mỗi mốc 2 hạt (29/12/2026: nhân 2)
            string[] seed = { "hat_bo_de_binh_dan", "hat_bo_de_binh_dan", "hat_ho_lo", "hat_ho_lo" };
            for (int i = 0; i < 4; i++) Assert.IsTrue(o[i].Seed == seed[i] && o[i].SeedN == 2 && ItemLooks.Goods(o[i].Seed) != null, $"hạt giống mốc {i}");
            Assert.AreEqual(0, Welfare.OnlineXp(0, World.LEVEL_MAX)); Assert.AreEqual(0, Welfare.OnlineXp(4, 10));
            // Hệ số theo cấp (chủ dự án 28/12/2026): cấp 1–59 giữ nguyên, 60–79 nhân 3, 80–99 nhân 5, 100–125 nhân 7
            double[] lv = { 1, 59, 60, 79, 80, 99, 100, 124 }, mul = { 1, 1, 3, 3, 5, 5, 7, 7 };
            for (int j = 0; j < lv.Length; j++)
            {
                Assert.AreEqual(mul[j], Welfare.XpLvlMul(lv[j]), $"hệ số cấp {lv[j]}");
                Assert.AreEqual(1200 * lv[j] * mul[j], Welfare.OnlineXp(3, lv[j]), $"mốc 60 phút ở cấp {lv[j]}");
            }
        }

        [Test]
        public void CongGioVaTrangThai()
        {
            var g = NewGame();
            Assert.AreEqual(0, g.OnlineToday()); Assert.AreEqual(0, g.WelfareReady());
            for (int i = 0; i < 4; i++) Assert.AreEqual(Welfare.LOCKED, g.WelfareState(i));
            // dt không dương hoặc không phải số: không đổi gì, kể cả Rev và c.Mats
            double rev = g.Rev; string before = SaveFile.Serialize(g.C);
            g.AddOnline(0); g.AddOnline(-5); g.AddOnline(double.NaN); g.AddOnline(double.PositiveInfinity);
            Assert.AreEqual(0, g.OnlineToday()); Assert.AreEqual(rev, g.Rev); Assert.AreEqual(before, SaveFile.Serialize(g.C));
            // Cộng dồn từng khung hình
            g.AddOnline(1); rev = g.Rev;
            for (int i = 0; i < 100; i++) g.AddOnline(0.25);
            Assert.AreEqual(26, g.OnlineToday(), 1e-9); Assert.AreEqual(rev, g.Rev, "chưa tới mốc thì không tăng Rev");
            g.AddOnline(599 - 26); Assert.AreEqual(Welfare.LOCKED, g.WelfareState(0));
            g.AddOnline(1); Assert.AreEqual(Welfare.READY, g.WelfareState(0)); Assert.AreEqual(rev + 1, g.Rev, "mốc vừa mở thì tăng Rev");
            Assert.AreEqual(Welfare.LOCKED, g.WelfareState(1)); Assert.AreEqual(1, g.WelfareReady());
            // Số lớn (công cụ chụp ảnh): nhận được, kẹp ở một ngày
            g.AddOnline(45 * 60 - 600); Assert.AreEqual(3, g.WelfareReady()); Assert.AreEqual(Welfare.LOCKED, g.WelfareState(3));
            g.AddOnline(1e9); Assert.AreEqual(Welfare.ONLINE_MAX, g.OnlineToday()); Assert.AreEqual(4, g.WelfareReady());
            Assert.AreEqual(Welfare.LOCKED, g.WelfareState(-1)); Assert.AreEqual(Welfare.LOCKED, g.WelfareState(4));
        }

        [Test]
        public void NhanMotLanDungBang()
        {
            var g = NewGame(20); var c = g.C;
            Assert.IsFalse(g.ClaimOnline(0), "chưa đủ giờ mà nhận được");
            g.AddOnline(3600);
            double lsK = 0, lsT = 0, box0 = g.GoodsHave(SuKienThang.HOP, false); double[] per = { 300, 600, 900, 1200 };
            for (int i = 0; i < 4; i++)
            {
                // Kinh nghiệm tính theo cấp lúc nhận; nhân vật có thể lên cấp sau mỗi lần nhận
                double lvl = c.Lvl, want = per[i] * lvl, xp0 = c.Xp;
                Assert.AreEqual(want, g.OnlineXp(i)); Assert.IsTrue(want > 0);
                double rev = g.Rev;
                Assert.IsTrue(g.ClaimOnline(i), $"mốc {i} không nhận được");
                Assert.IsTrue(g.Rev > rev);
                lsK += Welfare.ONLINE[i].LsK; lsT += Welfare.ONLINE[i].LsT;
                Assert.AreEqual(lsK, c.LsK); Assert.AreEqual(lsT, c.LsT);
                // Tổng kinh nghiệm nhận được, kể cả phần đã tiêu vào các lần lên cấp
                double got = c.Xp - xp0; for (double l = lvl; l < c.Lvl; l++) got += World.XpNeed(l, c.Rebirth);
                Assert.AreEqual(want, got, 1e-6, $"kinh nghiệm mốc {i}");
                Assert.AreEqual(Welfare.CLAIMED, g.WelfareState(i));
                Assert.IsFalse(g.ClaimOnline(i), $"mốc {i} nhận được lần hai");
                Assert.AreEqual(lsK, c.LsK);
            }
            Assert.AreEqual(330, c.LsK); Assert.AreEqual(27, c.LsT); Assert.AreEqual(0, g.WelfareReady());
            Assert.AreEqual(box0 + 100, g.GoodsHave(SuKienThang.HOP, false), "hộp nguyên liệu sự kiện đúng 100, không nhân ba như hộp rơi");
            // Hạt giống vào hành trang bản khóa: 4 Bồ Đề Bình Dân, 4 Hồ Lô Hên Xui (mỗi mốc 2 hạt)
            Assert.AreEqual(4, g.GoodsHave("hat_bo_de_binh_dan", true)); Assert.AreEqual(4, g.GoodsHave("hat_ho_lo", true));
            Assert.IsFalse(g.ClaimOnline(-1) || g.ClaimOnline(4));
        }

        [Test]
        public void CapToiDaKhongCoKinhNghiem()
        {
            var g = NewGame(World.LEVEL_MAX); var c = g.C;
            g.AddOnline(3600);
            Assert.AreEqual(0, g.OnlineXp(3));
            Assert.IsTrue(g.ClaimOnline(3));
            Assert.IsTrue(c.Xp == 0 && c.Lvl == World.LEVEL_MAX && c.LsK == 150 && c.LsT == 12);
        }

        [Test]
        public void QuaNgay()
        {
            var g = NewGame(); var c = g.C;
            g.AddOnline(1800); Assert.IsTrue(g.ClaimOnline(0)); Assert.AreEqual(Welfare.READY, g.WelfareState(1));
            // Sang ngày hôm sau theo GMT+7: giờ online và các mốc đã nhận về 0, kể cả khi chưa cộng lần nào trong ngày mới
            c.Epoch += 86400e3;
            Assert.AreEqual(0, g.OnlineToday()); Assert.AreEqual(0, g.WelfareReady());
            Assert.AreEqual(Welfare.LOCKED, g.WelfareState(0)); Assert.IsFalse(g.ClaimOnline(1));
            g.AddOnline(600);
            Assert.AreEqual(600, g.OnlineToday()); Assert.AreEqual(Welfare.READY, g.WelfareState(0));
            Assert.IsTrue(g.ClaimOnline(0), "ngày mới không nhận lại được mốc đầu"); Assert.AreEqual(60, c.LsK);
            Assert.AreEqual(Economy.DayOf(c.Epoch), c.Mats[Welfare.K_DAY]);
        }

        [Test]
        public void GioNhanVaNhanHet()
        {
            // NOW là 22 giờ 46 phút theo GMT+7: phút thứ 1.366 trong ngày
            var g = NewGame(); var c = g.C;
            for (int i = -1; i <= 4; i++) Assert.AreEqual(-1, g.OnlineClaimedAt(i));
            Assert.AreEqual(0, g.ClaimOnlineAll(), "chưa đủ giờ mà Nhận hết nhận được");
            g.AddOnline(600); Assert.IsTrue(g.ClaimOnline(0));
            Assert.AreEqual(1366, g.OnlineClaimedAt(0)); Assert.AreEqual(-1, g.OnlineClaimedAt(1));
            // Mười phút sau đủ ba mốc: Nhận hết nhận hai mốc đang chờ, bỏ qua mốc đã nhận và mốc chưa tới, giờ của mốc đầu giữ nguyên
            c.Epoch += 10 * 60e3; g.AddOnline(45 * 60 - 600); Assert.AreEqual(2, g.WelfareReady());
            double rev = g.Rev;
            Assert.AreEqual(2, g.ClaimOnlineAll()); Assert.IsTrue(g.Rev > rev);
            Assert.AreEqual(180, c.LsK); Assert.AreEqual(15, c.LsT); Assert.AreEqual(0, g.WelfareReady());
            Assert.AreEqual(1366, g.OnlineClaimedAt(0)); Assert.AreEqual(1376, g.OnlineClaimedAt(1)); Assert.AreEqual(1376, g.OnlineClaimedAt(2));
            Assert.AreEqual(-1, g.OnlineClaimedAt(3)); Assert.AreEqual(Welfare.LOCKED, g.WelfareState(3));
            Assert.AreEqual(0, g.ClaimOnlineAll(), "Nhận hết lần hai vẫn nhận được");
            // Lưu rồi nạp lại vẫn còn giờ nhận; mốc cuối nhận lúc 0 giờ 0 phút của một ngày khác thì ghi phút 0, không lẫn với "chưa có"
            var r = SaveFile.Parse(SaveFile.Serialize(c), c.Epoch); r.Epoch = c.Epoch; var g2 = new Game(r, 1);
            Assert.AreEqual(1366, g2.OnlineClaimedAt(0)); Assert.AreEqual(1376, g2.OnlineClaimedAt(2));
            c.Epoch = (Economy.DayOf(c.Epoch) + 1) * 86400e3 - Economy.TZ_OFFSET_H * 3600e3;
            for (int i = 0; i < 4; i++) Assert.AreEqual(-1, g.OnlineClaimedAt(i), "qua ngày mà còn giờ nhận cũ");
            g.AddOnline(3600); Assert.AreEqual(0, c.Mats[Welfare.K_AT], "qua ngày không xóa giờ nhận");
            Assert.AreEqual(4, g.ClaimOnlineAll());
            for (int i = 0; i < 4; i++) Assert.AreEqual(0, g.OnlineClaimedAt(i));
            // Save cũ đã nhận mà chưa có khóa giờ: trả −1, bảng chỉ ghi "Đã nhận"
            c.Mats[Welfare.K_AT] = 0; Assert.AreEqual(Welfare.CLAIMED, g.WelfareState(0)); Assert.AreEqual(-1, g.OnlineClaimedAt(0));
        }

        [Test]
        public void LuuVaNapLai()
        {
            var g = NewGame(); var c = g.C;
            g.AddOnline(31 * 60); Assert.IsTrue(g.ClaimOnline(1));
            string raw = SaveFile.Serialize(c); var r = SaveFile.Parse(raw, c.Epoch);
            Assert.IsNotNull(r, "save có trạng thái Phúc Lợi không nạp lại được");
            Assert.IsTrue(r.Mats[Welfare.K_ONLINE] == 31 * 60 && r.Mats[Welfare.K_CLAIMED] == 2 && r.Mats[Welfare.K_DAY] == Economy.DayOf(c.Epoch));
            r.Epoch = c.Epoch; var g2 = new Game(r, 1);
            Assert.AreEqual(31 * 60, g2.OnlineToday()); Assert.AreEqual(Welfare.READY, g2.WelfareState(0));
            Assert.AreEqual(Welfare.CLAIMED, g2.WelfareState(1)); Assert.AreEqual(Welfare.LOCKED, g2.WelfareState(2));
            Assert.AreEqual(SaveFile.Serialize(r), SaveFile.Serialize(SaveFile.Parse(SaveFile.Serialize(r), c.Epoch)), "nạp lại làm đổi dữ liệu");
        }
    }
}
