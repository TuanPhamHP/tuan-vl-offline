// Bỏ qua phòng ngự đối phương x% (chủ dự án chốt 29/12/2026): mỗi đòn có x xác suất bỏ qua hoàn toàn điểm phòng và tỉ lệ phòng của mục tiêu
// (trước nhân điểm phòng với 1 − x ở mọi đòn), chiêu có Pen từ 1 luôn bỏ qua, miễn dịch phá phòng của mục tiêu gieo trước.
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class BoQuaPhongNguTests
    {
        static readonly MethodInfo HIT = typeof(Game).GetMethod("Hit", BindingFlags.NonPublic | BindingFlags.Instance);

        /// <summary>
        /// Người chơi (Võ Đang Đạo Gia, thử võ công) đánh n đòn vào một hình nhân có tỉ lệ phòng rate (cả ngoại lẫn nội), điểm phòng pts, không né,
        /// không chí mạng; bỏ qua phòng ngự pen của người chơi, miễn dịch phá phòng ign của hình nhân. Trả sát thương từng đòn
        /// </summary>
        static List<double> Danh(double pen, double rate, double pts, int n, SkillDef sd = null, double ign = 0, double seed = 5)
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, seed);
            g.StartTest("vodang", "daogia"); g.Events.Clear();
            var p = g.Player; var m = g.Mobs.Where(x => x.Kind == "mob" && x.Hp > 0).OrderBy(x => (x.X - p.X) * (x.X - p.X) + (x.Y - p.Y) * (x.Y - p.Y)).First();
            m.St.DodgeR = 0; m.St.PdefP = rate; m.St.MdefP = rate; m.St.Pdef = pts; m.St.Mdef = pts; m.St.HalfDmg = 0; m.St.IgnIgnDef = ign;
            m.St.HpMax = 1e12; m.Hp = 1e12; m.Lvl = p.Lvl;
            p.St.Pen = pen; p.St.Crit = 0;
            var r = new List<double>();
            for (int i = 0; i < n; i++) { double h0 = m.Hp; HIT.Invoke(g, new object[] { p, m, 1.0, sd }); r.Add(h0 - m.Hp); g.Events.Clear(); }
            return r;
        }

        [Test]
        public void TramPhanTramThiBoQuaHetPhongNgu()
        {
            // Không phòng (mốc), có phòng 90% tỉ lệ cộng điểm: x = 0 chỉ còn khoảng một phần mười; x = 100% (kẹp 80%) và chiêu Pen 1 như không phòng
            double full = Danh(0, 0, 0, 200).Average();
            var x0 = Danh(0, 0.9, 50, 200); var x1 = Danh(1, 0.9, 50, 400);
            Assert.Less(x0.Max(), full * 0.2, "x = 0 mà có đòn bỏ qua phòng ngự");
            // Trần xác suất 80%: khoảng 80% số đòn bỏ qua hết phòng, mỗi đòn bỏ qua bằng đòn đánh vào mục tiêu không phòng
            int ign1 = x1.Count(d => d > full * 0.5);
            Assert.That(ign1, Is.InRange(400 * 0.8 - 40, 400 * 0.8 + 40), "x ≥ 80% thì khoảng 80% số đòn bỏ qua (trần PEN_MAX)");
            Assert.AreEqual(full, x1.Where(d => d > full * 0.5).Average(), full * 0.1, "đòn bỏ qua phải bỏ cả điểm lẫn tỉ lệ phòng");
            // Chiêu có Pen từ 1 (Thiếu Âm Quyết) luôn bỏ qua dù người đánh không có dòng bỏ qua phòng ngự
            var sd = Skills.SKILL["jx154"]; Assert.GreaterOrEqual(sd.Pen ?? 0, 1);
            double full154 = Danh(0, 0, 0, 60, sd).Average();
            var s1 = Danh(0, 0.9, 50, 60, sd);
            Assert.Greater(s1.Min(), full154 * 0.5, "chiêu Pen 1 phải luôn bỏ qua phòng ngự");
            // Miễn dịch phá phòng 100% của mục tiêu: không đòn nào bỏ qua
            Assert.Less(Danh(1, 0.9, 50, 200, null, 1).Max(), full * 0.2, "miễn dịch phá phòng gieo trước, trúng thì không bỏ qua");
        }

        [Test]
        public void KhongCoThiNhuCu()
        {
            // x = 0: đòn vào mục tiêu có phòng giảm theo công thức phòng như trước (không có đòn nào vượt nửa đòn không phòng)
            double full = Danh(0, 0, 0, 200).Average();
            var x0 = Danh(0, 0.5, 0, 200);
            Assert.AreEqual(full * 0.5, x0.Average(), full * 0.08, "tỉ lệ phòng 50% thì còn nửa sát thương");
            Assert.Less(x0.Max(), full * 0.75);
        }

        [Test]
        public void NamMuoiPhanTramThiKhoangNuaSoDon()
        {
            double full = Danh(0, 0, 0, 200).Average();
            var x = Danh(0.5, 0.9, 50, 600);
            int ign = x.Count(d => d > full * 0.5);
            // Nhị thức 600 lần, p = 0,5: độ lệch chuẩn khoảng 12, cho ±5 độ lệch (hạt giống cố định nên số không đổi giữa các lần chạy)
            Assert.That(ign, Is.InRange(240, 360), "x = 50% thì khoảng nửa số đòn bỏ qua hết phòng ngự");
            Assert.IsTrue(x.All(d => d > full * 0.5 || d < full * 0.2), "đòn không bỏ qua thì chịu đủ phòng, không có mức giữa");
        }
    }
}
