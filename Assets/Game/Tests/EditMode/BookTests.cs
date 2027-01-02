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
            Assert.AreEqual(216, Jx2Books.BOOKS.Count, "180 cuốn có dòng hỗ trợ, 14 sách trấn phái 0,112 (Data/TranPhai.cs) và 22 cuốn [Siêu] Mật Tịch Siêu Cấp 99 của VNG (Data/MatTich99.cs)");
            Assert.AreEqual(14, Jx2Books.BOOKS.Count(b => b.Grp == TranPhai.GRP));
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
            // Engine 182 và 47 khung mỗi điểm; chủ dự án 30/12/2026 giảm thời gian luyện còn một nửa rồi giảm thêm 40% (0,3), 02/01/2027 tăng tốc
            // độ thêm 30% rồi gấp 3 lần hai lượt (MEDITATE_K = 0,3 / 1,3 / 9)
            Assert.AreEqual(0.3 / 1.3 / 9, Jx2Books.MEDITATE_K, 1e-12);
            Assert.AreEqual(182.0 / 18 * 0.3 / 1.3 / 9, Jx2Books.SecPerPoint(1), 1e-9); Assert.AreEqual(47.0 / 18 * 0.3 / 1.3 / 9, Jx2Books.SecPerPoint(4), 1e-9);
            var g = Test("vodang", "daogia"); var c = g.C;
            var b = g.GainBook(17); Assert.IsNotNull(b);
            Assert.IsTrue(g.BookEquip(b.Id)); Assert.AreSame(b, g.BookWorn);
            Assert.IsNotNull(g.MeditateWhy(), "chưa có tu vi");
            c.TuVi = 500; Assert.IsTrue(g.Meditate(true));
            // Thời gian đo theo SecPerPoint (9,5 điểm, số nhịp làm tròn xuống) để số điểm giữ nguyên khi đổi hệ số
            for (int i = 0; i < Math.Floor(9.5 * Jx2Books.SecPerPoint(1) / DT); i++) { g.Tick(DT); g.Events.Clear(); }
            Assert.AreEqual(9, b.Pts + (b.Lvl - 1) * 100, 1e-9, "khoảng 2,3 giây một điểm ở ×1");
            Assert.AreEqual(491, c.TuVi, 1e-9);
            // Đại Nhân sâm: nhanh gấp 4, giây nhân sâm chỉ trừ khi đang ngồi
            g.Meditate(false); c.SamDai = Jx2Books.SAM_SEC; double p0 = b.Pts + (b.Lvl - 1) * 100; Assert.IsTrue(g.Meditate(true));
            for (int i = 0; i < Math.Floor(10.5 * Jx2Books.SecPerPoint(4) / DT); i++) { g.Tick(DT); g.Events.Clear(); }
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
        public void HieuUngYeuQuyetApVaoChieu()
        {
            // Độ phủ: số hiệu ứng có cơ chế trong lõi trên tổng số
            int live = 0, all = 0, full = 0;
            foreach (var j in Jx2Books.JUES) { var (l, n) = Game.JueCover(j); live += l; all += n; if (l == n && n > 0) full++; }
            TestContext.WriteLine($"Hiệu ứng có tác dụng: {live}/{all}; yếu quyết đủ tác dụng: {full}/{Jx2Books.JUES.Count}");
            Assert.Greater(live, all * 0.6);

            var g = Test("vodang", "daogia"); var c = g.C;
            var b = g.GainBook(17); g.BookEquip(b.Id); b.Pg = 4; for (int i = 0; i < 4; i++) b.S[i] = 50;
            var cd0 = Skills.At(Skills.SKILL["jx133"], g.SkillLv("jx133")).Cd; var cast0 = Skills.At(Skills.SKILL["jx127"], g.SkillLv("jx127")).Cast;
            var co0 = Skills.At(Skills.SKILL["jx139"], g.SkillLv("jx139")).Coef;
            foreach (var id in new double[] { 96, 90, 91, 102 }) { g.GainJue(id); Assert.IsTrue(g.JueInsert(id), g.JueWhy(id)); }
            // Thái Thanh Kiếm quyết: rút ngắn giãn cách 90 khung × 50% = 45 khung = 2,5 giây
            Assert.AreEqual(Math.Max(Math.Min(cd0, 0.5), cd0 - 2.5), g.SkillAt("jx133").Cd, 1e-9);
            // Lưu Quang Kiếm quyết: tốc độ thi triển +25% × 50% = 12%
            Assert.AreEqual(cast0 / 1.12, g.SkillAt("jx127").Cast, 1e-9);
            // Chính Lưỡng kiếm quyết: hỗ trợ công kích 500 × 50% = 250 điểm, quy ra 250 / DMG_REF hệ số
            Assert.AreEqual(co0 + 250 / Game.DMG_REF, g.SkillAt("jx139").Coef, 1e-9);
            Assert.AreEqual(Skills.At(Skills.SKILL["jx126"], g.SkillLv("jx126")).Cd, g.SkillAt("jx126").Cd, "chiêu không có yếu quyết giữ nguyên");
            // Vị Ương Kiếm quyết: đánh trúng thì địch chậm 40% × 50% = 20% trong 2 giây
            var m = g.Mobs.Find(x => x.Def.Id == "honhan"); g.Player.X = m.X - 1; g.Player.Y = m.Y; m.Buffs.Clear();
            g.Attack(m.Id, "jx128", false);
            for (int i = 0; i < 80 && !m.Buffs.Exists(x => x.Id.Contains("jue91")); i++) { g.Tick(DT); g.Events.Clear(); }
            var sl = m.Buffs.Find(x => x.Id.Contains("jue91")); Assert.IsNotNull(sl, "Vị Ương Kiếm Pháp trúng phải làm chậm");
            Assert.AreEqual(0.2, sl.Slow.Value, 1e-9); Assert.AreEqual(2, sl.Dur, 1e-9);
            // Dòng đồ Hỗ trợ mật tịch cộng vào dòng hỗ trợ
            Assert.AreEqual(50 + g.Player.St.BookAdd, g.JueS(2), 1e-9);
            // Cất sách thì mất hết tác dụng
            g.BookOff(); Assert.AreEqual(cd0, g.SkillAt("jx133").Cd, 1e-9);
        }

        [Test]
        public void YeuQuyetKhucDanTangPhamViTheoOJx2()
        {
            // Ô Dạ Đề quyết (69, chủ dự án 26/12/2026 "sửa tầm yếu quyết theo JX2"): "phạm vi hiệu quả đàn cầm tăng 13* ô". Ô là ô của engine
            // (32 điểm bản đồ), phạm vi là cạnh vùng vuông, nên bán kính thêm trunc(13 × dòng hỗ trợ / 100) × 32 / 2 điểm, quy ra ô của game 60 điểm
            Assert.AreEqual(32.0 / 2 / 60, Game.RANGE_JX, 1e-12);
            var g = Test("ngami", "jx9");
            double r0 = Skills.At(Skills.SKILL["jx100"], g.SkillLv("jx100")).Radius, m0 = Skills.At(Skills.SKILL["jx101"], g.SkillLv("jx101")).Radius;
            Assert.AreEqual(4, r0, 1e-9, "khúc đàn rộng 4 ô khi chưa có yếu quyết");
            var b = g.GainBook(11); g.BookEquip(b.Id); b.Pg = 4; for (int i = 0; i < 4; i++) b.S[i] = 100;
            g.GainJue(69); Assert.IsTrue(g.JueInsert(69), g.JueWhy(69));
            double v = Math.Truncate(13 * g.JueS(Jx2Books.Jue(69).Type) / 100);
            Assert.AreEqual(r0 + v * 32 / 2.0 / 60, g.SkillAt("jx100").Radius, 1e-9);
            Assert.GreaterOrEqual(g.SkillAt("jx100").Radius, 7.4, "dòng hỗ trợ 100: khúc rộng 4 + 3,47 ô");
            Assert.AreEqual(m0, g.SkillAt("jx101").Radius, 1e-9, "yếu quyết của Ô Dạ Đề không đổi khúc khác");
        }

        /// <summary>Game ngoài chế độ thử võ công, đã vào nhánh, cấp 60</summary>
        static Game Real(string sect, string branch)
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); c.Sect = sect; c.Branch = branch; c.Lvl = 60;
            var g = new Game(c, 5); g.Events.Clear(); return g;
        }

        [Test]
        public void ChieuMatTichTheoThanh()
        {
            var vh = Skills.SKILL["jx409"]; Assert.IsNotNull(vh, "Vô Hình Kiếm sinh từ JX2"); Assert.IsTrue(vh.Book); Assert.AreEqual("daogia", vh.Branch);
            Assert.AreEqual(17, Game.BookOfSkill("jx409").Id);
            var g = Real("vodang", "daogia"); var c = g.C;
            Assert.AreEqual("book", g.LearnWhy("jx409"), "chiêu mật tịch không học ở sư phụ");
            var b = g.GainBook(17); g.BookEquip(b.Id);
            Assert.AreEqual(0, c.Skills["jx409"], "chưa lĩnh hội thành nào thì chưa có chiêu");
            b.Thanh = 3; g.Refresh(); Assert.AreEqual(3, c.Skills["jx409"]);
            b.Thanh = 15; g.Refresh(); Assert.AreEqual(Skills.MaxLv(vh), c.Skills["jx409"], "kẹp ở cấp tối đa của chiêu");
            g.BookOff(); Assert.AreEqual(0, c.Skills["jx409"], "cất sách là mất chiêu");
            // Lên cấp lớn mà lĩnh hội thêm thành thì chiêu lên theo
            g.BookEquip(b.Id); b.Thanh = 0; g.Refresh(); b.Lvl = 9; b.Pts = 0; b.Q = 9; c.TuVi = 5000; c.SamDai = Jx2Books.SAM_SEC;
            Assert.IsTrue(g.Meditate(true), g.MeditateWhy());
            for (int i = 0; i < 1001 * Jx2Books.SecPerPoint(4) / DT && b.Lvl < 10; i++) { g.Tick(DT); g.Events.Clear(); }
            Assert.AreEqual(10, b.Lvl); Assert.AreEqual(1, b.Thanh, "phẩm chất 9 thì cấp lớn chắc lên thành"); Assert.AreEqual(1, c.Skills["jx409"]);
        }

        [Test]
        public void BayMatTichDuongMonDatXa5O()
        {
            var tl = Skills.SKILL["jx404"]; Assert.IsTrue(tl.Trap && tl.Book); Assert.AreEqual(Skills.TRAP_BOOK, Skills.TrapReach(tl));
            var g = Real("duongmon", "jx6"); var c = g.C; var p = g.Player;
            var b = g.GainBook(7); b.Thanh = 1; g.BookEquip(b.Id); Assert.AreEqual(1, c.Skills["jx404"]);
            // Điểm trống cách 4 ô: đặt ngay, không chạy
            double x = 0, y = 0; bool ok = false;
            for (int k = 0; k < 16 && !ok; k++) { double a = k * Math.PI / 8; x = p.X + Math.Cos(a) * 4; y = p.Y + Math.Sin(a) * 4; ok = !PathFind.Blocked(g.Map, x, y); }
            Assert.IsTrue(ok);
            double px = p.X, py = p.Y;
            Assert.AreEqual("ok", g.CastAt("jx404", x, y)); Assert.IsNull(g.TrapGoing, "trong 5 ô thì không phải chạy");
            for (int i = 0; i < 60 && g.TrapsOf("jx404") == 0; i++) { g.Tick(DT); g.Events.Clear(); }
            var z = g.Zones.Find(q => q.Trap && q.Skill.Id == "jx404"); Assert.IsNotNull(z);
            Assert.Less(Math.Sqrt((z.X - x) * (z.X - x) + (z.Y - y) * (z.Y - y)), 1e-6); Assert.AreEqual(px, p.X, 1e-9); Assert.AreEqual(py, p.Y, 1e-9);
        }

        /// <summary>Mang cuốn n đủ 10 thành rồi tung chiêu mật tịch id (đứng yên, đủ nội lực)</summary>
        static Game BookCast(string sect, string branch, double n, string id)
        {
            var g = Real(sect, branch); var b = g.GainBook(n); b.Thanh = 10; g.BookEquip(b.Id);
            Assert.AreEqual(10, g.C.Skills[id], id); g.Player.Mp = g.Player.St.MpMax;
            Assert.AreEqual("ok", g.Cast(id), id);
            for (int i = 0; i < 60 && !g.Player.Buffs.Exists(x => x.Id == id); i++) { g.Tick(DT); g.Events.Clear(); }
            Assert.IsTrue(g.Player.Buffs.Exists(x => x.Id == id), id + " phải gắn tăng sức");
            return g;
        }
        /// <summary>Thử võ công (có hình nhân gỗ), chiêu mật tịch id đặt cấp 10 bằng tay rồi tung</summary>
        static Game TestCast(string sect, string branch, string id)
        {
            var g = Test(sect, branch); g.C.Skills[id] = 10; g.Refresh();
            Assert.AreEqual("ok", g.Cast(id), id);
            for (int i = 0; i < 60 && !g.Player.Buffs.Exists(x => x.Id == id); i++) { g.Tick(DT); g.Events.Clear(); }
            Assert.IsTrue(g.Player.Buffs.Exists(x => x.Id == id), id);
            return g;
        }
        static void MobHits(Game g, Actor m) =>
            typeof(Game).GetMethod("Hit", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).Invoke(g, new object[] { m, g.Player, 0.01, null });

        [Test]
        public void BonChieuMatTichQuyDoiTheoDuyet()
        {
            // Hồi Phong Liệt Diệm: tốc ra đòn +20%, 14 giây ở cấp 10
            var g = BookCast("minhgiao", "jx25", 182, "jx1202"); var bf = g.Player.Buffs.Find(x => x.Id == "jx1202");
            Assert.AreEqual(0.2, bf.Haste.Value, 1e-9); Assert.AreEqual(14, bf.Dur, 1e-9);
            // Phụ Kỳ Lệnh: cờ 3 phút, máu dưới 25% thì phòng thủ ngoại +50%, nội +35%
            g = BookCast("minhgiao", "jx26", 184, "jx1203"); bf = g.Player.Buffs.Find(x => x.Id == "jx1203");
            Assert.AreEqual(180, bf.Dur, 1e-9); Assert.AreEqual(0.25, bf.LowHp.Value, 1e-9);
            var low = typeof(Game).GetMethod("LowHpDef", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
            var p = g.Player; Assert.AreEqual(0.0, (double)low.Invoke(null, new object[] { p, "ngoai" }), 1e-9, "máu đầy thì chưa tăng");
            p.Hp = p.St.HpMax * 0.2;
            Assert.AreEqual(0.5, (double)low.Invoke(null, new object[] { p, "ngoai" }), 1e-9); Assert.AreEqual(0.35, (double)low.Invoke(null, new object[] { p, "noi" }), 1e-9);
            // Túy Mộng Ngâm: cấp 10 ai đánh trúng cũng ngủ 5 giây (chủ dự án chốt 24/12/2026; Thử võ công có hình nhân gỗ để đánh thử)
            g = TestCast("thuyyen", "jx29", "jx1194");
            var m = g.Mobs.Find(x => x.Hp > 0 && x.Def?.Boss != true); Assert.IsNotNull(m);
            MobHits(g, m); var ng = m.Buffs.Find(x => x.Id.StartsWith("hurt:jx1194")); Assert.IsNotNull(ng, "kẻ đánh phải ngủ");
            Assert.IsTrue(ng.Stun == true && ng.Sleep == true); Assert.AreEqual(5, ng.Dur, 1e-9);
            // Phồn Hoa Mậu: kẻ đánh trúng chậm 30% cộng 0,06% mỗi điểm Linh hoạt (trần 80%), giảm công, phòng 10% trong 3 giây
            g = TestCast("thuyyen", "jx30", "jx1253");
            m = g.Mobs.Find(x => x.Hp > 0 && x.Def?.Boss != true); MobHits(g, m);
            var ch = m.Buffs.Find(x => x.Id.StartsWith("hurt:jx1253")); Assert.IsNotNull(ch);
            double lh = g.Player.St.Pts[System.Array.IndexOf(Attrs.ATTR_IDS, "cambien")];
            Assert.AreEqual(System.Math.Min(0.8, 0.3 + 0.0006 * lh), ch.Slow.Value, 1e-9); Assert.AreEqual(-0.1, ch.AtkP.Value, 1e-9); Assert.AreEqual(-0.1, ch.DefP.Value, 1e-9); Assert.AreEqual(3, ch.Dur, 1e-9);
        }

        /// <summary>Đặt đồng hồ game vào giờ h (GMT+7) của ngày hiện tại</summary>
        static void SetHour(Game g, double h)
        {
            double day = Economy.DayOf(g.C.Epoch); g.C.Epoch = day * 86400e3 - Economy.TZ_OFFSET_H * 3600e3 + h * 3600e3;
            Assert.AreEqual(h, g.HourNow, 1e-6);
        }

        [Test]
        public void LenhBaiSuMonTheoDiemCongHien()
        {
            var add = typeof(Game).GetMethod("GainSumon", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var g = Real("vodang", "daogia");
            add.Invoke(g, new object[] { 30.0 }); Assert.AreEqual(0, g.CardHave());
            add.Invoke(g, new object[] { 95.0 }); Assert.AreEqual(2, g.CardHave(), "125 điểm là 2 tấm, dư 25");
            add.Invoke(g, new object[] { 25.0 }); Assert.AreEqual(3, g.CardHave());
            Assert.AreEqual(3, g.C.Mats["lenh_bai_vodang"]); Assert.AreEqual("Võ Đang lệnh bài", ItemLooks.Goods("lenh_bai_vodang").Name);
            var k = Real("conlon", "jx23"); add.Invoke(k, new object[] { 200.0 }); Assert.AreEqual(0, k.CardHave(), "Côn Lôn không có lệnh bài");
        }

        [Test]
        public void HanhCuocThuongNhanDoiYeuQuyet()
        {
            var g = Real("vodang", "daogia"); var c = g.C; c.Lvl = 50; c.Money = 1e9;
            c.Mats["lenh_bai_vodang"] = 60;
            Assert.IsNotNull(g.HanhCuocWhy(1), "Tuyền Châu không có Hành Cước Thương Nhân buôn bán");
            // Chủ dự án chốt 29/12/2026: buôn bán cả ngày (JX2 chỉ từ 18 giờ)
            g.Enter("jx200"); SetHour(g, 0.5); Assert.AreEqual(0, HanhCuoc.HOUR); Assert.IsNull(g.HanhCuocWhy(1), "nửa đêm vẫn đổi được");
            SetHour(g, 10); Assert.IsNull(g.HanhCuocWhy(5), g.HanhCuocWhy(5));
            double m0 = c.Money; var got = g.HanhCuocTrade(5);
            Assert.AreEqual(5, got.Count); Assert.AreEqual(50, c.Mats["lenh_bai_vodang"]); Assert.AreEqual(m0 - 5 * HanhCuoc.COST, c.Money, 1e-6);
            foreach (var id in got) Assert.IsTrue(Jx2Books.Jue(id).Cls == "pho" || Jx2Books.Jue(id).Cls == "hiem");
            Assert.AreEqual(double.PositiveInfinity, g.HanhCuocLeft, "không giới hạn số lần đổi (30/12/2026)");
            // Nộp 5 yếu quyết bất kỳ lấy 1 cuốn Võ Đang Đạo Gia
            var give = g.HanhCuocPick(); Assert.AreEqual(5, give.Count);
            int r = g.HanhCuocSwap(14, give); Assert.Greater(r, 0); Assert.AreEqual(14, Jx2Books.Jue(r).Route);
            // Chủ dự án 30/12/2026 bỏ giới hạn 20 lần mỗi ngày (JX2): đổi quá 20 lần trong ngày vẫn được
            Assert.AreEqual(0, HanhCuoc.DAILY);
            c.Mats["lenh_bai_vodang"] = 100;
            for (int i = 0; i < 4; i++) Assert.AreEqual(10, g.HanhCuocTrade(10).Count, "lần đổi thứ " + (6 + i * 10) + " trở đi trong ngày");
            Assert.IsNull(g.HanhCuocWhy(10));
            // Vừa ra cuốn hiếm thì chưa có lại cơ hội hiếm: 2000 lần đổi không ra cuốn hiếm nào
            c.Mats[HanhCuoc.K_RARE_DAY] = Economy.DayOf(c.Epoch); c.Mats[HanhCuoc.K_RARE_N] = 0;
            var roll = typeof(Game).GetMethod("HanhCuocRoll", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var com = Jx2Books.JUES.FindAll(x => x.Cls == "pho"); var rare = Jx2Books.JUES.FindAll(x => x.Cls == "hiem");
            for (int i = 0; i < 2000; i++) Assert.AreEqual("pho", ((JueDef)roll.Invoke(g, new object[] { com, rare, -1, -1 })).Cls);
        }

        [Test]
        public void QuayYeuQuyetHePhaiMoi()
        {
            var g = Real("minhgiao", "jx25"); var c = g.C; c.Money = 1e9;
            Assert.AreEqual(36, Game.YqShopWares("jx152_yq").Count, "Phương Thất Phật bán 36 yếu quyết Minh Giáo");
            Assert.AreEqual(25, Game.YqShopWares("jx509_yq").Count); Assert.AreEqual(22, Game.YqShopWares("jx404_yq").Count); Assert.AreEqual(10, Game.YqShopWares("jx305_yq").Count);
            Assert.AreEqual("jx152_yq", Game.YqShopIn("jx152"));
            Assert.AreEqual("jx305_yq", Game.YqShopIn("jx300"), "Đường Thiên Hải đứng ở Thành Đô"); Assert.AreEqual("jx404_yq", Game.YqShopIn("jx400"), "Hà Hài đứng ở Đại Lý");
            int id = Game.YqShopWares("jx152_yq")[0].Id;
            Assert.IsNotNull(g.YqBuyWhy(id), "phải đứng ở map phái Minh Giáo");
            g.Enter("jx152"); Assert.IsNull(g.YqBuyWhy(id));
            Assert.IsTrue(g.YqBuy(id)); Assert.AreEqual(1, g.JueHave(id)); Assert.AreEqual(1e9 - HanhCuoc.SHOP_PRICE, c.Money, 1e-6);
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
