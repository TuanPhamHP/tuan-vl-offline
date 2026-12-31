// Đan ủy thác (Bạch Câu Hoàn, Đại Bạch Câu Hoàn; chủ dự án 19/12/2026): viên đan nằm trong hành trang, bấm "Dùng" (Game.UseGoods) thì
// cộng 8 giờ vào quỹ thời gian ủy thác trong c.Mats; Game.SpendOffline trừ quỹ khi chạy bù và không tự mở viên; kinh nghiệm trong thời
// gian của quỹ Đại Bạch Câu Hoàn nhân Economy.OFFLINE_DAI_XP qua Game.XpMul.
using System;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Save;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class OfflineTests
    {
        const double NOW = 1765900000000, H = 3600, PILL = 8 * H;

        static Game NewGame() => new Game(Chars.SimChar("Thử", BotConfig.DefaultBot()), 1);

        /// <summary>Tiêu `sec` giây theo từng bước `dt`; trả hệ số của bước cuối</summary>
        static double Spend(Game g, double sec, double dt = 60)
        {
            double k = 0; for (double t = 0; t < sec; t += dt) k = g.SpendOffline(dt); return k;
        }

        [Test]
        public void HangSo()
        {
            Assert.AreEqual(PILL, Economy.OFFLINE_PILL_SECONDS, "mỗi viên cho 8 giờ");
            Assert.AreEqual(1.5, Economy.OFFLINE_DAI_XP, "Đại Bạch Câu Hoàn nhân 1,5 kinh nghiệm");
            Assert.AreEqual(24 * H, Economy.OFFLINE_MAX, "trần mỗi lần chạy bù là 24 giờ");
            Assert.IsTrue(Economy.PILL == "bach_cau_hoan" && Economy.PILL_DAI == "dai_bach_cau_hoan");
            Assert.IsTrue(Economy.OFFLINE_S == "uy_thac_s" && Economy.OFFLINE_DAI_S == "uy_thac_dai_s");
        }

        [Test]
        public void ChuaDungThiQuyBangKhong()
        {
            // Mua xong viên đan chỉ nằm trong hành trang: quỹ vẫn bằng 0, chạy bù không tự mở viên
            var g = NewGame(); var c = g.C;
            Assert.AreEqual(0, g.OfflineLeft()); Assert.AreEqual(0, g.SpendOffline(0.05), "không có gì mà vẫn treo máy được");
            c.Mats["bach_cau_hoan"] = 2; c.Mats["k_dai_bach_cau_hoan"] = 1;
            Assert.AreEqual(0, g.OfflineLeft(), "viên chưa dùng không tính vào quỹ");
            Assert.AreEqual(0, g.SpendOffline(60), "hết quỹ phải trả 0 dù còn viên chưa dùng");
            Assert.IsTrue(c.Mats["bach_cau_hoan"] == 2 && c.Mats["k_dai_bach_cau_hoan"] == 1, "SpendOffline không được tự mở viên");
            Assert.IsFalse(c.Mats.Has(Economy.OFFLINE_S) || c.Mats.Has(Economy.OFFLINE_DAI_S), "hết quỹ thì không được ghi gì vào mats");
        }

        [Test]
        public void DungVienCongQuy()
        {
            var g = NewGame(); var c = g.C; double rev = g.Rev;
            c.Mats["k_bach_cau_hoan"] = 1; c.Mats["bach_cau_hoan"] = 2; c.Mats["k_dai_bach_cau_hoan"] = 1; c.Mats["dai_bach_cau_hoan"] = 1;
            Assert.IsNull(g.UseGoodsWhy(Economy.PILL));

            // Viên khóa dùng trước viên thường; mỗi viên cộng 8 giờ vào quỹ thường
            Assert.IsTrue(g.UseGoods(Economy.PILL));
            Assert.IsTrue(c.Mats["k_bach_cau_hoan"] == 0 && c.Mats["bach_cau_hoan"] == 2, "viên Bạch Câu khóa phải dùng trước");
            Assert.AreEqual(PILL, c.Mats[Economy.OFFLINE_S]); Assert.AreEqual(0, c.Mats[Economy.OFFLINE_DAI_S]);
            Assert.IsTrue(g.Rev > rev, "dùng xong phải tăng Rev");
            Assert.IsTrue(g.Events.Exists(e => e is LogEvent l && l.Text.Contains("Bạch Câu Hoàn")), "thiếu dòng nhật ký");
            // Dùng thêm thì cộng dồn
            Assert.IsTrue(g.UseGoods(Economy.PILL) && g.UseGoods(Economy.PILL));
            Assert.IsTrue(c.Mats["bach_cau_hoan"] == 0 && c.Mats[Economy.OFFLINE_S] == 3 * PILL, "ba viên phải cộng dồn 24 giờ");
            Assert.IsFalse(g.UseGoods(Economy.PILL), "hết viên mà vẫn dùng được");
            StringAssert.Contains("Không có Bạch Câu Hoàn", g.UseGoodsWhy(Economy.PILL));
            Assert.AreEqual(3 * PILL, c.Mats[Economy.OFFLINE_S], "dùng hụt không được cộng quỹ");

            // Đại Bạch Câu Hoàn cộng vào quỹ riêng, khóa trước
            Assert.IsTrue(g.UseGoods(Economy.PILL_DAI));
            Assert.IsTrue(c.Mats["k_dai_bach_cau_hoan"] == 0 && c.Mats["dai_bach_cau_hoan"] == 1 && c.Mats[Economy.OFFLINE_DAI_S] == PILL);
            Assert.IsTrue(g.UseGoods(Economy.PILL_DAI) && c.Mats[Economy.OFFLINE_DAI_S] == 2 * PILL && c.Mats["dai_bach_cau_hoan"] == 0);
            Assert.AreEqual(5 * PILL, g.OfflineLeft(out double dai)); Assert.AreEqual(2 * PILL, dai);
        }

        [Test]
        public void MonChuaCoCongDungKhongDungDuoc()
        {
            var g = NewGame(); var c = g.C; c.Mats["manh_mat_tich"] = 3; c.Mats["loiLuanHoi"] = 1; double rev = g.Rev;
            Assert.IsFalse(g.UseGoods("manh_mat_tich")); StringAssert.Contains("chưa có công dụng", g.UseGoodsWhy("manh_mat_tich"));
            Assert.IsFalse(g.UseGoods("loi_luan_hoi")); StringAssert.Contains("trùng sinh", g.UseGoodsWhy("loi_luan_hoi"));
            Assert.IsFalse(g.UseGoods("khong_co")); Assert.IsFalse(g.UseGoods(null)); Assert.IsFalse(g.UseGoods("mat_tich_0"));
            Assert.IsNotNull(g.UseGoodsWhy(null));
            Assert.IsTrue(c.Mats["manh_mat_tich"] == 3 && c.Mats["loiLuanHoi"] == 1 && g.Rev == rev && g.OfflineLeft() == 0, "dùng hụt không được đổi state");
        }

        [Test]
        public void ThuTuTruQuy()
        {
            // Quỹ của Đại 16 giờ, quỹ thường 24 giờ: trừ quỹ của Đại trước với hệ số 1,5, hết mới tới quỹ thường với hệ số 1
            var g = NewGame(); var c = g.C; c.Mats[Economy.OFFLINE_DAI_S] = 2 * PILL; c.Mats[Economy.OFFLINE_S] = 3 * PILL;
            Assert.AreEqual(1.5, g.SpendOffline(60));
            Assert.IsTrue(c.Mats[Economy.OFFLINE_DAI_S] == 2 * PILL - 60 && c.Mats[Economy.OFFLINE_S] == 3 * PILL, "chưa hết quỹ của Đại thì chưa đụng quỹ thường");
            Assert.AreEqual(1.5, Spend(g, 2 * PILL - 60));
            Assert.AreEqual(3 * PILL, g.OfflineLeft(out double dai)); Assert.AreEqual(0, dai, "đã hết quỹ của Đại");
            Assert.AreEqual(1, g.SpendOffline(60), "sang quỹ thường thì hệ số 1");
            Assert.AreEqual(1, Spend(g, 3 * PILL - 60));
            Assert.AreEqual(0, g.OfflineLeft());
            Assert.AreEqual(0, g.SpendOffline(60), "hết quỹ thì trả 0"); Assert.AreEqual(0, g.SpendOffline(60));
            // dt sai không tiêu gì
            c.Mats[Economy.OFFLINE_S] = 100; Assert.AreEqual(0, g.SpendOffline(0)); Assert.AreEqual(0, g.SpendOffline(double.NaN)); Assert.AreEqual(100, c.Mats[Economy.OFFLINE_S]);
        }

        [Test]
        public void NhipNhoGanDuTamGio()
        {
            // Gọi mỗi nhịp 0,05 giây như lúc chạy bù: một viên cho 576.000 nhịp (sai số cộng dồn của số thực không quá vài nhịp)
            var g = NewGame(); g.C.Mats[Economy.PILL] = 1; Assert.IsTrue(g.UseGoods(Economy.PILL)); int n = 0;
            while (g.SpendOffline(0.05) == 1 && n < 600000) n++;
            Assert.IsTrue(Math.Abs(n - 576000) <= 2, $"một viên cho {n} nhịp, cần khoảng 576.000");
            Assert.AreEqual(0, g.OfflineLeft());
        }

        [Test]
        public void QuyGiuQuaLuuVaNap()
        {
            var g = NewGame(); var c = g.C; c.Mats["dai_bach_cau_hoan"] = 2; c.Mats["k_bach_cau_hoan"] = 1;
            Assert.IsTrue(g.UseGoods(Economy.PILL_DAI));
            Spend(g, 3 * H);
            Assert.AreEqual(5 * H, c.Mats[Economy.OFFLINE_DAI_S]);
            var r = SaveFile.Parse(SaveFile.Serialize(c), NOW); Assert.IsNotNull(r);
            Assert.IsTrue(r.Mats[Economy.OFFLINE_DAI_S] == 5 * H && r.Mats["dai_bach_cau_hoan"] == 1 && r.Mats["k_bach_cau_hoan"] == 1, "quỹ và số viên phải còn nguyên sau khi nạp lại");
            var g2 = new Game(r, 1);
            Assert.AreEqual(5 * H, g2.OfflineLeft(out double dai)); Assert.AreEqual(5 * H, dai);
            Assert.AreEqual(1.5, g2.SpendOffline(60), "nạp lại phải dùng tiếp quỹ của Đại");
            Assert.AreEqual(1, r.Mats["dai_bach_cau_hoan"], "chạy bù không tự mở viên chưa dùng");
            Assert.AreEqual(1, g2.XpMul, "hệ số kinh nghiệm không nằm trong save");
        }

        [Test]
        public void MuaDanOCuaHang()
        {
            // Mua ở Ngự Các khóa thì viên bị khóa (k_), ở Ngự Các thì không; mua xong chưa cộng quỹ, bấm Dùng mới cộng
            var g = NewGame(); var c = g.C; c.LsK = 252; c.LsT = 42;
            Assert.IsTrue(g.BuyGoods(Shops.NGU_CAC_KHOA, Economy.PILL, 1) && g.BuyGoods(Shops.NGU_CAC_KHOA, Economy.PILL_DAI, 1));
            Assert.IsTrue(g.BuyGoods(Shops.NGU_CAC, Economy.PILL, 1) && g.BuyGoods(Shops.NGU_CAC, Economy.PILL_DAI, 1));
            Assert.IsTrue(c.LsK == 0 && c.LsT == 0, "giá: 10 và 32 linh thạch (Đại Bạch Câu hoàn 16 xu ở Ngự Các JX2), linh thạch khóa gấp 6 là 60 và 192 (chủ dự án chốt 31/12/2026)");
            Assert.IsTrue(c.Mats["k_bach_cau_hoan"] == 1 && c.Mats["bach_cau_hoan"] == 1 && c.Mats["k_dai_bach_cau_hoan"] == 1 && c.Mats["dai_bach_cau_hoan"] == 1);
            Assert.AreEqual(0, g.OfflineLeft(), "mua xong chưa bấm Dùng thì quỹ vẫn bằng 0");
            Assert.IsTrue(g.UseGoods(Economy.PILL) && g.UseGoods(Economy.PILL) && g.UseGoods(Economy.PILL_DAI) && g.UseGoods(Economy.PILL_DAI));
            Assert.AreEqual(4 * PILL, g.OfflineLeft(out double dai)); Assert.AreEqual(2 * PILL, dai);
        }

        /* ---------------- Hệ số kinh nghiệm ---------------- */

        static double TotalXp(LacKiem.Sim.Char c)
        {
            double t = c.Xp; for (double l = 1; l < c.Lvl; l++) t += World.XpNeed(l, c.Rebirth); return t;
        }

        /// <summary>Cho auto chạy tới khi hạ con quái đầu tiên; trả kinh nghiệm gốc của con đó (KillEvent.Xp) và kinh nghiệm thật nhận được</summary>
        static (double baseXp, double got) FirstKill(double mul)
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 7); var b = new LacKiem.Bot.Bot(g); b.Start();
            g.SetXpMul(mul);
            for (int i = 0; i < 20 * 60 * 20; i++)
            {
                double before = TotalXp(c);
                g.Tick(0.05); b.Tick(0.05);
                KillEvent kill = null; int kills = 0, quests = 0;
                foreach (var e in g.Events) { b.OnEvent(e); if (e is KillEvent k) { kill = k; kills++; } else if (e is QuestEvent) quests++; }
                g.Events.Clear();
                // Nhịp chỉ có đúng một con bị hạ và không có thưởng nhiệm vụ thì chênh lệch là kinh nghiệm của con đó
                if (kills == 1 && quests == 0) return (kill.Xp, TotalXp(c) - before);
            }
            Assert.Fail("auto không hạ được con quái nào trong 20 phút"); return (0, 0);
        }

        [Test]
        public void XpMulNhanVaoKinhNghiem()
        {
            var g = NewGame(); var c = g.C;
            Assert.AreEqual(1, g.XpMul, "mặc định 1");
            g.GainXp(10); Assert.AreEqual(10, c.Xp);
            g.SetXpMul(1.5); g.GainXp(10); Assert.AreEqual(25, c.Xp, "kinh nghiệm phải nhân 1,5");
            g.GainXp(5); Assert.AreEqual(33, c.Xp, "7,5 làm tròn nửa lên thành 8");
            g.SetXpMul(1); g.GainXp(10); Assert.AreEqual(43, c.Xp, "đặt về 1 thì hết nhân");
            foreach (var bad in new[] { 0, -2, double.NaN, double.PositiveInfinity }) { g.SetXpMul(bad); Assert.AreEqual(1, g.XpMul, $"hệ số {bad} phải về 1"); }

            // Kinh nghiệm hạ quái: cùng hạt giống, cùng con quái đầu tiên; hệ số 1,5 thì nhận Round(gốc × 1,5)
            var a = FirstKill(1); var d = FirstKill(1.5);
            Assert.Greater(a.baseXp, 0); Assert.AreEqual(a.baseXp, d.baseXp, "hai lần chạy phải hạ cùng một con");
            Assert.AreEqual(a.baseXp, a.got, "hệ số 1 thì nhận đúng kinh nghiệm gốc");
            Assert.AreEqual(Js.Round(d.baseXp * 1.5), d.got, "hệ số 1,5 phải nhân vào kinh nghiệm hạ quái");
            Assert.Greater(d.got, a.got);
        }
    }
}
