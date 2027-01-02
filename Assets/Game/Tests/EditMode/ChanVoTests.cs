// Chân Võ Mật Tịch (Data/ChanVo.cs, Sim/Game.ChanVo.cs, Sim/Chars.ChanVo.cs, docs/thiet-ke/mat-tich-day-du.md mục 11): bảng tám tầng, tách
// Chân Quyển, tiệm 3072, thăng hoa, lịch luyện, gieo cấp và bảo hiểm, tầng mở theo thứ tự, tọa thiền luyện tầng, tác dụng chỉ số, đổi phái.
using System;
using System.Linq;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Save;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class ChanVoTests
    {
        const double DT = 0.05;

        [SetUp]
        public void Nap()
        {
            if (!Jx2Books.LoadDefault()) Assert.Ignore("chưa có Jx2Data/books.tsv, jue.tsv (chạy Tools/Jx2Gen/gen_books.py)");
        }

        /// <summary>Thiếu Lâm Võ Tông (hệ phái 4, AppendixID 3, Chân Quyển 205), cấp 90</summary>
        static Game Hero(string map = null)
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 9);
            Assert.IsTrue(g.TestBoost("thieulam", "votong")); c.Lvl = 90; g.Refresh();
            if (map != null) g.Enter(map);
            g.Events.Clear(); return g;
        }
        static Book Give(Game g, int n, double lvl = 99) { var b = g.GainBook(n, false); b.Lvl = lvl; return b; }
        static double Has(Game g, string id) => g.C.Mats[id] + g.C.Mats[Shops.LOCK + id];
        /// <summary>Mang Chân Quyển 205 cấp 99 đã thăng hoa</summary>
        static Book Ascended(Game g)
        {
            var b = Give(g, 205); Assert.IsTrue(g.BookEquip(b.Id));
            g.C.Mats[Shops.MatKey(ChanVoData.QUAN_THONG, true)] = 1; Assert.IsTrue(g.CvAscend(), g.CvAscendWhy());
            return b;
        }

        [Test]
        public void BangTamTang()
        {
            Assert.AreEqual(22, ChanVoData.APPS.Length);
            Assert.AreEqual(22, ChanVoData.APPS.Select(a => a.Route).Distinct().Count(), "mỗi hệ phái một AppendixID");
            int[] need = { 150, 150, 400, 500, 600, 700, 1000 };
            foreach (var a in ChanVoData.APPS)
            {
                Assert.AreEqual(8, a.L.Length, a.Name);
                for (int i = 0; i < 7; i++) Assert.AreEqual(need[i], a.L[i].Need, a.Name + " tầng " + (i + 1) + ": NeedExp bản pak [Đ]");
                Assert.AreEqual("state_def_critical_point_increase", a.L[0].Magic); Assert.AreEqual("state_destiny_armor_point_add", a.L[6].Magic);
                Assert.AreEqual("state_critical_damage_increase", a.L[7].Magic); Assert.AreEqual(7, a.L[7].Hi);
                Assert.IsNotNull(Jx2Books.BranchOf(a.Route), a.Name);
            }
            Assert.AreEqual(3, ChanVoData.AppOfRoute(4).Id, "Võ Tông AppendixID 3 (g_Route2AppID)");
            Assert.AreEqual(4, ChanVoData.RouteOf("votong")); Assert.AreEqual(14, ChanVoData.RouteOf("daogia")); Assert.AreEqual(25, ChanVoData.RouteOf("jx25"));
            // Hiệu lực trunc(thấp × cấp / 100): tầng 1 cấp 100 là 25, cấp 1 là 0; tầng 3 công 1–15%; điểm sát thương 50–200; tầng 8 cấp 7 là 140
            var w = ChanVoData.AppOfRoute(4);
            Assert.AreEqual(25, ChanVoData.Effect(w.L[0].Low, 100)); Assert.AreEqual(0, ChanVoData.Effect(w.L[0].Low, 1));
            Assert.AreEqual(15, ChanVoData.Effect(w.L[2].Low, 15)); Assert.AreEqual(200, ChanVoData.Effect(w.L[6].Low, 100)); Assert.AreEqual(140, ChanVoData.Effect(w.L[7].Low, 7));
            Assert.AreEqual(10, ChanVoData.Effect(w.L[5].Low, 20), "Vô Ảnh Cước trị thấp 50: 0–10%");
            Assert.AreEqual(200, ChanVoData.Effect(ChanVoData.AppOfRoute(6).L[2].Low, 20), "Đường Môn tầng 3: 200 điểm sát thương");
            Assert.AreEqual(90, ChanVoData.Effect(ChanVoData.AppOfRoute(25).L[4].Low, 10), "Chích Phong Tuyền giảm 90 khung = 5 giây");
            StringAssert.Contains("Ca Diệp", ChanVoData.Text(w.L[3], 50));
        }

        [Test]
        public void GieoLechVeSoThapVaBaoHiem()
        {
            // Cùng hạt giống thì cùng chuỗi; mọi số trong khoảng
            var r1 = new Rng(5); var r2 = new Rng(5);
            for (int i = 0; i < 2000; i++) { int a = ChanVoData.Roll(1, 100, r1); Assert.AreEqual(a, ChanVoData.Roll(1, 100, r2)); Assert.That(a, Is.InRange(1, 100)); }
            // Khoảng 1–10: q = 0, P(1) = 10³ / 3025, P(10) = 1 / 3025
            var r = new Rng(9); int lo = 0, hi = 0; const int N = 200000;
            for (int i = 0; i < N; i++) { int v = ChanVoData.Roll(1, 10, r); if (v == 1) lo++; if (v == 10) hi++; }
            Assert.AreEqual(1000.0 / 3025, lo / (double)N, 0.006); Assert.AreEqual(1.0 / 3025, hi / (double)N, 0.0003);
            // Ngưỡng bảo hiểm theo bậc màu (chan-vo.md mục 3.4)
            Assert.AreEqual(2, ChanVoData.Pity(1, 100, 10)); Assert.AreEqual(3, ChanVoData.Pity(1, 100, 50)); Assert.AreEqual(7, ChanVoData.Pity(1, 100, 80));
            Assert.AreEqual(2, ChanVoData.Pity(1, 15, 2)); Assert.AreEqual(15, ChanVoData.Pity(1, 15, 8)); Assert.AreEqual(48, ChanVoData.Pity(1, 15, 12));
            Assert.AreEqual(3, ChanVoData.Pity(1, 10, 1)); Assert.AreEqual(23, ChanVoData.Pity(1, 10, 5)); Assert.AreEqual(74, ChanVoData.Pity(1, 10, 8));
            Assert.AreEqual(4, ChanVoData.Grade(1, 100, 100)); Assert.AreEqual(1, ChanVoData.Grade(1, 100, 33)); Assert.AreEqual(2, ChanVoData.Grade(1, 100, 34));
            // Gieo một tầng tới tối đa: lần đầu luôn nhận, cấp không bao giờ giảm, tầng 8 đếm số tầng đã tối đa
            var app = ChanVoData.AppOfRoute(4); var cv = ChanVoData.New(app); var rr = new Rng(77); int rolls = 0;
            var g0 = ChanVoData.Feed(app, cv, 1, rr); rolls++; Assert.IsTrue(g0.Up); Assert.AreEqual(g0.Got, cv.L[0]);
            double last = cv.L[0];
            while (cv.L[0] < 100 && rolls < 5000) { ChanVoData.Feed(app, cv, 1, rr); rolls++; Assert.GreaterOrEqual(cv.L[0], last); last = cv.L[0]; }
            Assert.AreEqual(100, cv.L[0]); Assert.Less(rolls, 1000, "kỳ vọng khoảng 199 lần");
            Assert.AreEqual(1, cv.L[7], "một tầng tối đa thì tầng 8 cấp 1"); Assert.AreEqual(0, ChanVoData.Need(app, cv, 1));
            // Hai lần chạy cùng hạt giống ra cùng kết quả
            var cv2 = ChanVoData.New(app); var rb = new Rng(77); int n2 = 0; while (cv2.L[0] < 100) { ChanVoData.Feed(app, cv2, 1, rb); n2++; }
            Assert.AreEqual(rolls, n2);
        }

        [Test]
        public void PhanGiaiMoiCap()
        {
            // Phân giải ở tab Mật tịch (chủ dự án chốt 02/01/2027): Chân Quyển mọi cấp, ở đâu cũng được, Tinh Hoa = số tách × cấp / 99 làm tròn
            // xuống, ít nhất 1; yếu quyết đã khảm về hành trang
            var g = Hero(); var b71 = Give(g, 205, 71); var cao = Give(g, 30002); var sieu50 = Give(g, 30019, 50); var moi = Give(g, 205, 1); var so = Give(g, 3);
            Assert.AreEqual(7, Game.CvBreakOf(b71)); Assert.AreEqual(20, Game.CvBreakOf(cao)); Assert.AreEqual(15, Game.CvBreakOf(sieu50)); Assert.AreEqual(1, Game.CvBreakOf(moi));
            Assert.AreEqual(0, Game.CvBreakOf(so)); StringAssert.Contains("Chân Quyển", g.CvBreakWhy(so.Id)); Assert.AreEqual(0, g.CvBreak(so.Id)); Assert.IsNotNull(g.BookById(so.Id));
            b71.Jue.Add(89); b71.Jue.Add(93); double j89 = g.JueHave(89);
            Assert.IsNull(g.CvBreakWhy(b71.Id), "không cần đứng ở Tương Dương");
            Assert.AreEqual(7, g.CvBreak(b71.Id)); Assert.IsNull(g.BookById(b71.Id), "cuốn bị hủy");
            Assert.AreEqual(j89 + 1, g.JueHave(89)); Assert.AreEqual(1, g.JueHave(93), "yếu quyết đã khảm về hành trang");
            Assert.AreEqual(20, g.CvBreak(cao.Id)); Assert.AreEqual(15, g.CvBreak(sieu50.Id)); Assert.AreEqual(1, g.CvBreak(moi.Id));
            Assert.AreEqual(43, g.C.Mats[Shops.LOCK + ChanVoData.TINH_HOA], "Tinh Hoa khóa");
            var worn = Give(g, 205); Assert.IsTrue(g.BookEquip(worn.Id)); StringAssert.Contains("Cất", g.CvBreakWhy(worn.Id), "cuốn đang mang phải cất trước");
        }

        [Test]
        public void TachVaTiemTinhHoa()
        {
            var g = Hero(); var b = Give(g, 205); var cao = Give(g, 30002); var sieu = Give(g, 30019); var thap = Give(g, 205, 98); var so = Give(g, 3);
            StringAssert.Contains("Trác Thiên Hành", g.CvSplitWhy(b.Id), "phải đứng ở Tương Dương");
            g.Enter(ChanVoData.NPC_MAP);
            Assert.IsNull(g.CvSplitWhy(b.Id)); Assert.AreEqual(10, g.CvSplit(b.Id)); Assert.IsNull(g.BookById(b.Id), "cuốn bị hủy");
            Assert.AreEqual(20, g.CvSplit(cao.Id)); Assert.AreEqual(30, g.CvSplit(sieu.Id));
            Assert.AreEqual(60, Has(g, ChanVoData.TINH_HOA)); Assert.AreEqual(60, g.C.Mats[Shops.LOCK + ChanVoData.TINH_HOA], "Tinh Hoa khóa (không giao dịch)");
            StringAssert.Contains("cấp 99", g.CvSplitWhy(thap.Id)); Assert.AreEqual(0, g.CvSplit(thap.Id));
            StringAssert.Contains("Chân Quyển", g.CvSplitWhy(so.Id));
            var worn = Give(g, 205); Assert.IsTrue(g.BookEquip(worn.Id)); StringAssert.Contains("Cất", g.CvSplitWhy(worn.Id), "cuốn đang mang phải tháo trước");
            // Tiệm 3072: 30 một Quán Thông Quyển, 10 một Chân Võ Thủ Ký
            Assert.IsTrue(g.CvBuy(ChanVoData.QUAN_THONG)); Assert.AreEqual(30, Has(g, ChanVoData.TINH_HOA)); Assert.AreEqual(1, Has(g, ChanVoData.QUAN_THONG));
            Assert.IsTrue(g.CvBuy(ChanVoData.THU_KY)); Assert.IsTrue(g.CvBuy(ChanVoData.THU_KY)); Assert.AreEqual(10, Has(g, ChanVoData.TINH_HOA));
            StringAssert.Contains("Cần 30", g.CvBuyWhy(ChanVoData.QUAN_THONG)); Assert.IsFalse(g.CvBuy(ChanVoData.QUAN_THONG));
            Assert.IsNotNull(g.CvBuyWhy("tieu_nhan_sam"));
            Assert.IsNotNull(ItemLooks.Goods(ChanVoData.TINH_HOA)); Assert.IsTrue(Shops.Usable(ChanVoData.QUAN_THONG)); Assert.IsTrue(Shops.Usable(ChanVoData.HON_THACH));
            Assert.AreEqual(ChanVoData.ROLE, World.NpcsOf(ChanVoData.NPC_MAP).Find(n => n.Id == ChanVoData.NPC_ID)?.Role);
        }

        /// <summary>
        /// Bảng Chân Võ tách sách bằng hai lần bấm (ChanVoPanel.TapSplit): lần đầu chỉ hỏi lý do và danh sách, không đụng tới cuốn; cuốn chỉ mất
        /// khi lệnh tách chạy. Nhãn ngắn dưới ấn của mọi tầng, mọi hệ phái không rỗng, không kèm trị (tên chiêu có thể có ngoặc, như "(Điêu)")
        /// </summary>
        [Test]
        public void TachHaiLanBamVaNhanTang()
        {
            var g = Hero(ChanVoData.NPC_MAP); var b = Give(g, 205);
            for (int i = 0; i < 3; i++) { Assert.IsNull(g.CvSplitWhy(b.Id)); Assert.IsTrue(g.CvSplitList().Contains(b)); }
            Assert.IsNotNull(g.BookById(b.Id), "hỏi lại, đổi tab không làm mất sách");
            Assert.AreEqual(10, g.CvSplit(b.Id)); Assert.IsNull(g.BookById(b.Id));
            foreach (var a in ChanVoData.APPS)
                foreach (var ly in a.L)
                {
                    var l = ChanVoData.Label(ly); Assert.IsFalse(string.IsNullOrEmpty(l), a.Name);
                    StringAssert.DoesNotContain("+", l, a.Name); StringAssert.DoesNotContain("state_", l, a.Name);
                }
            Assert.AreEqual("Vô Thường côn pháp", ChanVoData.Label(ChanVoData.APPS[0].L[3]));
            Assert.IsFalse(string.IsNullOrEmpty(ChanVoData.KY_DESC));
        }

        [Test]
        public void ThangHoaDuThieuDieuKien()
        {
            var g = Hero(); var c = g.C;
            StringAssert.Contains("Phải mang", g.CvAscendWhy());
            var so = Give(g, 3); Assert.IsTrue(g.BookEquip(so.Id)); StringAssert.Contains("Chỉ Sư Môn Chân Quyển", g.CvAscendWhy(), "sơ cấp không thăng hoa");
            var b = Give(g, 205, 98); Assert.IsTrue(g.BookEquip(b.Id)); StringAssert.Contains("chưa đầy cấp", g.CvAscendWhy());
            b.Lvl = 99; StringAssert.Contains("Quán Thông Quyển", g.CvAscendWhy());
            c.Mats[Shops.MatKey(ChanVoData.QUAN_THONG, true)] = 1;
            c.TuVi = 1e6; Assert.IsTrue(g.Meditate(false)); Assert.IsNull(g.CvAscendWhy());
            // Dùng Quán Thông Quyển ở Túi đồ là thăng hoa
            Assert.IsTrue(g.UseGoods(ChanVoData.QUAN_THONG)); Assert.IsNotNull(b.Cv);
            Assert.AreEqual(3, b.Cv.App); Assert.AreEqual(4, b.Cv.Route); Assert.AreEqual(8, b.Cv.L.Count); Assert.AreEqual(7, b.Cv.F.Count); Assert.IsTrue(b.Cv.L.All(x => x == 0));
            Assert.AreEqual(0, Has(g, ChanVoData.QUAN_THONG));
            c.Mats[Shops.MatKey(ChanVoData.QUAN_THONG, true)] = 1; StringAssert.Contains("đã thăng hoa", g.CvAscendWhy(), "mỗi cuốn một lần");
            // Đang tọa thiền luyện Chân Võ thì không thăng hoa cuốn khác
            c.LichLuyen = 10; Assert.IsTrue(g.CvTrain(1), g.CvTrainWhy(1));
            var b2 = Give(g, 30002); StringAssert.Contains("Đang tọa thiền", g.CvAscendWhy());
        }

        [Test]
        public void LichLuyenVaHonThach()
        {
            var g = Hero(); var c = g.C; c.TuVi = 2_000_000; c.LichLuyen = 0;
            Assert.AreEqual(5000, g.CvExchange(10000), "kẹp theo trần giữ 5.000"); Assert.AreEqual(5000, c.LichLuyen);
            Assert.AreEqual(2_000_000 - 5000 * 300, c.TuVi, 1e-9, "300 tu vi một lịch luyện");
            StringAssert.Contains("đã đầy", g.CvExchangeWhy(1)); Assert.AreEqual(0, g.CvExchange(1));
            c.LichLuyen = 0; c.TuVi = 299; StringAssert.Contains("300 tu vi", g.CvExchangeWhy(1));
            c.TuVi = 1000; Assert.AreEqual(3, g.CvExchange(10), "kẹp theo tu vi"); Assert.AreEqual(100, c.TuVi, 1e-9);
            // Hồn Thạch: chỉ chặn khi đã đầy, phần cộng không kẹp
            c.Mats[Shops.MatKey(ChanVoData.HON_THACH, false)] = 2; c.LichLuyen = 4800;
            Assert.IsTrue(g.UseGoods(ChanVoData.HON_THACH)); Assert.AreEqual(5300, c.LichLuyen);
            StringAssert.Contains("đã đầy", g.UseGoodsWhy(ChanVoData.HON_THACH)); Assert.IsFalse(g.UseGoods(ChanVoData.HON_THACH));
            Assert.Greater(Shops.LsTOf(ChanVoData.HON_THACH), 0, "bán ở Ngự Các");
        }

        [Test]
        public void LuyenTangTheoThuTuVaToaThien()
        {
            var g = Hero(); var c = g.C; var b = Ascended(g); var cv = b.Cv;
            StringAssert.Contains("lịch luyện không đủ", g.CvTrainWhy(1));
            c.LichLuyen = 400;
            StringAssert.Contains("cấp trước đó", g.CvTrainWhy(2), "tầng 2 khóa khi tầng 1 chưa luyện");
            StringAssert.Contains("Tầng 8", g.CvTrainWhy(8)); Assert.IsNotNull(g.CvTrainWhy(0));
            Assert.IsNull(g.CvTrainWhy(1));
            // Tọa thiền: 18 lịch luyện một giây, 150 điểm một lần gieo
            Assert.IsTrue(g.CvTrain(1)); Assert.IsTrue(g.Meditating); Assert.AreEqual(1, g.CvTraining);
            for (int i = 0; i < 8.5 / DT; i++) { g.Tick(DT); g.Events.Clear(); }
            Assert.Greater(cv.L[0], 0, "đã gieo một lần sau 150 khung"); Assert.AreEqual(400 - 150 - cv.Pts, c.LichLuyen, 1e-9);
            Assert.IsNull(g.CvTrainWhy(2), "tầng 1 có cấp thì mở tầng 2");
            // Đi là đứng dậy, điểm đã nạp giữ trên cuốn
            g.MoveTo(g.Player.X + 2, g.Player.Y); g.Tick(DT); Assert.IsFalse(g.Meditating); Assert.AreEqual(0, g.CvTraining);
            // Hết lịch luyện thì tự đứng dậy
            c.LichLuyen = 5; Assert.IsTrue(g.CvTrain(1));
            for (int i = 0; i < 1 / DT; i++) { g.Tick(DT); g.Events.Clear(); }
            Assert.IsFalse(g.Meditating); Assert.AreEqual(0, c.LichLuyen);
            // Cuốn chưa đầy cấp (Kỷ Yếu chép sang cuốn chưa luyện) thì báo lỗi của engine
            b.Lvl = 98; c.LichLuyen = 10; StringAssert.Contains("chưa đầy cấp", g.CvTrainWhy(1)); b.Lvl = 99;
            // Auto không luyện: bật auto là đứng dậy
            Assert.IsTrue(g.CvTrain(1)); c.BotOn = true; g.Tick(DT); Assert.IsFalse(g.Meditating); c.BotOn = false;
        }

        [Test]
        public void TacDungChiSoVaDoiPhai()
        {
            var g = Hero(); var c = g.C; var b = Ascended(g);
            var s0 = Chars.CalcStats(c);
            Assert.AreEqual(s0.CritDef, Chars.CalcStats(c).CritDef, "cấp 0 không cộng gì");
            for (int i = 0; i < 7; i++) b.Cv.L[i] = ChanVoData.AppOfRoute(4).L[i].Hi; b.Cv.L[7] = 7;
            var s1 = Chars.CalcStats(c);
            Assert.AreEqual(s0.CritDef + 0.25, s1.CritDef, 1e-9, "tầng 1 phòng thủ bạo kích 25%");
            Assert.AreEqual(s0.CritDRes + 0.5, s1.CritDRes, 1e-9, "tầng 2 giảm sát thương bạo kích 50%");
            Assert.AreEqual(s0.VoCu + 200, s1.VoCu, 1e-9, "tầng 7 Vô Cụ 200");
            Assert.AreEqual(s0.CritD + 1.4, s1.CritD, 1e-9, "tầng 8 cấp 7 bạo kích cộng thêm 140%");
            Assert.Greater(s1.MatkMax, s0.MatkMax, "tầng 3 nội công +15% (Võ Tông dùng nội công)");
            Assert.AreEqual(s0.PatkMax, s1.PatkMax, 1e-9, "tầng 3 của Võ Tông không cộng ngoại công");
            // Tầng 4–6 chỉnh chiêu: Ca Diệp Thối (36) +50%, Văn Thù Xuất Vân Thối (39) +30%, Vô Ảnh Cước (42) +10%
            g.Refresh(); StringAssert.Contains("sát thương +50%", g.JueNote("jx36") ?? "");
            StringAssert.Contains("sát thương +10%", g.JueNote("jx42") ?? "");
            // Đổi phái thì hết tác dụng (hệ phái người chơi khác hệ phái lưu trên cuốn)
            c.Branch = "daogia"; var s2 = Chars.CalcStats(c); g.Refresh();
            Assert.AreEqual(s0.CritDef, s2.CritDef, 1e-9); Assert.AreEqual(s0.VoCu, s2.VoCu, 1e-9); Assert.IsFalse(Chars.CvFits(c, b.Cv));
            Assert.IsNull(g.JueNote("jx36"));
            // Cất sách thì hết tác dụng
            c.Branch = "votong"; Assert.AreEqual(s1.VoCu, Chars.CalcStats(c).VoCu, 1e-9); g.BookOff(); Assert.AreEqual(s0.VoCu, Chars.CalcStats(c).VoCu, 1e-9);
        }

        [Test]
        public void ThuKyVaKyYeu()
        {
            var g = Hero(); var c = g.C; var b = Ascended(g); b.Cv.L[0] = 40; b.Cv.L[1] = 20; b.Cv.F[0] = 1;
            StringAssert.Contains("Thủ Ký", g.CvRecordWhy());
            c.Mats[Shops.MatKey(ChanVoData.THU_KY, true)] = 1;
            Assert.IsTrue(g.UseGoods(ChanVoData.THU_KY), g.UseGoodsWhy(ChanVoData.THU_KY)); Assert.AreEqual(0, Has(g, ChanVoData.THU_KY));
            Assert.AreEqual(1, c.KyYeu.Count); var k = c.KyYeu[0];
            Assert.AreEqual(122, k.Ky, "0/107/205 ghép 2/114/122"); Assert.AreEqual(40, k.Cv.L[0]); Assert.AreEqual(1, k.Cv.F[0]);
            StringAssert.Contains("Tiềm Long Túc Diệt", ChanVoData.KyName(122), "tên theo cuốn ghép thật [Đ]");
            Assert.IsNotNull(b.Cv, "cuốn vẫn là đã thăng hoa"); Assert.IsTrue(b.Cv.L.All(x => x == 0), "mọi tầng về 0");
            // Chép sang cuốn siêu cấp cùng hệ phái (dùng chung Kỷ Yếu 122)
            var s = Give(g, 30019); Assert.IsTrue(g.BookEquip(s.Id)); Assert.AreEqual(122, ChanVoData.KyOf(Jx2Books.Book(30019)));
            StringAssert.Contains("chưa thăng hoa", g.CvApplyWhy(k.Id));
            c.Mats[Shops.MatKey(ChanVoData.QUAN_THONG, true)] = 1; Assert.IsTrue(g.CvAscend());
            s.Lvl = 98; StringAssert.Contains("chưa đầy cấp", g.CvApplyWhy(k.Id)); s.Lvl = 99;
            Assert.IsNull(g.CvApplyWhy(k.Id)); Assert.IsTrue(g.CvApply(k.Id));
            Assert.AreEqual(40, s.Cv.L[0]); Assert.AreEqual(20, s.Cv.L[1]); Assert.AreEqual(0, c.KyYeu.Count, "Kỷ Yếu mất sau khi chép");
            Assert.Greater(Chars.CalcStats(c).CritDef, 0, "Chân Võ đã chép có tác dụng");
            // Kỷ Yếu của hệ phái khác không hợp; lưu và nạp giữ Kỷ Yếu
            c.KyYeu.Add(new CvNote { Id = 77, Ky = 121, Cv = ChanVoData.New(ChanVoData.AppOfRoute(2)) });
            StringAssert.Contains("không hợp", g.CvApplyWhy(77));
            var d = SaveFile.Parse(SaveFile.Serialize(c), 0); Assert.AreEqual(1, d.KyYeu.Count); Assert.AreEqual(121, d.KyYeu[0].Ky);
            var bad = SaveFile.Serialize(c).Replace("\"ky\":121", "\"ky\":5"); Assert.AreEqual(0, SaveFile.Parse(bad, 0).KyYeu.Count, "mã Kỷ Yếu lạ thì bỏ");
        }

        [Test]
        public void LuuVaNapChanVo()
        {
            var g = Hero(); var c = g.C; var b = Ascended(g); b.Cv.L[0] = 37; b.Cv.F[0] = 2; b.Cv.Layer = 1; b.Cv.Pts = 40; c.LichLuyen = 1234;
            var js = SaveFile.Serialize(c); StringAssert.Contains("\"lichLuyen\":1234", js); StringAssert.Contains("\"cv\":{", js);
            var d = SaveFile.Parse(js, 0); var db = d.Books.Find(x => x.Id == b.Id);
            Assert.AreEqual(1234, d.LichLuyen); Assert.AreEqual(37, db.Cv.L[0]); Assert.AreEqual(2, db.Cv.F[0]); Assert.AreEqual(40, db.Cv.Pts); Assert.AreEqual(3, db.Cv.App);
            Assert.AreEqual(js, SaveFile.Serialize(d), "ghi lại lần hai giống lần đầu");
            // Bản 25 lên 26: không có lịch luyện, sách chưa thăng hoa
            var old = SaveFile.Serialize(Chars.SimChar("Cũ", BotConfig.DefaultBot())).Replace("\"v\":" + Js.Num(Chars.SAVE_V) + ",", "\"v\":25,").Replace(",\"lichLuyen\":0", "").Replace(",\"kyYeu\":[]", "");
            StringAssert.DoesNotContain("lichLuyen", old); StringAssert.DoesNotContain("kyYeu", old);
            var o = SaveFile.Parse(old, 0); Assert.IsNotNull(o); Assert.AreEqual(Chars.SAVE_V, o.V); Assert.AreEqual(0, o.LichLuyen); Assert.AreEqual(0, o.KyYeu.Count);
            // Chân Võ dị dạng: AppendixID lạ thì bỏ (cuốn thành chưa thăng hoa); cấp vượt khoảng thì kẹp; bộ đếm thiếu thì về 0
            string bad = js.Replace("\"app\":3", "\"app\":99"); var e = SaveFile.Parse(bad, 0); Assert.IsNotNull(e); Assert.IsNull(e.Books.Find(x => x.Id == b.Id).Cv);
            string big = js.Replace("\"l\":[37,", "\"l\":[500,").Replace("\"f\":[2,0,0,0,0,0,0]", "\"f\":[2]");
            var f = SaveFile.Parse(big, 0); var fb = f.Books.Find(x => x.Id == b.Id).Cv;
            Assert.AreEqual(100, fb.L[0]); Assert.AreEqual(7, fb.F.Count); Assert.AreEqual(2, fb.F[0]);
            string neg = js.Replace("\"lichLuyen\":1234", "\"lichLuyen\":-5"); Assert.AreEqual(0, SaveFile.Parse(neg, 0).LichLuyen);
        }
    }
}
