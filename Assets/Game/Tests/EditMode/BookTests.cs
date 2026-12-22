// Mật Tịch JX2 đợt MT1 (Data/Jx2Books.cs, Sim/Game.Book.cs): dữ liệu, công thức sinh và lên cấp đọc từ binary server, tọa thiền theo
// mặc định engine, tu vi chỉ tích khi đang mở game, khảm và tháo yếu quyết, save bản 20 và đổi đồ Mật Tịch kiểu cũ.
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
    public class BookTests
    {
        const double DT = 0.05;
        [SetUp]
        public void Nap()
        {
            if (!Jx2Books.LoadDefault()) Assert.Ignore("chưa có Jx2Data/books.tsv, jue.tsv (chạy Tools/Jx2Gen/gen_books.py)");
        }

        static Game Test(string sect, string branch)
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 5);
            g.StartTest(sect, branch); g.Events.Clear(); return g;
        }

        [Test]
        public void DuLieuMatTichYeuQuyet()
        {
            Assert.AreEqual(180, Jx2Books.BOOKS.Count);
            Assert.AreEqual(394, Jx2Books.JUES.Count);
            Assert.AreEqual(44, Jx2Books.BOOKS.Count(b => b.Grp == "so"));
            var h = Jx2Books.Book(17); Assert.AreEqual("Huyền ảnh Mật tịch", h.Name); Assert.AreEqual("daogia", h.Branch); Assert.AreEqual(45, h.Lvl);
            Assert.AreEqual(98, h.Pts.Length); Assert.AreEqual(100, h.Pts[0]); Assert.AreEqual(1000, h.Pts[8], "lên cấp 10 tốn gấp 10");
            Assert.AreEqual("votong", Jx2Books.Book(3).Branch);
            var cung = Jx2Books.Jue(131); Assert.AreEqual(3, cung.Type); Assert.AreEqual("jx18", cung.Branch);
            Assert.IsTrue(cung.Fx.Exists(f => f.Magic == "state_pierce_attack" && f.Value == 75 && f.When == 8));
            // Số có dấu * nhân theo dòng hỗ trợ rồi làm tròn xuống, chưa mang sách thì giữ số gốc
            var vd = Jx2Books.Jue(89); StringAssert.EndsWith("10%*", vd.Text);
            StringAssert.EndsWith("tăng 3%", Jx2Books.JueText(vd, 30)); StringAssert.EndsWith("tăng 10%", Jx2Books.JueText(vd, -1)); StringAssert.EndsWith("tăng 13%", Jx2Books.JueText(vd, 135));
            Assert.AreEqual("Vô Hình Kiếm", Jx2Books.Book(17).SkillName);
            // Siêu cấp và Bí Điển gieo bậc tăng trưởng 3–6 ở dòng chính (chủ dự án, vòng 2)
            Assert.IsTrue(Jx2Books.BOOKS.Where(b => b.Grp == "sieu" || b.Grp == "bidien").All(b => !b.T.Contains("30;50")));
        }

        [Test]
        public void SinhVaLenCapTheoCongThucJx2()
        {
            var d = Jx2Books.Book(1); var r = new Rng(7);
            for (int i = 0; i < 200; i++)
            {
                var b = Jx2Books.Make(d, r, i + 1);
                Assert.That(b.S[0], Is.InRange(6, 11), "khởi điểm 60;120 chia 10, cận trên không tới");
                Assert.That(b.T[0], Is.InRange(3, 4));
                Assert.AreEqual(2, b.Pg); Assert.That(b.Q, Is.InRange(0, 5)); Assert.AreEqual(1, b.Lvl); Assert.AreEqual(0, b.Thanh);
            }
            // Dòng chính cấp 99: trung bình khoảng 67 khi luyện thường, khoảng 77 khi luyện kỹ (mô phỏng chính xác ở catalog)
            double Mean(bool ky)
            {
                double s = 0; var rr = new Rng(ky ? 11 : 3);
                for (int i = 0; i < 400; i++) { var b = Jx2Books.Make(d, rr, i); for (int l = 1; l < 99; l++) Jx2Books.LevelUp(b, rr, ky); Assert.AreEqual(99, b.Lvl); Assert.LessOrEqual(b.Pg, 4); Assert.LessOrEqual(b.Thanh, 10); s += b.S[0]; }
                return s / 400;
            }
            Assert.AreEqual(67, Mean(false), 4); Assert.AreEqual(77, Mean(true), 4);
            Assert.AreEqual(1000, Jx2Books.Need(d, 9, false)); Assert.AreEqual(200, Jx2Books.Need(d, 1, true)); Assert.AreEqual(0, Jx2Books.Need(d, 99, false));
        }

        [Test]
        public void ToaThienTheoMacDinhEngine()
        {
            Assert.AreEqual(182.0 / 18, Jx2Books.SecPerPoint(1), 1e-9); Assert.AreEqual(47.0 / 18, Jx2Books.SecPerPoint(4), 1e-9);
            var g = Test("vodang", "daogia"); var c = g.C;
            var b = g.GainBook(17); Assert.IsNotNull(b);
            Assert.IsTrue(g.BookEquip(b.Id)); Assert.AreSame(b, g.BookWorn);
            Assert.IsNotNull(g.MeditateWhy(), "chưa có tu vi");
            c.TuVi = 500; Assert.IsTrue(g.Meditate(true));
            for (int i = 0; i < 101 / DT; i++) { g.Tick(DT); g.Events.Clear(); }
            Assert.AreEqual(9, b.Pts + (b.Lvl - 1) * 100, 1e-9, "10,1 giây một điểm ở ×1");
            Assert.AreEqual(491, c.TuVi, 1e-9);
            // Đại Nhân sâm: nhanh gấp 4, giây nhân sâm chỉ trừ khi đang ngồi
            g.Meditate(false); c.SamDai = Jx2Books.SAM_SEC; double p0 = b.Pts + (b.Lvl - 1) * 100; Assert.IsTrue(g.Meditate(true));
            for (int i = 0; i < 26.2 / DT; i++) { g.Tick(DT); g.Events.Clear(); }
            Assert.AreEqual(10, b.Pts + (b.Lvl - 1) * 100 - p0, 1e-9);
            Assert.Less(c.SamDai, Jx2Books.SAM_SEC);
            // Đi là đứng dậy
            g.MoveTo(g.Player.X + 2, g.Player.Y); g.Tick(DT); Assert.IsFalse(g.Meditating);
            double sam = c.SamDai; for (int i = 0; i < 20; i++) { g.Tick(DT); g.Events.Clear(); } Assert.AreEqual(sam, c.SamDai);
        }

        [Test]
        public void TuViChiTichKhiMoGame()
        {
            var g = Test("vodang", "daogia"); var c = g.C; c.TuVi = 0; c.TuViT = 0;
            g.AddOnline(599); Assert.AreEqual(0, c.TuVi);
            g.AddOnline(1); Assert.AreEqual(Jx2Books.TuViStep(c.Lvl), c.TuVi);
            // Tick của game (kể cả chạy bù) không cộng tu vi
            for (int i = 0; i < 700 / DT; i += 50) { g.Tick(DT); g.Events.Clear(); }
            Assert.AreEqual(Jx2Books.TuViStep(c.Lvl), c.TuVi);
            // Tu Chân Yếu Quyết +1000, kẹp ở trần
            c.Mats[Jx2Books.K_TU_CHAN] = 2; Assert.IsTrue(g.UseGoods(Jx2Books.K_TU_CHAN)); Assert.AreEqual(1000 + Jx2Books.TuViStep(c.Lvl), c.TuVi);
            c.TuVi = g.TuViMax; Assert.IsNotNull(g.UseGoodsWhy(Jx2Books.K_TU_CHAN), "tu vi đầy thì không dùng");
        }

        [Test]
        public void KhamVaThaoYeuQuyet()
        {
            var g = Test("vodang", "daogia"); var c = g.C;
            g.GainJue(89); g.GainJue(105); g.GainJue(314); g.GainJue(93); g.GainJue(131);
            Assert.IsNotNull(g.JueWhy(89), "chưa mang mật tịch");
            var b = g.GainBook(17); g.BookEquip(b.Id); b.Pg = 2;
            Assert.IsTrue(g.JueInsert(89)); Assert.AreEqual(0, g.JueHave(89));
            Assert.IsNotNull(g.JueWhy(131), "yếu quyết của hệ phái khác");
            Assert.IsTrue(g.JueInsert(93));
            Assert.IsNotNull(g.JueWhy(105), "hết trang");
            b.Pg = 4;
            StringAssert.Contains("cùng chiêu", g.JueWhy(314), "Ngưng-Liệt Diệm loại trừ Liệt Diệm Kiếm quyết (cùng chiêu 130)");
            Assert.IsTrue(g.JueInsert(105)); Assert.AreEqual(3, b.Jue.Count);
            // Tháo: Nữ Oa về túi, Vô Ngấn Thủy xóa
            Assert.IsNotNull(g.JueRemoveWhy(0, true));
            c.Mats[Jx2Books.K_NU_OA] = 1; c.Mats[Jx2Books.K_VO_NGAN] = 1;
            Assert.IsTrue(g.JueRemove(1, true)); Assert.AreEqual(1, g.JueHave(93)); Assert.AreEqual(0, c.Mats[Jx2Books.K_NU_OA]);
            Assert.IsTrue(g.JueRemove(0, false)); Assert.AreEqual(0, g.JueHave(89)); CollectionAssert.AreEqual(new double[] { 105 }, b.Jue);
            Assert.IsTrue(g.JueInsert(314), "đã tháo Liệt Diệm thì khảm được bản Âm Thế");
        }

        [Test]
        public void TuiRaDoJx2TheoNhanh()
        {
            var g = Test("duongmon", "jx6"); var c = g.C;
            string yq = Pouches.PouchId(Pouches.YQ, "daogia", 2), mt = Pouches.PouchId(Pouches.MT, "daogia", 3);
            c.Mats[yq] = 20; c.Mats[mt] = 2;
            foreach (var got in g.OpenPouchAll(yq))
            {
                int id = Jx2Books.JueOfKey(got); Assert.Greater(id, 0, got);
                Assert.AreEqual("jx6", Jx2Books.Jue(id).Branch, "túi Đạo Gia mở ra yếu quyết của nhánh người chơi");
                Assert.AreEqual(Jx2Books.Jue(id).Name, ItemLooks.Goods(got).Name);
            }
            Assert.IsTrue(Pouches.Owned(c.Mats).Exists(k => Jx2Books.JueOfKey(k) > 0), "Túi đồ liệt kê yếu quyết JX2");
            g.OpenPouchAll(mt);
            Assert.AreEqual(2, c.Books.Count); Assert.IsTrue(c.Books.TrueForAll(b => Jx2Books.Book(b.N).Grp == "so" && Jx2Books.Book(b.N).Branch == "jx6"));
        }

        [Test]
        public void DaiSuKienSuMonRaSach()
        {
            var g = Test("vodang", "daogia"); g.EndTest(); var c = g.C; c.Lvl = 55; c.Sect = "vodang"; c.Branch = "daogia";
            // Gọi thẳng phần thưởng qua lệnh trả việc thì cần đứng cạnh sứ giả; ở đây gọi hàm riêng bằng reflection cho gọn
            var f = typeof(Game).GetMethod("SumonBookEvent", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            int books = 0, so = 0;
            for (int day = 0; day < 60; day++)
            {
                c.Epoch += 86400e3;
                for (int i = 0; i < 12; i++) f.Invoke(g, null);
                Assert.LessOrEqual(c.Books.Count - books, 1, "mỗi ngày nhiều nhất một đại sự kiện"); books = c.Books.Count;
            }
            so = c.Books.Count(b => Jx2Books.Book(b.N).Grp == "so");
            Assert.Greater(books, 20, "làm 12 việc mỗi ngày thì gần như ngày nào cũng có đại sự kiện (3% mỗi việc, hôm trước đủ 10 việc mà chưa ra thì chắc có)");
            Assert.Greater(so, 3, "sách sư môn sơ cấp ra được, chậm nhất lần thứ 8 trong kỳ 8 ngày");
            Assert.IsTrue(c.Books.TrueForAll(b => Jx2Books.Book(b.N).Grp != "so" || Jx2Books.Book(b.N).Branch == "daogia"));
            // Dưới cấp 50 thì không có
            var g2 = Test("vodang", "daogia"); g2.EndTest(); g2.C.Lvl = 40; for (int i = 0; i < 200; i++) f.Invoke(g2, null); Assert.AreEqual(0, g2.C.Books.Count);
        }

        [Test]
        public void SaveBan20VaDoiDoCu()
        {
            var g = Test("vodang", "daogia"); g.EndTest();
            var c = g.C; c.Mats["yq_jx126_3"] = 2; c.Mats["yq_jx125_0"] = 1; c.Mats["mt_tu_tieu_kiem_pho"] = 1; c.Books = null;
            var raw = SaveFile.Serialize(c).Replace("\"v\":20", "\"v\":19").Replace(",\"books\":null", "");
            var m = SaveFile.Parse(raw, 0); Assert.IsNotNull(m); Assert.AreEqual(Chars.SAVE_V, m.V); Assert.IsNotNull(m.Books);
            var g2 = new Game(m, 5);
            Assert.AreEqual(2, m.Mats[Jx2Books.JueKey(89)], "Võ Đang Kiếm Pháp → Võ Đang Kiếm quyết");
            Assert.AreEqual(1, m.Mats[Jx2Books.K_TU_CHAN], "Võ Đang Kiếm Kinh không có yếu quyết JX2");
            Assert.AreEqual(1, m.Books.Count); Assert.AreEqual(17, m.Books[0].N);
            Assert.AreEqual(0, m.Mats["mt_tu_tieu_kiem_pho"]);
            // Ghi rồi đọc lại giữ nguyên sách
            var b = m.Books[0]; b.Jue.Add(89); b.Lvl = 12; m.BookOn = b.Id;
            var again = SaveFile.Parse(SaveFile.Serialize(m), 0);
            Assert.AreEqual(12, again.Books[0].Lvl); CollectionAssert.AreEqual(new double[] { 89 }, again.Books[0].Jue); Assert.AreEqual(b.Id, again.BookOn);
            // Sách dị dạng bị bỏ, save vẫn đọc được
            var bad = SaveFile.Serialize(m).Replace("\"s\":[", "\"s\":[\"x\",");
            var mb = SaveFile.Parse(bad, 0); Assert.IsNotNull(mb); Assert.AreEqual(0, mb.Books.Count);
            Assert.IsNotNull(g2);
        }
    }
}
