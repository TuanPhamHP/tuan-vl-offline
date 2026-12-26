// Mật tịch đầy đủ theo JX2 (docs/thiet-ke/mat-tich-day-du.md), vòng M1 và M2: chiêu của mọi bậc sách (trung cấp, Chân Quyển, cao cấp,
// siêu cấp, Bí Điển, phổ thông cao, Ngũ Hành) sinh từ Tools/Jx2Gen/gen_skills.py; mang cuốn có từ 1 thành thì có đúng các chiêu của cuốn,
// cấp bằng số thành; tâm pháp cộng tiềm năng, Phá Địch, Vô Cụ, sinh lực điểm vào Chars.CalcStats.
using System;
using System.Linq;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class MatTichTests
    {
        [SetUp]
        public void Nap()
        {
            if (!Jx2Books.LoadDefault()) Assert.Ignore("chưa có Jx2Data/books.tsv, jue.tsv (chạy Tools/Jx2Gen/gen_books.py)");
        }

        /// <summary>Game ngoài chế độ thử võ công, đã vào nhánh, cấp 90 (đủ mang Bí Điển)</summary>
        static Game Real(string sect, string branch)
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); c.Sect = sect; c.Branch = branch; c.Lvl = 90;
            var g = new Game(c, 5); g.Events.Clear(); return g;
        }

        static int Idx(string k) => Array.IndexOf(Attrs.ATTR_IDS, k);

        [Test]
        public void KhongTrungIdChieu()
        {
            var dup = Skills.SKILLS.GroupBy(s => s.Id).Where(x => x.Count() > 1).Select(x => x.Key).ToList();
            Assert.IsEmpty(dup, "trùng id: " + string.Join(", ", dup));
        }

        [Test]
        public void MoiCuonTrongPhamViCoChieu()
        {
            // Phổ thông cao (60–66), Ngũ Hành, Bách Thảo, Tứ Linh, sư môn sơ cấp tới Bí Điển: mọi chiêu cuốn dạy đều có SkillDef mật tịch
            int n = 0;
            foreach (var d in Jx2Books.BOOKS)
            {
                bool pho = d.Grp == "pho" && d.Id >= 60 && d.Id <= 66;
                if (!pho && Array.IndexOf(new[] { "khac", "so", "trung", "chan", "cao", "sieu", "bidien" }, d.Grp) < 0) continue;
                foreach (var x in d.Skills)
                {
                    var sk = Skills.SKILL["jx" + x]; Assert.IsNotNull(sk, d.Name + ": thiếu chiêu jx" + x); Assert.IsTrue(sk.Book, "jx" + x);
                    Assert.AreEqual(10, Skills.MaxLv(sk), "jx" + x + " tối đa 10 thành");
                    if (d.Branch == null) Assert.IsNull(sk.Branch, "chiêu chung route 0 không thuộc hệ phái nào: jx" + x);
                    else Assert.AreEqual(d.Branch, sk.Branch, "jx" + x);
                    if (sk.Kind != "passive") Assert.IsFalse(string.IsNullOrEmpty(sk.Fx), "chiêu chủ động có hiệu ứng: jx" + x);
                    n++;
                }
            }
            Assert.Greater(n, 280, "đủ chiêu của mọi cuốn trong phạm vi");
        }

        /// <summary>Mang cuốn n: chưa có thành thì chưa có chiêu, 3 thành thì cấp 3, quá 10 thành kẹp 10; cất sách là mất cả hai chiêu</summary>
        static void MangCuon(string sect, string branch, double n, params int[] ids)
        {
            var g = Real(sect, branch); var c = g.C; var d = Jx2Books.Book(n);
            CollectionAssert.AreEquivalent(ids, d.Skills, d.Name + ": chiêu của cuốn");
            var b = g.GainBook(n); Assert.IsTrue(g.BookEquip(b.Id), g.BookWhy(b));
            foreach (var x in ids) Assert.AreEqual(0, c.Skills["jx" + x], d.Name + ": 0 thành chưa có chiêu");
            b.Thanh = 3; g.Refresh();
            foreach (var x in ids) Assert.AreEqual(3, c.Skills["jx" + x], d.Name + ": cấp bằng số thành");
            b.Thanh = 12; g.Refresh();
            foreach (var x in ids) Assert.AreEqual(10, c.Skills["jx" + x], d.Name + ": kẹp 10");
            // chỉ có chiêu của cuốn đang mang, không chiêu mật tịch nào khác
            foreach (var k in c.Skills.Keys()) if (c.Skills[k] > 0 && Skills.SKILL[k]?.Book == true) Assert.Contains(int.Parse(k.Substring(2)), ids, d.Name + ": thừa " + k);
            g.BookOff();
            foreach (var x in ids) Assert.AreEqual(0, c.Skills["jx" + x], d.Name + ": cất sách là mất chiêu");
        }

        [Test]
        public void MangTungBacRaDungChieu()
        {
            MangCuon("thieulam", "jx2", 166, 975, 977);          // trung cấp
            MangCuon("thieulam", "jx2", 204, 1426, 1427);        // Chân Quyển
            MangCuon("thieulam", "jx2", 30018, 1426, 1427);      // Chân Quyển siêu cấp, chung cặp chiêu với Chân Quyển
            MangCuon("thieulam", "jx2", 30045, 30223, 30224);    // Bí Điển
            MangCuon("ngudoc", "jx21", 179, 1015, 1016);         // trung cấp Cổ Sư
            MangCuon("ngudoc", "jx21", 65, 464);                 // Tử Hà Mật tịch, phổ thông cao: hệ phái nào cũng mang được
            MangCuon("thuyyen", "jx30", 155, 495);               // Ngũ Hành
        }

        [Test]
        public void ChieuBacTrenKeThuaChinhTaySoCap()
        {
            // Phụ Kỳ, Túy Mộng, Phồn Hoa: mô hình chung chỉ ra tiện ích, bậc trên kế thừa bảng chỉnh tay của sơ cấp nên tung được
            foreach (var id in new[] { "jx1300", "jx1458", "jx30255", "jx1305", "jx1462", "jx30259", "jx1308", "jx1464", "jx30261" })
                Assert.AreEqual("buff", Skills.SKILL[id].Kind, id);
            Assert.AreEqual(15, Skills.SKILL["jx1305"].Buff.Dur, 1e-9, "Hồng Trần Túy Mộng Ngâm duy trì 15 giây");
        }

        /// <summary>Chỉ số khi mang cuốn n ở 10 thành (cuốn null: không mang)</summary>
        static Stats With(Game g, double n, out Book b)
        {
            b = null; g.BookOff();
            if (n > 0) { b = g.GainBook(n); Assert.IsTrue(g.BookEquip(b.Id), g.BookWhy(b)); b.Thanh = 10; }
            g.Refresh(); return Chars.CalcStats(g.C);
        }

        [Test]
        public void ChanQuyenCong35MoiTiemNang()
        {
            var g = Real("thieulam", "jx2"); var s0 = With(g, 0, out _); var s1 = With(g, 204, out _);
            foreach (var k in Jx2Attrs.POT5)
            {
                Assert.AreEqual(35, s1.Pot[Idx(k)] - s0.Pot[Idx(k)], 1e-9, k);
                Assert.AreEqual(35, s1.Pts[Idx(k)] - s0.Pts[Idx(k)], 1e-9, k + " (tổng thuộc tính)");
            }
            Assert.AreEqual(0, s1.Pot[Idx("khihai")] - s0.Pot[Idx("khihai")], 1e-9, "tiềm năng ngoài năm thuộc tính JX2 không đổi");
            // điểm tự phân không đổi: tâm pháp không tính vào trần 350
            Assert.AreEqual(0, g.C.Attr["coluc"], 1e-9);
        }

        [Test]
        public void BiDienCong100VaPhaDichVoCu()
        {
            var g = Real("thieulam", "jx2"); var s0 = With(g, 0, out _); var s1 = With(g, 30045, out _);
            foreach (var k in Jx2Attrs.POT5) Assert.AreEqual(100, s1.Pot[Idx(k)] - s0.Pot[Idx(k)], 1e-9, k + ": Bí Điển thay dòng 3–35, không cộng hai lần");
            Assert.AreEqual(50, s1.PhaDich - s0.PhaDich, 1e-9); Assert.AreEqual(50, s1.VoCu - s0.VoCu, 1e-9);
            Assert.AreEqual(0, g.C.Skills["jx1427"], "không giữ tâm pháp Chân Quyển");
            // Chân Quyển siêu cấp cùng hệ phái chỉ +35
            var s2 = With(g, 30018, out _);
            foreach (var k in Jx2Attrs.POT5) Assert.AreEqual(35, s2.Pot[Idx(k)] - s0.Pot[Idx(k)], 1e-9, k);
            Assert.AreEqual(s0.PhaDich, s2.PhaDich, 1e-9);
        }

        [Test]
        public void CoSuTrungCapCongGanCotLinhHoat()
        {
            var g = Real("ngudoc", "jx21"); var s0 = With(g, 0, out _); var s1 = With(g, 179, out _);
            foreach (var k in Jx2Attrs.POT5)
                Assert.AreEqual(k == "thechat" || k == "cambien" ? 25 : 0, s1.Pot[Idx(k)] - s0.Pot[Idx(k)], 1e-9, k);
        }

        [Test]
        public void TamPhapSinhLucCongDiem()
        {
            // Tiềm Long Niết Bàn Tâm Pháp (Võ Tông, trung cấp): sinh lực +2.000 điểm ở 10 thành, cộng trước phần trăm như dòng đồ
            var sk = Skills.At(Skills.SKILL["jx980"], 10); Assert.AreEqual(2000, sk.Passive["hp"], 1e-9); Assert.IsFalse(sk.Passive.Has("hpP"));
            var g = Real("thieulam", "votong"); var s0 = With(g, 0, out _); var s1 = With(g, 167, out _);
            Assert.Greater(s1.HpMax - s0.HpMax, 1999);
        }

        [Test]
        public void TranTongVanGiu()
        {
            // Sức mạnh đã chạm trần tổng: Bí Điển không đẩy vượt trần
            var g = Real("thieulam", "jx2"); g.C.Attr["coluc"] = 5000;
            var s0 = With(g, 0, out _); var s1 = With(g, 30045, out _);
            Assert.AreEqual(s0.Pts[Idx("coluc")], s1.Pts[Idx("coluc")], 1e-9, "đã ở trần");
            Assert.LessOrEqual(s1.Pts[Idx("coluc")], 5000);
            Assert.AreEqual(100, s1.Pts[Idx("noinang")] - s0.Pts[Idx("noinang")], 1e-9, "tiềm năng chưa chạm trần vẫn cộng đủ");
        }
    }
}
