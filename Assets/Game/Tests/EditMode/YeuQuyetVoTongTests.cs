// Yếu quyết Võ Tông chủ dự án chỉnh (02/01/2027; Game.JueOwn, Jx2Books.JUE_OVER, SUB_BEAT): Thất Bảo Chiếu quyết cộng ô tụ khí tối đa 4* ô
// (trước đây không có tác dụng); Vô ảnh quyết cho Vô ảnh Cước đánh cả vòng tròn quanh người thi triển bán kính 7* ô, tăng công cước cuối 220%*,
// hai cước trước 140%* và 90%* vào K của ba nhịp cuối (trước là tăng sức 3 khung lúc ra chiêu, hết trước khi trúng đòn)
using System;
using System.Linq;
using System.Reflection;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class YeuQuyetVoTongTests
    {
        const double DT = 0.05;
        const BindingFlags NP = BindingFlags.NonPublic | BindingFlags.Instance;

        [SetUp]
        public void Nap()
        {
            if (!Jx2Books.LoadDefault()) Assert.Ignore("chưa có Jx2Data/books.tsv, jue.tsv (chạy Tools/Jx2Gen/gen_books.py)");
        }

        /// <summary>Thử võ công Võ Tông (mọi chiêu tối đa), mang Tiềm Long Mật tịch bốn dòng hỗ trợ 100, khảm các yếu quyết ids</summary>
        static Game VoTong(params double[] ids)
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 5);
            g.StartTest("thieulam", "votong"); g.Events.Clear();
            var b = g.GainBook(3); Assert.IsTrue(g.BookEquip(b.Id)); b.Pg = 4; for (int i = 0; i < 4; i++) b.S[i] = 100;
            foreach (var id in ids) { g.GainJue(id); Assert.IsTrue(g.JueInsert(id), g.JueWhy(id)); }
            g.Refresh(); return g;
        }

        [Test]
        public void ThatBaoChieuQuyetCongOTuKhi()
        {
            var g0 = VoTong(); double qi0 = g0.QiMax; Assert.Greater(qi0, 0, "Võ Tông dùng tụ khí");
            var g = VoTong(11); double s = g.JueS(3);
            Assert.AreEqual(Math.Min(Skills.QI_CAP, qi0 + Math.Truncate(4 * s / 100)), g.QiMax, 1e-9, "tụ khí tối đa +4* ô");
            Assert.AreEqual(Game.JueCover(Jx2Books.Jue(11)).all, Game.JueCover(Jx2Books.Jue(11)).live, "mọi hiệu ứng của Thất Bảo Chiếu quyết có tác dụng");
        }

        [Test]
        public void ViDaQuyetKeoDaiCuaSoNoi()
        {
            // Vi Đà quyết (15): "kéo dài thời gian trong 15* giây" cộng vào cửa sổ nối sau Vi Đà Quyền (chủ dự án báo 02/01/2027 không có tác dụng)
            var g0 = VoTong(); double link0 = g0.SkillAt("jx38").Link ?? 0; Assert.Greater(link0, 0);
            var g = VoTong(15); double s = g.JueS(2);
            Assert.AreEqual(link0 + Math.Truncate(15 * s / 100), g.SkillAt("jx38").Link ?? 0, 1e-9, "cửa sổ nối +15* giây");
            Assert.AreEqual(Game.JueCover(Jx2Books.Jue(15)).all, Game.JueCover(Jx2Books.Jue(15)).live, "mọi hiệu ứng của Vi Đà quyết có tác dụng");
            // Tung Vi Đà Quyền sau La Hán Quyền: cửa sổ nối mở đúng độ dài mới, quá cửa sổ cũ vẫn nối được Vô ảnh Cước
            var p = g.Player; g.Mobs.Clear(); g.TestQi("jx35"); g.Events.Clear();
            Assert.AreEqual("ok", g.CastAt("jx38", p.X + 1, p.Y));
            Assert.AreEqual(g.SkillAt("jx38").Link ?? 0, g.ChainWin, 1e-9);
            for (int i = 0; i < (link0 + 3) / DT; i++) { g.Tick(DT); g.Events.Clear(); }
            Assert.IsTrue(g.ChainOpen(g.SkillAt("jx42")), "quá cửa sổ gốc vẫn nối được Vô ảnh Cước");
        }

        [Test]
        public void LongTraoThuDoiDonThuongKhiCoThatBao()
        {
            // Tăng sức Thất Bảo Chiếu Pháp luôn bật đổi đòn thường thành Thất Bảo Quyền Pháp; bật Long Trảo Thủ thì đòn thường thành Long Trảo Thủ
            // đánh rất nhanh (chủ dự án báo 02/01/2027 không thấy đổi: trước lấy tăng sức đứng đầu danh sách)
            var g = VoTong(); var p = g.Player; g.Mobs.Clear();
            Assert.IsTrue(g.Gather(), "vận tụ khí");
            for (int i = 0; i < 200 && !p.Buffs.Exists(b => b.Id == "jx34"); i++) { g.Tick(DT); g.Events.Clear(); }
            Assert.IsTrue(p.Buffs.Exists(b => b.Id == "jx34" && b.Basic == "jx175"), "có tăng sức Thất Bảo");
            Assert.AreEqual("jx175", g.SkillAt(g.BasicId).Id, "đòn thường thành Thất Bảo Quyền Pháp");
            g.Stop(); for (int i = 0; i < 100 && p.State == "cast"; i++) { g.Tick(DT); g.Events.Clear(); }
            g.Use("jx43");
            for (int i = 0; i < 100 && !p.Buffs.Exists(b => b.Id == "jx43"); i++) { g.Tick(DT); g.Events.Clear(); }
            Assert.IsTrue(p.Buffs.Exists(b => b.Id == "jx34"), "Thất Bảo vẫn còn");
            var sd = g.SkillAt(g.BasicId); Assert.AreEqual("jx192", sd.Id, "đòn thường thành Long Trảo Thủ");
            Assert.Less(sd.Cast, 0.3, "Long Trảo Thủ ra đòn rất nhanh");
        }

        [Test]
        public void LongTraoThuHoi45Giay() => Assert.AreEqual(45, Skills.At(Skills.SKILL["jx43"], 7).Cd, 1e-9, "chủ dự án 02/01/2027: 60 → 45 giây");

        [Test]
        public void VoAnhQuyetVongTronVaBaCuocCuoi()
        {
            var g0 = VoTong(); var sd0 = g0.SkillAt("jx42");
            var g = VoTong(19); var sd = g.SkillAt("jx42"); double s = g.JueS(2);
            Assert.AreEqual(360, sd.Arc ?? 0, "đánh cả vòng tròn");
            Assert.AreEqual(Math.Max(sd0.Radius + 0.7, Math.Truncate(700 * s / 100) / 100), sd.Radius, 1e-9, "bán kính 7* ô");
            Assert.GreaterOrEqual(sd.Radius, 7 - 1e-9, "dòng hỗ trợ 100% thì bán kính ít nhất 7 ô");
            int n = sd.Beats.Length; double K(double v) => 1 + Math.Truncate(v * s / 100) / 100;
            Assert.AreEqual(sd0.Beats[n - 1].K * K(220), sd.Beats[n - 1].K, 1e-9, "cước cuối +220%*");
            Assert.AreEqual(sd0.Beats[n - 2].K * K(140), sd.Beats[n - 2].K, 1e-9, "cước trước đó +140%*");
            Assert.AreEqual(sd0.Beats[n - 3].K * K(90), sd.Beats[n - 3].K, 1e-9, "cước trước nữa +90%*");
            Assert.AreEqual(sd0.Beats[n - 4].K, sd.Beats[n - 4].K, 1e-9, "các nhịp khác giữ nguyên");
            Assert.AreEqual(sd0.Coef, sd.Coef, 1e-9, "không nhân hệ số cả chiêu");
            Assert.AreEqual(1.0, sd0.Beats[n - 1].K / Skills.At(Skills.SKILL["jx42"], g0.SkillLv("jx42")).Beats[n - 1].K, 1e-9, "không khảm thì như chiêu gốc");

            // Tung về phía trước: con đứng sau lưng cách 4 ô cũng trúng, không còn tăng sức 3 khung của yếu quyết lúc ra chiêu
            var p = g.Player; p.Dir = 0;
            g.Mobs.Clear();
            var at = PathFind.NearestFree(g.Map, new Pt(p.X - 4, p.Y)) ?? new Pt(p.X - 4, p.Y);
            var back = (Actor)typeof(Game).GetMethod("MkMob", NP).Invoke(g, new object[] { World.MOBS["honhan"], g.C.Lvl, at.X, at.Y, false, true });
            Assert.Greater(Math.Sqrt((back.X - p.X) * (back.X - p.X) + (back.Y - p.Y) * (back.Y - p.Y)), 2, "con sau lưng ở xa hơn vùng trước mặt cũ (bán kính 1,2 + 0,7)");
            g.TestQi("jx38"); g.Events.Clear();
            Assert.AreEqual("ok", g.CastAt("jx42", p.X + 1, p.Y));
            Assert.IsFalse(p.Buffs.Exists(x => x.Id != null && x.Id.Contains("jue19")), "không còn tăng sức của Vô ảnh quyết lúc ra chiêu");
            bool hit = false;
            for (int i = 0; i < 60 && !hit; i++)
            {
                g.Tick(DT);
                hit = g.Events.OfType<DmgEvent>().Any(e => !e.ToPlayer && Math.Abs(e.X - back.X) < 0.01 && Math.Abs(e.Y - back.Y) < 0.01);
                g.Events.Clear();
            }
            Assert.IsTrue(hit, "con đứng sau lưng trong vòng tròn phải trúng đòn");
        }
    }
}
