// Phúc Lợi, mục Năng động (docs/thiet-ke/phuc-loi.md mục 4): bảng việc và mốc đúng số chủ dự án duyệt, đếm việc, điểm ngày và tuần,
// nhận một lần, qua ngày, qua thứ Hai, mở cấp 10, hai rương.
using System.Collections.Generic;
using System.Linq;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class NangDongTests
    {
        /// <summary>00:00 theo GMT+7 của một ngày (số ngày kể từ 1/1/1970 như Economy.DayOf); WED là một ngày thứ Tư</summary>
        static double DayStart(double day) => day * 86400e3 - Economy.TZ_OFFSET_H * 3600e3;
        const double WED = 20439;

        static Game NewGame(double lvl = 20, string sect = "vodang")
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); c.Lvl = lvl; c.Xp = 0; c.LsK = 0; c.LsT = 0; c.Epoch = DayStart(WED) + 3600e3;
            var g = new Game(c, 1); if (sect != null) Assert.IsTrue(g.TestBoost(sect)); c.Lvl = lvl; c.Epoch = DayStart(WED) + 3600e3; return g;
        }

        [Test]
        public void BangViecVaMoc()
        {
            Assert.AreEqual(2, (WED + 3) % 7, "ngày 20.439 là thứ Tư (thứ Hai là ngày có (ngày + 3) chia hết cho 7)");
            var ts = NangDong.TASKS;
            Assert.AreEqual(15, ts.Length); Assert.AreEqual(200, ts.Sum(t => t.Pts), "cả ngày 200 điểm");
            Assert.IsTrue(ts.All(t => t.Pts >= 10 && t.Pts <= 15), "mỗi việc 10 tới 15 điểm");
            Assert.AreEqual(ts.Length, ts.Select(t => t.Id).Distinct().Count());
            Assert.AreEqual(500, NangDong.Task(NangDong.KILL_ANY).Need, "diệt 500 quái cấp nào cũng được (thay việc trả giá đấu giá)");
            // 25/12/2026: thăm Tiểu Thế Giới thay hạ trùm, chat một lần thay xong bước nhiệm vụ, phân giải thay cường hóa
            Assert.IsTrue(NangDong.Task(NangDong.TTG).Need == 1 && NangDong.Task(NangDong.TTG).Pts == 15, "thăm Tiểu Thế Giới");
            Assert.IsTrue(NangDong.Task(NangDong.CHAT).Need == 1 && NangDong.Task(NangDong.CHAT).Pts == 15, "chat một lần");
            Assert.IsTrue(NangDong.Task(NangDong.PHAN_GIAI).Need == 3 && NangDong.Task(NangDong.PHAN_GIAI).Pts == 10, "phân giải trang bị");
            Assert.IsTrue(NangDong.OLD_TASKS.All(id => NangDong.Task(id) == null), "việc đã bỏ không còn trong bảng");
            // Chủ dự án chốt 01/01/2027: kinh nghiệm bốn mốc ngày đầu nhân 4, mốc ngày 200 thêm 10.000 × cấp, mốc tuần nhân 3 (mốc 1.400 nhân 5);
            // mức tối thiểu nhân cùng hệ số; mỗi mốc ngày thêm 2%, mỗi mốc tuần thêm 8% kinh nghiệm lên cấp
            CollectionAssert.AreEqual(new double[] { 1200, 2000, 3200, 4800, 10000 }, NangDong.DAY.Select(d => d.XpPerLvl).ToArray(), "kinh nghiệm × cấp mốc ngày");
            CollectionAssert.AreEqual(new double[] { 3000, 4500, 6000, 9000, 12000, 30000 }, NangDong.WEEK.Select(d => d.XpPerLvl).ToArray(), "kinh nghiệm × cấp mốc tuần");
            CollectionAssert.AreEqual(new double[] { 200000, 200000, 200000, 200000, 0 }, NangDong.DAY.Select(d => d.XpMin).ToArray(), "kinh nghiệm tối thiểu mốc ngày");
            CollectionAssert.AreEqual(new double[] { 225000, 225000, 225000, 225000, 225000, 375000 }, NangDong.WEEK.Select(d => d.XpMin).ToArray(), "kinh nghiệm tối thiểu mốc tuần");
            Assert.IsTrue(NangDong.DAY.All(d => d.XpPct == 2) && NangDong.WEEK.All(d => d.XpPct == 8), "phần trăm kinh nghiệm lên cấp mỗi mốc");
            CollectionAssert.AreEqual(new double[] { 20, 40, 70, 100, 200 }, NangDong.DAY.Select(d => d.At).ToArray());
            CollectionAssert.AreEqual(new double[] { 1, 2, 2, 3, 3 }, NangDong.DAY.Select(d => d.Fame).ToArray(), "danh vọng mốc ngày");
            CollectionAssert.AreEqual(new double[] { 1, 1, 1, 2, 3 }, NangDong.DAY.Select(d => d.Sumon).ToArray(), "sư môn mốc ngày");
            var d200 = NangDong.DAY[4];
            Assert.IsTrue(d200.XpPerLvl == 10000 && d200.LsK == 600 && d200.LsT == 36 && d200.Nk == 180 && d200.TuVi == 300, "mốc 200 điểm (linh thạch khóa và linh thạch nhân 3 ngày 29/12/2026, nhân 2 ngày 30/12/2026)");
            // Chủ dự án 27/12/2026: mỗi mốc thêm 1 linh thạch, hộp nguyên liệu sự kiện cả ngày 200, Điểm Tiếu Y cả ngày 30. Chủ dự án chốt
            // 29/12/2026: linh thạch khóa và linh thạch nhân 3 (trước là 10, 15, 20, 30, 100 và 1, 1, 2, 3, 6); chủ dự án chốt 30/12/2026 nhân 2 lần nữa
            CollectionAssert.AreEqual(new double[] { 60, 90, 120, 180, 600 }, NangDong.DAY.Select(d => d.LsK).ToArray(), "linh thạch khóa mốc ngày");
            CollectionAssert.AreEqual(new double[] { 6, 6, 12, 18, 36 }, NangDong.DAY.Select(d => d.LsT).ToArray(), "linh thạch mốc ngày");
            Assert.AreEqual(1050, NangDong.DAY.Sum(d => d.LsK), "cả ngày 1.050 linh thạch khóa"); Assert.AreEqual(78, NangDong.DAY.Sum(d => d.LsT), "cả ngày 78 linh thạch");
            // Chủ dự án chốt 01/01/2027: hộp mốc ngày nhân 2 (trước là 20, 30, 40, 50, 60), mốc tuần thêm 100 mỗi mốc, mốc 700 là 150, mốc 1.400 là 450
            CollectionAssert.AreEqual(new double[] { 40, 60, 80, 100, 120 }, NangDong.DAY.Select(d => d.Boxes).ToArray(), "hộp nguyên liệu mốc ngày");
            Assert.AreEqual(400, NangDong.DAY.Sum(d => d.Boxes)); Assert.AreEqual(30, NangDong.DAY.Sum(d => d.TieuY), "Điểm Tiếu Y cả ngày");
            CollectionAssert.AreEqual(new double[] { 100, 100, 100, 100, 150, 450 }, NangDong.WEEK.Select(d => d.Boxes).ToArray(), "hộp nguyên liệu mốc tuần");
            Assert.IsTrue(NangDong.WEEK.All(d => d.TieuY == 0), "mốc tuần không có Điểm Tiếu Y");
            // Chủ dự án chốt 30/12/2026: Túi Quà Võ Lâm 2, 2, 3, 3, 5 ở mốc ngày, mốc tuần không có
            CollectionAssert.AreEqual(new double[] { 2, 2, 3, 3, 5 }, NangDong.DAY.Select(d => d.Tq).ToArray(), "Túi Quà Võ Lâm mốc ngày");
            Assert.IsTrue(NangDong.WEEK.All(d => d.Tq == 0), "mốc tuần không có Túi Quà Võ Lâm");
            // Chủ dự án 26/12/2026: Cổ Linh Thạch (không khóa) và hạt giống bản khóa ở mốc ngày, Cổ Linh Thạch và Thiên Kiêu Lệnh bản khóa ở mốc tuần.
            // Chủ dự án chốt 29/12/2026: hạt giống mốc ngày nhân 2 (trước là 1 hạt mỗi mốc), Cổ Linh Thạch giữ nguyên
            double N(NdGift d, string id, bool lk) => d.Goods.Where(x => x.Id == id && x.Lock == lk).Sum(x => x.N);
            CollectionAssert.AreEqual(new double[] { 3, 3, 4, 5, 5 }, NangDong.DAY.Select(d => N(d, TrangBiBo.CO_LINH, false)).ToArray(), "Cổ Linh Thạch mốc ngày");
            CollectionAssert.AreEqual(new double[] { 2, 2, 0, 0, 0 }, NangDong.DAY.Select(d => N(d, Welfare.SEED_NHO, true)).ToArray(), "Bồ Đề Bình Dân khóa");
            CollectionAssert.AreEqual(new double[] { 0, 0, 2, 2, 0 }, NangDong.DAY.Select(d => N(d, Welfare.SEED_TRUNG, true)).ToArray(), "Hồ Lô Hên Xui khóa");
            CollectionAssert.AreEqual(new double[] { 0, 0, 0, 0, 2 }, NangDong.DAY.Select(d => N(d, NangDong.SEED_LON, true)).ToArray(), "Bồ Đề Rụng Vàng khóa");
            CollectionAssert.AreEqual(new double[] { 5, 5, 7, 8, 15, 30 }, NangDong.WEEK.Select(d => N(d, TrangBiBo.CO_LINH, false)).ToArray(), "Cổ Linh Thạch mốc tuần");
            CollectionAssert.AreEqual(new double[] { 1, 2, 3, 4, 4, 6 }, NangDong.WEEK.Select(d => N(d, ThuongHai.TKL, true)).ToArray(), "Thiên Kiêu Lệnh khóa mốc tuần");
            Assert.IsTrue(NangDong.DAY.Concat(NangDong.WEEK).All(d => d.Goods.All(x => ItemLooks.GOODS_LOOKS.Has(x.Id))), "món thưởng nào cũng có tên, tranh");
            CollectionAssert.AreEqual(new double[] { 100, 200, 300, 500, 700, 1400 }, NangDong.WEEK.Select(d => d.At).ToArray());
            // Chủ dự án chốt 29/12/2026: mốc tuần linh thạch khóa và linh thạch nhân 3 (trước là 30, 40, 50, 80, 100, 200 và 0, 0, 2, 3, 5, 10),
            // danh vọng và điểm sư môn nhân 2 (trước là 3, 3, 3, 4, 5, 6); chủ dự án chốt 30/12/2026 linh thạch khóa và linh thạch nhân 2 lần nữa
            CollectionAssert.AreEqual(new double[] { 180, 240, 300, 480, 600, 1200 }, NangDong.WEEK.Select(d => d.LsK).ToArray(), "linh thạch khóa mốc tuần");
            CollectionAssert.AreEqual(new double[] { 0, 0, 12, 18, 30, 60 }, NangDong.WEEK.Select(d => d.LsT).ToArray(), "linh thạch mốc tuần");
            CollectionAssert.AreEqual(new double[] { 6, 6, 6, 8, 10, 12 }, NangDong.WEEK.Select(d => d.Fame).ToArray(), "danh vọng mốc tuần");
            CollectionAssert.AreEqual(new double[] { 6, 6, 6, 8, 10, 12 }, NangDong.WEEK.Select(d => d.Sumon).ToArray(), "sư môn mốc tuần");
            CollectionAssert.AreEqual(new double[] { 0, 0, 1, 0, 1, 0 }, NangDong.WEEK.Select(d => d.RuongTg).ToArray(), "Rương Thế Giới ở mốc 300, 700");
            CollectionAssert.AreEqual(new double[] { 0, 0, 0, 1, 1, 3 }, NangDong.WEEK.Select(d => d.RuongNc).ToArray(), "Rương Ngự Các 1, 1, 3");
            Assert.AreEqual(100, NangDong.TG_Q.Sum()); Assert.AreEqual(100, NangDong.NC_LOOT.Sum(e => e.W));
        }

        [Test]
        public void DemViecNhanMocQuaNgayQuaTuan()
        {
            var g = NewGame(); var c = g.C;
            Assert.AreEqual(0, g.NdPoints()); Assert.AreEqual(NangDong.LOCKED, g.NdState(false, 0));
            // Online đủ 60 phút: việc online xong, 15 điểm
            g.AddOnline(3599); Assert.AreEqual(59, g.NdProgress(NangDong.ONLINE)); Assert.AreEqual(0, g.NdPoints());
            g.AddOnline(1); Assert.AreEqual(15, g.NdPoints()); Assert.AreEqual(15, g.NdWeekPoints());
            // Việc khác: chưa đủ mục tiêu thì chưa có điểm; đủ thì cộng một lần
            g.NdTestAdd(NangDong.SUMON, 4); Assert.AreEqual(15, g.NdPoints());
            g.NdTestAdd(NangDong.SUMON, 3); Assert.AreEqual(30, g.NdPoints()); Assert.AreEqual(5, g.NdProgress(NangDong.SUMON), "tiến độ kẹp ở mục tiêu");
            g.NdTestAdd(NangDong.SUMON); Assert.AreEqual(30, g.NdPoints(), "việc đã xong không cộng thêm");
            // Mốc 20 chờ nhận: nhận được một lần, đúng thưởng
            Assert.AreEqual(NangDong.READY, g.NdState(false, 0)); Assert.AreEqual(1, g.NdReady());
            Assert.AreEqual(200000 + Pct(g, 2), g.NdXp(NangDong.DAY[0]), "1.200 × cấp 20 dưới mức tối thiểu 200.000, cộng 2% kinh nghiệm lên cấp");
            double fame = c.Fame, box0 = g.GoodsHave(SuKienThang.HOP, false), seed0 = g.GoodsHave(Welfare.SEED_NHO, true), tq0 = g.TqHave(); Assert.IsTrue(g.NdClaim(false, 0));
            Assert.AreEqual(tq0 + 2, g.TqHave(), "mốc 20: 2 Túi Quà Võ Lâm (30/12/2026)");
            Assert.AreEqual(60, c.LsK, "mốc 20: 60 linh thạch khóa (30/12/2026)"); Assert.AreEqual(fame + 1, c.Fame);
            Assert.AreEqual(6, c.LsT, "mốc 20: 6 linh thạch (30/12/2026)"); Assert.AreEqual(3, c.Mats[ThoiTrang.K_PTS], "3 Điểm Tiếu Y");
            Assert.AreEqual(seed0 + 2, g.GoodsHave(Welfare.SEED_NHO, true), "mốc 20: 2 hạt Bồ Đề Bình Dân khóa (29/12/2026)");
            Assert.AreEqual(box0 + 40, g.GoodsHave(SuKienThang.HOP, false), "40 hộp nguyên liệu sự kiện, không nhân ba");
            Assert.AreEqual(NangDong.CLAIMED, g.NdState(false, 0)); Assert.IsFalse(g.NdClaim(false, 0), "nhận lần hai");
            Assert.IsFalse(g.NdClaim(false, 1), "chưa đủ 40 điểm");
            // Qua ngày: tiến độ, điểm ngày, mốc ngày về 0; điểm tuần giữ
            c.Epoch = DayStart(WED + 1) + 60e3; g.NdTestAdd(NangDong.TRUY_NA);
            Assert.AreEqual(0, g.NdProgress(NangDong.SUMON)); Assert.AreEqual(15, g.NdPoints()); Assert.AreEqual(45, g.NdWeekPoints());
            Assert.AreEqual(NangDong.LOCKED, g.NdState(false, 0), "mốc ngày làm mới");
            // Qua 00:00 thứ Hai: điểm tuần về 0
            double mon = WED + 5; Assert.AreEqual(0, (mon + 3) % 7, "WED + 5 là thứ Hai");
            c.Epoch = DayStart(mon) - 60e3; Assert.AreEqual(45, g.NdWeekPoints(), "Chủ nhật vẫn là tuần cũ");
            c.Epoch = DayStart(mon) + 60e3; g.NdTestAdd(NangDong.TRUY_NA); Assert.AreEqual(15, g.NdWeekPoints(), "thứ Hai tuần mới");
        }

        [Test]
        public void MocTuanCoRuongVaMoRuong()
        {
            var g = NewGame(); var c = g.C; c.Mats[NangDong.K_WEEK] = NangDong.WeekOf(Economy.DayOf(c.Epoch)); c.Mats[NangDong.K_WPTS] = 1400;
            double fame0 = c.Fame, sumon0 = g.Sumon.Pts, box0 = g.GoodsHave(SuKienThang.HOP, false);
            for (int i = 0; i < NangDong.WEEK.Length; i++) Assert.IsTrue(g.NdClaim(true, i), "mốc tuần " + i);
            Assert.AreEqual(box0 + 1000, g.GoodsHave(SuKienThang.HOP, false), "hộp nguyên liệu sáu mốc tuần (01/01/2027)");
            // Sáu mốc tuần (chủ dự án chốt 29/12/2026, linh thạch nhân 2 ngày 30/12/2026): 3.000 linh thạch khóa, 120 linh thạch, 48 danh vọng, 48 điểm sư môn
            Assert.AreEqual(3000, c.LsK, "linh thạch khóa sáu mốc tuần"); Assert.AreEqual(120, c.LsT, "linh thạch sáu mốc tuần");
            Assert.AreEqual(fame0 + 48, c.Fame, "danh vọng sáu mốc tuần"); Assert.AreEqual(sumon0 + 48, g.Sumon.Pts, "điểm sư môn sáu mốc tuần");
            Assert.AreEqual(2, g.GoodsHave(NangDong.RUONG_TG, true)); Assert.AreEqual(5, g.GoodsHave(NangDong.RUONG_NC, true));
            Assert.AreEqual(70, g.GoodsHave(TrangBiBo.CO_LINH, false), "Cổ Linh Thạch sáu mốc tuần"); Assert.AreEqual(20, g.GoodsHave(ThuongHai.TKL, true), "Thiên Kiêu Lệnh khóa sáu mốc tuần");
            // Rương Ngự Các: một trong bốn phần
            double[] before = NangDong.NC_LOOT.Select(e => g.GoodsHave(e.Id, true)).ToArray();
            Assert.IsNull(g.UseGoodsWhy(NangDong.RUONG_NC)); Assert.IsTrue(g.UseGoods(NangDong.RUONG_NC));
            double[] after = NangDong.NC_LOOT.Select(e => g.GoodsHave(e.Id, true)).ToArray();
            int changed = 0; for (int i = 0; i < before.Length; i++) if (after[i] != before[i]) { changed++; Assert.AreEqual(NangDong.NC_LOOT[i].N, after[i] - before[i]); }
            Assert.AreEqual(1, changed, "mở ra đúng một phần"); Assert.AreEqual(4, g.GoodsHave(NangDong.RUONG_NC, true));
            // Rương Thế Giới: một túi khóa nhánh (nhánh ngẫu nhiên), phẩm chất tới Cực phẩm. Túi bậc Thường bán ở Ngự Các (Shops.NGU_CAC_YQ)
            // nằm trong Shops.HELD, nên đếm theo hành trang (Chars.BagGoods) chứ không theo Pouches.Owned
            var owned0 = Chars.BagGoods(c).Count(Pouches.IsPouch);
            Assert.IsTrue(g.UseGoods(NangDong.RUONG_TG));
            var got = Chars.BagGoods(c).Where(id => Pouches.IsPouch(id) && Pouches.POUCH[id].Locked).ToList();
            Assert.AreEqual(1, got.Count); Assert.LessOrEqual(Pouches.POUCH[got[0]].Quality, 3); Assert.AreEqual(owned0 + 1, Chars.BagGoods(c).Count(Pouches.IsPouch));
        }

        [Test]
        public void KinhNghiemToiThieuCuaMoc()
        {
            var g = NewGame();
            Assert.AreEqual(200000 + Pct(g, 2), g.NdXp(NangDong.DAY[3]), "4.800 × cấp 20 = 96.000, lấy mức tối thiểu ngày, cộng 2% kinh nghiệm lên cấp");
            Assert.AreEqual(200000 + Pct(g, 2), g.NdXp(NangDong.DAY[4]), "mốc 200 điểm: 10.000 × cấp, không có mức tối thiểu");
            Assert.AreEqual(225000 + Pct(g, 8), g.NdXp(NangDong.WEEK[0]), "3.000 × cấp 20 = 60.000, lấy mức tối thiểu tuần, cộng 8%");
            Assert.AreEqual(600000 + Pct(g, 8), g.NdXp(NangDong.WEEK[5]), "30.000 × cấp 20 trên mức tối thiểu 375.000 thì giữ cách tính");
            Assert.Greater(Pct(g, 8), 0);
            g.C.Lvl = 59;
            Assert.AreEqual(283200 + Pct(g, 2), g.NdXp(NangDong.DAY[3]), "4.800 × cấp 59, chưa nhân hệ số theo cấp");
            // Hệ số theo cấp (chủ dự án 28/12/2026): 60–79 nhân 3, 80–99 nhân 5, 100–125 nhân 7, nhân sau khi lấy mức tối thiểu; phần trăm kinh
            // nghiệm lên cấp không nhân hệ số này
            g.C.Lvl = 60;
            Assert.AreEqual(288000 * 3 + Pct(g, 2), g.NdXp(NangDong.DAY[3]), "4.800 × cấp 60, nhân 3");
            Assert.AreEqual(225000 * 3 + Pct(g, 8), g.NdXp(NangDong.WEEK[0]), "3.000 × cấp 60 = 180.000 dưới mức tối thiểu tuần, mức tối thiểu nhân 3");
            g.C.Lvl = 80;
            Assert.AreEqual(384000 * 5 + Pct(g, 2), g.NdXp(NangDong.DAY[3]), "4.800 × cấp 80, nhân 5");
            g.C.Lvl = 100;
            Assert.AreEqual(3000000 * 7 + Pct(g, 8), g.NdXp(NangDong.WEEK[5]), "30.000 × cấp 100, nhân 7");
            g.C.Lvl = 125; Assert.AreEqual(0, g.NdXp(NangDong.WEEK[5]), "cấp tối đa không có kinh nghiệm");
        }

        /// <summary>pct% kinh nghiệm lên cấp của cấp đang đứng, làm tròn như Game.NdXp</summary>
        static double Pct(Game g, double pct) => Js.Round(World.XpNeed(g.C.Lvl, g.C.Rebirth) * pct / 100);

        [Test]
        public void ChatPhanGiaiThamTieuTheGioi()
        {
            var g = NewGame(); var c = g.C;
            g.Chat("  "); Assert.AreEqual(0, g.NdProgress(NangDong.CHAT), "câu rỗng không tính");
            g.Chat("chào giang hồ"); Assert.AreEqual(1, g.NdProgress(NangDong.CHAT)); Assert.AreEqual(15, g.NdPoints());
            c.Bag.Clear();
            for (int i = 0; i < 3; i++) c.Bag.Add(new Item { Id = 900 + i, Slot = "ring", Lvl = 20, Q = 0, Name = "Thử", Affix = new List<Affix>(), Dur = 100, DurMax = 100 });
            Assert.IsTrue(g.Dismantle(c.Bag[0])); Assert.AreEqual(1, g.NdProgress(NangDong.PHAN_GIAI)); Assert.AreEqual(15, g.NdPoints());
            Assert.IsTrue(g.Dismantle(c.Bag[0])); Assert.IsTrue(g.Dismantle(c.Bag[0])); Assert.AreEqual(25, g.NdPoints(), "phân giải đủ 3 món");
            g.Tick(0.05); Assert.IsNotNull(g.TL, "Tiểu Thế Giới mở từ cấp 10 ở nhịp kế tiếp");
            g.TlVisit(); Assert.AreEqual(40, g.NdPoints(), "thăm Tiểu Thế Giới");
            // Bộ đếm của việc đã bỏ trong save cũ bị xóa khi qua ngày
            c.Mats[NangDong.K_TASK + "trum"] = 1;
            c.Epoch = DayStart(WED + 1) + 60e3; g.Chat("hôm sau");
            Assert.AreEqual(0, c.Mats[NangDong.K_TASK + "trum"]); Assert.IsFalse(c.Mats.Has(NangDong.K_TASK + "trum"));
        }

        [Test]
        public void DuoiCap10KhongTinh()
        {
            var g = NewGame(8, null);
            Assert.IsFalse(g.NdOpen); g.AddOnline(3600); g.NdTestAdd(NangDong.TRUY_NA);
            Assert.AreEqual(0, g.NdPoints()); Assert.AreEqual(0, g.NdReady());
        }
    }
}
