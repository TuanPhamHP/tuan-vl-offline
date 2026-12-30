// Túi Quà Võ Lâm (Data/TuiQua.cs, Sim/Game.TuiQua.cs; docs/thiet-ke/thoi-trang.md mục 15.6): trọng số điểm Phong Hoa đúng server, món chỉ lấy
// từ món game đã có (phần món giữ 21,222%), trần ngày và cuối tuần gấp đôi, thu hồi khi sang tháng, kinh nghiệm thay thế, nguồn online 60 phút.
using System.Collections.Generic;
using System.Linq;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class TuiQuaTests
    {
        /// <summary>Thứ Ba 16/12/2025, thứ Bảy 20/12, Chủ nhật 21/12 lúc 12 giờ; 31/12 lúc 23 giờ và 1/1/2026 lúc 1 giờ (GMT+7)</summary>
        const double TUE = 1765861200000, SAT = 1766206800000, SUN = 1766293200000, END_MONTH = 1767196800000, NEW_MONTH = 1767204000000;
        const double DAY = 86400e3;

        static Game NewGame(double epoch = TUE, double lvl = 20)
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); c.Lvl = lvl; c.Xp = 0; c.Epoch = epoch;
            return new Game(c, 1);
        }

        static List<string> Logs(Game g) => g.Events.OfType<LogEvent>().Select(e => e.Text).ToList();
        /// <summary>Tổng kinh nghiệm đã có (cộng phần của các cấp đã qua), để đo kinh nghiệm cộng thêm cả khi lên cấp</summary>
        static double TotXp(LacKiem.Sim.Char c) { double s = c.Xp; for (int l = 1; l < c.Lvl; l++) s += World.XpNeed(l, c.Rebirth); return s; }

        [Test]
        public void TrongSoPhongHoa()
        {
            // Sáu dòng đầu bảng item_tuiqua_volam.lua: 1, 2, 3, 4, 5, 10 điểm với nRate 30, 15, 8, 4, 2, 1 trên 100
            CollectionAssert.AreEqual(new double[] { 1, 2, 3, 4, 5, 10 }, TuiQua.PH_N);
            CollectionAssert.AreEqual(new double[] { 30, 15, 8, 4, 2, 1 }, TuiQua.PH_W);
            Assert.AreEqual(1.2, TuiQua.PH_N.Zip(TuiQua.PH_W, (n, w) => n * w).Sum() / TuiQua.TOTAL, 1e-12, "trung bình 1,2 điểm mỗi túi");
            // Ranh giới rút: [0, 30) một điểm, [30, 45) hai điểm… [59, 60) mười điểm, từ 60 là phần món
            double[] at = { 0, 29.999, 30.001, 44.999, 45.001, 53.001, 57.001, 59.001, 59.999 }; double[] want = { 1, 1, 2, 2, 3, 4, 5, 10, 10 };
            for (int i = 0; i < at.Length; i++) Assert.AreEqual(want[i], TuiQua.Roll(at[i] / 100, true).Ph, "r = " + at[i]);
            var (ph, item) = TuiQua.Roll(0.60001, true); Assert.AreEqual(0, ph); Assert.IsNotNull(item, "từ 60% là món");
            // Bỏ món game chưa có không đổi xác suất điểm Phong Hoa: đếm trên lưới đều
            var cnt = new Dictionary<double, int>(); int n = 100000, none = 0, items = 0;
            for (int i = 0; i < n; i++)
            {
                var (p, e) = TuiQua.Roll((i + 0.5) / n, true);
                if (p > 0) cnt[p] = (cnt.TryGetValue(p, out var k) ? k : 0) + 1; else if (e != null) items++; else none++;
            }
            for (int i = 0; i < 6; i++) Assert.AreEqual(TuiQua.PH_W[i] / 100, cnt[TuiQua.PH_N[i]] / (double)n, 1e-4, "điểm " + TuiQua.PH_N[i]);
            Assert.AreEqual(TuiQua.ITEM_TOTAL / 100, items / (double)n, 1e-4, "phần món giữ 21,222% như server");
            Assert.AreEqual((100 - 60 - TuiQua.ITEM_TOTAL) / 100, none / (double)n, 1e-4, "phần không có gì như server");
        }

        [Test]
        public void MonChiLayTuMonGameCo()
        {
            // Món giữ lại đều có thẻ (ItemLooks.Goods), không trùng; món bị bỏ không có tên nào trùng món của game
            var names = new HashSet<string>();
            foreach (var kv in ItemLooks.GOODS_LOOKS) names.Add(kv.Value.Name);
            foreach (var kv in WorldBoss.GOODS) names.Add(kv.Value.Name);
            var ids = new HashSet<string>();
            foreach (var e in TuiQua.ITEMS)
            {
                if (e.Book) { Assert.IsNull(e.Id); continue; }
                Assert.IsNotNull(ItemLooks.Goods(e.Id), e.Id + ": game chưa có món này");
                Assert.IsTrue(ids.Add(e.Id), e.Id + ": trùng dòng");
                Assert.IsTrue(e.W > 0 && e.N >= 1, e.Id);
            }
            foreach (var (name, w) in TuiQua.DROPPED) { Assert.IsFalse(names.Contains(name), name + ": game đã có, không được bỏ"); Assert.Greater(w, 0); }
            // Món giữ lại cộng món bị bỏ ra đúng tổng nRate món của server (47 dòng, gồm 6 dòng VIP)
            Assert.AreEqual(TuiQua.ITEM_TOTAL, TuiQua.KeptW(true) + TuiQua.DROPPED.Sum(d => d.W), 1e-9);
            Assert.AreEqual(47, TuiQua.ITEMS.Length + TuiQua.DROPPED.Length - 4, "Mảnh Kim Xà cấp 6, 7 là hai dòng random ba ô của server");
            // Chia lại trọng số: tổng xác suất món vẫn là 21,222%, có hay không bảng Mật Tịch
            foreach (bool books in new[] { true, false })
            {
                Assert.AreEqual(TuiQua.ITEM_TOTAL, TuiQua.ITEMS.Sum(e => TuiQua.Pct(e, books)), 1e-9, "books = " + books);
                for (int i = 0; i < 20000; i++)
                {
                    var (_, e) = TuiQua.Roll(0.6 + 0.2123 * i / 20000, books);
                    if (e == null) continue;
                    Assert.IsTrue(System.Array.IndexOf(TuiQua.ITEMS, e) >= 0);
                    if (!books) Assert.IsFalse(e.Book, "chưa nạp bảng Mật Tịch thì không ra mật tịch");
                }
            }
            // Tỉ lệ giữa các món giữ như server: Thiết Tinh cấp 1 (nRate 2) gấp 200 lần Thiên Cang Lệnh (0,01)
            var tt1 = TuiQua.ITEMS.First(e => e.Id == VanKiemTrungCards.TT1); var cang = TuiQua.ITEMS.First(e => e.Id == TrangBiBo.CANG);
            Assert.AreEqual(200, TuiQua.Pct(tt1, true) / TuiQua.Pct(cang, true), 1e-9);
            // Thẻ túi: tên, lời dẫn của other.txt, ô atlas 150
            var look = ItemLooks.Goods(TuiQua.ID);
            Assert.IsTrue(look.Name == "Túi Quà Võ Lâm" && look.Art == "jx2goods:150" && Shops.Usable(TuiQua.ID));
            Assert.Contains(TuiQua.ID, Shops.HELD);
        }

        [Test]
        public void TranNgay()
        {
            // Chủ dự án chốt 30/12/2026: trần 125 một ngày (server 100)
            var g = NewGame(TUE); Assert.AreEqual(125, g.TqLimit());
            Assert.AreEqual(50, g.TqTestGive(50)); Assert.AreEqual(50, g.TqTestGive(50)); Assert.AreEqual(25, g.TqTestGive(25));
            Assert.AreEqual(125, g.TqToday()); Assert.AreEqual(125, g.TqHave());
            // Như server: xét số đã nhận trước khi cộng (nCurDayCount > nLimit), nên đúng bằng trần vẫn nhận nốt lần này
            Assert.AreEqual(5, g.TqTestGive(5)); Assert.AreEqual(130, g.TqToday());
            Assert.AreEqual(0, g.TqTestGive(5), "đã vượt trần"); Assert.AreEqual(130, g.TqHave());
            Assert.AreEqual(0, g.TqTestGive(0)); Assert.AreEqual(0, g.TqTestGive(-3));
            Assert.IsTrue(Logs(g).Any(t => t.Contains("Hôm nay còn có thể nhận 75/125 Túi Quà Võ Lâm")), "lời báo của server");
            // Qua ngày: bộ đếm về 0, túi giữ nguyên
            g.C.Epoch += DAY; Assert.AreEqual(0, g.TqToday()); Assert.AreEqual(130, g.TqHave());
            Assert.AreEqual(10, g.TqTestGive(10)); Assert.AreEqual(10, g.TqToday());
            // Thử võ công không nhận túi
            g.StartTest("vodang"); Assert.AreEqual(0, g.TqTestGive(5)); g.EndTest();
        }

        [Test]
        public void CuoiTuanGapDoi()
        {
            Assert.AreEqual(250, TuiQua.Limit(SAT)); Assert.AreEqual(250, TuiQua.Limit(SUN)); Assert.AreEqual(125, TuiQua.Limit(SUN + DAY), "thứ Hai");
            Assert.AreEqual(125, TuiQua.Limit(SAT - DAY), "thứ Sáu");
            var g = NewGame(SAT);
            for (int i = 0; i < 5; i++) Assert.AreEqual(50, g.TqTestGive(50));
            Assert.AreEqual(5, g.TqTestGive(5)); Assert.AreEqual(0, g.TqTestGive(5)); Assert.AreEqual(255, g.TqHave());
        }

        [Test]
        public void XoaKhiSangThang()
        {
            var g = NewGame(END_MONTH); Assert.AreEqual(20, g.TqTestGive(20)); Assert.IsFalse(g.TqStale); Assert.IsNull(g.TqOpenWhy());
            // Sang tháng (1/1 theo GMT+7, dù giờ UTC vẫn là 31/12): túi cũ hết hạn, không mở được
            g.C.Epoch = NEW_MONTH; Assert.IsTrue(g.TqStale); Assert.AreEqual(TuiQua.EXPIRED, g.TqOpenWhy()); Assert.AreEqual(TuiQua.EXPIRED, g.UseGoodsWhy(TuiQua.ID));
            g.Events.Clear();
            Assert.IsFalse(g.UseGoods(TuiQua.ID)); Assert.AreEqual(0, g.TqHave(), "dùng túi hết hạn thì thu hồi cả");
            Assert.Contains(TuiQua.EXPIRED, Logs(g));
            Assert.IsFalse(g.TqStale); Assert.AreEqual(0, g.TqExpire(), "đã ghi tháng mới");
            // Nhận túi ở tháng mới vẫn được; túi tháng trước còn giữ thì bị thu hồi lúc nhận
            var g2 = NewGame(END_MONTH); g2.TqTestGive(30); g2.C.Epoch = NEW_MONTH;
            Assert.AreEqual(5, g2.TqTestGive(5)); Assert.AreEqual(5, g2.TqHave());
            // Mở game (AddOnline khung đầu) cũng thu hồi; túi bản khóa cũng mất
            var g3 = NewGame(END_MONTH); g3.TqTestGive(7); g3.C.Mats[Shops.MatKey(TuiQua.ID, true)] = 3; g3.C.Epoch = NEW_MONTH;
            g3.AddOnline(1); Assert.AreEqual(0, g3.TqHave());
            // Cùng tháng thì không đổi gì
            var g4 = NewGame(TUE); g4.TqTestGive(9); g4.C.Epoch += 10 * DAY; g4.AddOnline(1); Assert.AreEqual(9, g4.TqHave());
        }

        [Test]
        public void KinhNghiemThayThe()
        {
            // 500 × cấp mỗi túi thay 5 triệu của server (chủ dự án chốt 26/12/2026); cấp tối đa không cộng. Đo bằng tổng kinh nghiệm vì túi có
            // thể làm lên cấp, túi sau tính theo cấp mới
            Assert.AreEqual(18500, TuiQua.Xp(37)); Assert.AreEqual(0, TuiQua.Xp(World.LEVEL_MAX));
            var g = NewGame(TUE, 20); g.TqTestGive(3);
            double t0 = TotXp(g.C); Assert.IsNotNull(g.TqOpen()); Assert.AreEqual(TuiQua.Xp(20), TotXp(g.C) - t0, 1e-6); Assert.AreEqual(2, g.TqHave());
            double l1 = g.C.Lvl, t1 = TotXp(g.C); Assert.IsTrue(g.UseGoods(TuiQua.ID)); Assert.AreEqual(TuiQua.Xp(l1), TotXp(g.C) - t1, 1e-6);
            // Cấp tối đa: 10 danh vọng hay 10 điểm sư môn (tbAdditionAward)
            var m = NewGame(TUE, World.LEVEL_MAX); m.TqTestGive(20);
            double fame = m.C.Fame, sm = m.Sumon.Pts; m.TqOpen(20);
            Assert.AreEqual(0, m.C.Xp); Assert.AreEqual(200, (m.C.Fame - fame) + (m.Sumon.Pts - sm));
            Assert.IsTrue(m.C.Fame > fame && m.Sumon.Pts > sm, "cả hai nhánh đều ra trong 20 túi");
        }

        [Test]
        public void MoTui()
        {
            var g = NewGame(TUE, 30); g.TqTestGive(100);
            var before = new Dictionary<string, double>(); foreach (var kv in g.C.Mats) before[kv.Key] = kv.Value;
            double books = g.C.Books?.Count ?? 0;
            g.Events.Clear();
            double x0 = TotXp(g.C);
            string text = g.TqOpen(TuiQua.OPEN_ALL);
            Assert.IsNotNull(text); StringAssert.StartsWith("Mở 100 Túi Quà Võ Lâm: được ", text);
            Assert.AreEqual(0, g.TqHave()); Assert.GreaterOrEqual(TotXp(g.C) - x0, 100 * TuiQua.Xp(30) - 1e-6, "mỗi túi ít nhất 500 × cấp 30");
            Assert.IsNull(g.TqOpen(), "hết túi"); Assert.IsNotNull(g.TqOpenWhy());
            // Chỉ đổi điểm Phong Hoa, món giữ lại (bản khóa), mật tịch; món nào cũng có trong bảng
            var allowed = new HashSet<string> { TrangSuc.K_PTS, Shops.MatKey(TuiQua.ID, false), Shops.MatKey(TuiQua.ID, true) };
            foreach (var e in TuiQua.ITEMS) if (!e.Book) allowed.Add(Shops.MatKey(e.Id, true));
            double gotItems = 0;
            foreach (var kv in g.C.Mats)
            {
                double was = before.TryGetValue(kv.Key, out var v) ? v : 0; if (kv.Value == was) continue;
                Assert.IsTrue(allowed.Contains(kv.Key), kv.Key + ": không thuộc bảng túi");
                if (kv.Key != TrangSuc.K_PTS && !kv.Key.Contains(TuiQua.ID)) gotItems += kv.Value - was;
            }
            double ph = g.C.Mats[TrangSuc.K_PTS] - (before.TryGetValue(TrangSuc.K_PTS, out var p0) ? p0 : 0);
            Assert.Greater(ph, 60, "100 túi trung bình 120 điểm Phong Hoa"); Assert.Less(ph, 200);
            Assert.Greater(gotItems + (g.C.Books?.Count ?? 0) - books, 0, "100 túi có món");
            // Một dòng nhật ký cho cả lần mở hết
            Assert.AreEqual(1, Logs(g).Count(t => t.StartsWith("Mở 100 Túi Quà Võ Lâm")));
            // Tất định: cùng hạt giống cùng kết quả
            var g2 = NewGame(TUE, 30); g2.TqTestGive(100); Assert.AreEqual(text, g2.TqOpen(TuiQua.OPEN_ALL));
        }

        [Test]
        public void NguonOnline60Phut()
        {
            var g = NewGame(TUE);
            g.AddOnline(59 * 60 + 59); Assert.AreEqual(0, g.TqHave());
            g.AddOnline(1); Assert.AreEqual(TuiQua.ONLINE_N, g.TqHave()); Assert.AreEqual(5, g.TqToday());
            g.AddOnline(600); Assert.AreEqual(5, g.TqHave(), "mỗi ngày một lần");
            // Ngày hôm sau online đủ 60 phút lại được 5 túi
            g.C.Epoch += DAY; g.AddOnline(3600); Assert.AreEqual(10, g.TqHave());
        }
    }
}
