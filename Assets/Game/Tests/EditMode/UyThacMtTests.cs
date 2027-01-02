// Ủy thác luyện mật tịch (Sim/Game.UyThacMt.cs, docs/thiet-ke/mat-tich-day-du.md mục 13): rời game hay ẩn tab lúc đang tọa thiền thì luyện
// tiếp bằng thời gian Bạch Câu Hoàn, dừng khi hết thời gian đó, hết tu vi, lịch luyện hay cuốn, tầng tối đa; không tích tu vi; save bản 32.
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Save;
using LacKiem.Sim;
using Newtonsoft.Json.Linq;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class UyThacMtTests
    {
        // SPP: giây mỗi điểm ở ×1; K: chủ dự án 30/12/2026 giảm thời gian luyện còn một nửa, các mốc thời gian nhân K để giữ số điểm
        const double DT = 0.05, NOW = 1.8e12;
        static readonly double SPP = Jx2Books.SecPerPoint(1), K = Jx2Books.MEDITATE_K;

        [SetUp]
        public void Nap()
        {
            if (!Jx2Books.LoadDefault()) Assert.Ignore("chưa có Jx2Data/books.tsv, jue.tsv (chạy Tools/Jx2Gen/gen_books.py)");
        }

        static Game Hero(string sect = "vodang", string branch = "daogia")
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 7);
            Assert.IsTrue(g.TestBoost(sect, branch)); c.Lvl = 90; g.Refresh(); g.Events.Clear(); return g;
        }
        /// <summary>Mang Huyền ảnh Mật tịch, có tu vi, quỹ Bạch Câu Hoàn thường pill giây, rồi ngồi</summary>
        static Book Sit(Game g, double tuvi, double pill)
        {
            var b = g.GainBook(17, false); Assert.IsTrue(g.BookEquip(b.Id));
            g.C.TuVi = tuvi; g.C.Mats[Economy.OFFLINE_S] = pill; Assert.IsTrue(g.Meditate(true)); g.Events.Clear(); return b;
        }

        [Test]
        public void RoiGameLuyenDungSoDiemTheoThoiGian()
        {
            var g = Hero(); var c = g.C; var b = Sit(g, 500, 8 * 3600);
            Assert.AreEqual(b.Id, c.MedOn, "đang ngồi thì save ghi cuốn đang luyện"); Assert.AreEqual(0, c.MedCv);
            double tuViT = c.TuViT;
            var r = g.MedAway(1000 * K);
            Assert.AreEqual(98, r.Pts, "đúng nhịp một điểm như khi ngồi thật"); Assert.AreEqual(98, r.TuVi);
            Assert.AreEqual(500 - 98, c.TuVi, 1e-9, "không tích thêm tu vi trong lúc ủy thác"); Assert.AreEqual(tuViT, c.TuViT);
            Assert.AreEqual(1000 * K, r.Used, 1e-6); Assert.AreEqual(8 * 3600 - 1000 * K, g.OfflineLeft(), 1e-6, "chỉ trừ phần đã ngồi");
            Assert.IsTrue(g.Meditating, "còn Bạch Câu Hoàn thì vẫn ngồi"); Assert.IsTrue(r.Over); Assert.IsNull(r.End);
            // Ngồi tiếp qua mốc lên cấp (100 điểm cho cấp 1 lên 2)
            var r2 = g.MedAway(100 * K);
            Assert.AreEqual(2, b.Lvl); Assert.AreEqual(1, r2.Lv0); Assert.AreEqual(2, r2.Lv);
            Assert.AreEqual(108, r.Pts + r2.Pts, "550 giây liền mạch được 108 điểm"); Assert.AreEqual(8, b.Pts);
        }

        [Test]
        public void NhanSamDungHeSoVaTruGiay()
        {
            var g = Hero(); var c = g.C; Sit(g, 500, 8 * 3600); c.SamDai = Jx2Books.SecPerPoint(4) * 5;
            var r = g.MedAway(Jx2Books.SecPerPoint(4) * 5 + SPP);
            Assert.AreEqual(6, r.Pts, 1e-9, "5 điểm ở ×4 rồi 1 điểm ở ×1"); Assert.AreEqual(0, c.SamDai, 1e-9);
        }

        [Test]
        public void DungKhiHetBachCauHoan()
        {
            var g = Hero(); var c = g.C; var b = Sit(g, 500, 500 * K);
            var r = g.MedAway(3600);
            Assert.AreEqual(500 * K, r.Total); Assert.AreEqual(500 * K, r.Used, 1e-6); Assert.AreEqual(49, r.Pts);
            Assert.AreEqual("hết thời gian Bạch Câu Hoàn", r.End); Assert.IsFalse(g.Meditating); Assert.AreEqual(0, c.MedOn, "đứng dậy thì xóa trạng thái ngồi");
            Assert.AreEqual(0, g.OfflineLeft());
            // Quỹ Đại trừ trước, rồi qua quỹ thường trong cùng lượt (đủ tu vi để không dừng vì hết tu vi trước 450 giây)
            var g2 = Hero(); Sit(g2, 5000, 300); g2.C.Mats[Economy.OFFLINE_DAI_S] = 200;
            var r3 = g2.MedAway(450); Assert.AreEqual(450, r3.Used, 1e-6); Assert.AreEqual(0, g2.C.Mats[Economy.OFFLINE_DAI_S]); Assert.AreEqual(50, g2.C.Mats[Economy.OFFLINE_S], 1e-6);
        }

        [Test]
        public void DungKhiHetTuViHayCapToiDa()
        {
            var g = Hero(); var c = g.C; Sit(g, 30, 8 * 3600);
            var r = g.MedAway(3600);
            Assert.AreEqual(30, r.Pts); Assert.AreEqual(0, c.TuVi, 1e-9); Assert.AreEqual("hết tu vi", r.End); Assert.IsFalse(g.Meditating);
            Assert.AreEqual(30 * SPP, r.Used, 1e-6, "hết tu vi thì thôi tiêu Bạch Câu Hoàn");
            Assert.AreEqual(8 * 3600 - 30 * SPP, g.OfflineLeft(), 1e-6);
            // Cuốn còn 3 điểm nữa là cấp 99
            var g2 = Hero(); var b2 = Sit(g2, 100, 8 * 3600); g2.Meditate(false);
            b2.Lvl = 98; b2.Pts = Jx2Books.Need(Jx2Books.Book(b2.N), 98, false) - 3; Assert.IsTrue(g2.Meditate(true));
            var r2 = g2.MedAway(3600);
            Assert.AreEqual(99, b2.Lvl); Assert.AreEqual(3, r2.Pts); Assert.AreEqual("cuốn đã luyện tới cấp tối đa", r2.End);
            Assert.AreEqual(3 * SPP, r2.Used, 1e-6); Assert.IsFalse(g2.Meditating);
        }

        [Test]
        public void KhongCoBachCauHoanThiKhongLuyen()
        {
            var g = Hero(); var c = g.C; var b = Sit(g, 500, 0);
            var r = g.MedAway(3600);
            Assert.IsTrue(r.NoPill); Assert.IsTrue(r.Over); Assert.IsFalse(g.Meditating);
            Assert.AreEqual(0, b.Pts); Assert.AreEqual(500, c.TuVi); Assert.AreEqual(1, b.Lvl);
            Assert.IsNull(g.MedAway(60), "không ngồi thì không có lượt ủy thác");
        }

        [Test]
        public void TabAnTruBachCauHoan()
        {
            var g = Hero(); var c = g.C; Sit(g, 500, 100);
            g.SetTabHidden(true);
            for (int i = 0; i < 20 / DT; i++) { g.Tick(DT); g.Events.Clear(); }
            Assert.AreEqual(80, g.OfflineLeft(), 1e-6, "ẩn tab 20 giây trừ 20 giây Bạch Câu Hoàn"); Assert.IsTrue(g.Meditating);
            Assert.AreEqual(500 - System.Math.Floor(20 / SPP), c.TuVi, 1e-9, "ẩn tab vẫn luyện theo tốc độ tọa thiền");
            for (int i = 0; i < 90 / DT; i++) { g.Tick(DT); g.Events.Clear(); }
            Assert.IsFalse(g.Meditating, "hết Bạch Câu Hoàn lúc ẩn tab thì đứng dậy"); Assert.AreEqual(0, g.OfflineLeft());
            // Hiện lại tab: tọa thiền bình thường, không trừ gì
            g.SetTabHidden(false); c.Mats[Economy.OFFLINE_S] = 50; Assert.IsTrue(g.Meditate(true));
            for (int i = 0; i < 20 / DT; i++) { g.Tick(DT); g.Events.Clear(); }
            Assert.IsTrue(g.Meditating); Assert.AreEqual(50, g.OfflineLeft());
            // Ẩn tab khi không có Bạch Câu Hoàn: đứng dậy ngay nhịp đầu
            c.Mats[Economy.OFFLINE_S] = 0; g.SetTabHidden(true); g.Tick(DT); Assert.IsFalse(g.Meditating);
        }

        [Test]
        public void ChanVoUyThacTheoLichLuyen()
        {
            var g = Hero("thieulam", "votong"); var c = g.C;
            var b = g.GainBook(205, false); b.Lvl = 99; Assert.IsTrue(g.BookEquip(b.Id));
            c.Mats[Shops.MatKey(ChanVoData.QUAN_THONG, true)] = 1; Assert.IsTrue(g.CvAscend(), g.CvAscendWhy());
            c.LichLuyen = 400; c.Mats[Economy.OFFLINE_S] = 8 * 3600; c.TuVi = 77;
            Assert.IsTrue(g.CvTrain(1)); Assert.AreEqual(b.Id, c.MedOn); Assert.AreEqual(1, c.MedCv);
            var r = g.MedAway(5);
            Assert.AreEqual(1, r.Layer); Assert.AreEqual(90, r.Pts, "18 lịch luyện một giây"); Assert.AreEqual(310, c.LichLuyen, 1e-9); Assert.IsTrue(g.Meditating);
            var r2 = g.MedAway(3600);
            Assert.AreEqual(0, c.LichLuyen, 1e-9); Assert.AreEqual("hết lịch luyện", r2.End); Assert.IsFalse(g.Meditating);
            Assert.AreEqual(310 / 18.0, r2.Used, 1e-6, "chỉ trừ thời gian đã nạp lịch luyện"); Assert.AreEqual(2, r2.Feeds, "gieo ở 150 và 300 lịch luyện");
            Assert.AreEqual(77, c.TuVi, "tầng Chân Võ không tốn tu vi");
        }

        [Test]
        public void SaveGhiTrangThaiNgoiVaSaveCuNapDuoc()
        {
            var g = Hero(); var c = g.C; var b = Sit(g, 500, 3600);
            var js = SaveFile.Serialize(c);
            var back = SaveFile.Parse(js, NOW); Assert.IsNotNull(back);
            Assert.AreEqual(Chars.SAVE_V, back.V); Assert.AreEqual(b.Id, back.MedOn); Assert.AreEqual(0, back.MedCv);
            var g2 = new Game(back, 3); Assert.IsTrue(g2.Meditating, "nạp lại vẫn ngồi"); Assert.AreEqual(b.Id, g2.BookTrain.Id);
            // Lúc ghi đang bật auto thì không ngồi lại (auto và tọa thiền không đi cùng nhau)
            var bot = SaveFile.Parse(js, NOW); bot.BotOn = true; Assert.IsFalse(new Game(bot, 3).Meditating);
            // Save bản 31: không có trạng thái ngồi, coi như không ngồi
            var o = JObject.Parse(js); o["v"] = 31; o.Remove("medOn"); o.Remove("medCv");
            var old = SaveFile.Parse(o.ToString(), NOW); Assert.IsNotNull(old, "nạp save bản 31");
            Assert.AreEqual(Chars.SAVE_V, old.V); Assert.AreEqual(0, old.MedOn); Assert.IsFalse(new Game(old, 3).Meditating);
            // Số dị dạng coi như không ngồi
            var bad = JObject.Parse(js); bad["medOn"] = "x"; bad["medCv"] = -2;
            var fx = SaveFile.Parse(bad.ToString(), NOW); Assert.AreEqual(0, fx.MedOn); Assert.AreEqual(0, fx.MedCv);
        }
    }
}
