using System.Collections.Generic;
// Luật chiêu JX2 chủ dự án chỉnh ngày 22/12/2026: bẫy Đường Môn đặt quanh người (SkillDef.Trap), xung kích Dương Gia thương lao
// tới rồi ra đòn theo sau (SkillDef.Rush, Shot: đầu sói của Bôn Lang Thương), tên Dương Gia Cung không tự xuyên và bay xa gấp đôi.
using System;
using System.Linq;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class Jx2RuleTests
    {
        const double DT = 0.05;
        static void Run(Game g, double sec) { for (int i = 0; i < sec / DT; i++) { g.Tick(DT); g.Events.Clear(); } }
        static void Idle(Game g) { for (int i = 0; i < 200 && g.Player.State == "cast"; i++) { g.Tick(DT); g.Events.Clear(); } }
        static double Dist(double ax, double ay, double bx, double by) => Math.Sqrt((ax - bx) * (ax - bx) + (ay - by) * (ay - by));
        static Game Test(string sect, string branch)
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 5);
            g.StartTest(sect, branch); g.Events.Clear(); return g;
        }

        [Test]
        public void CuongHoa20CapTheoJx2()
        {
            Assert.AreEqual(20, Items.PLUS_MAX);
            // Phần trăm cộng dồn của JX2: vũ khí 30% ở +7, 70% ở +20; giáp 50% ở +7, 95% ở +20
            Assert.AreEqual(1.30, Items.PlusMul(7, true), 1e-9); Assert.AreEqual(1.70, Items.PlusMul(20, true), 1e-9);
            Assert.AreEqual(1.50, Items.PlusMul(7, false), 1e-9); Assert.AreEqual(1.95, Items.PlusMul(20, false), 1e-9);
            Assert.AreEqual(1, Items.PlusMul(0, true));
            Item W(double p) => new Item { Slot = "weapon", Lvl = 30, Q = 0, Plus = p };
            Assert.AreEqual(1, Items.EnhanceCost(W(0)).Rate); Assert.AreEqual(0.7, Items.EnhanceCost(W(1)).Rate);
            Assert.AreEqual(0.7, Items.EnhanceCost(W(8)).Rate, "cấp đích +9 dễ hơn (70%) như bảng JX2"); Assert.AreEqual(0.01, Items.EnhanceCost(W(19)).Rate);
            Assert.AreEqual(0, Items.EnhanceCost(W(20)).Rate);
            // +11..+15 theo VNG 29/11/2024: 25, 20, 15, 6, 3%
            Assert.AreEqual(new[] { 0.25, 0.2, 0.15, 0.06, 0.03 }, Enumerable.Range(10, 5).Select(p => Items.EnhanceCost(W(p)).Rate).ToArray());
            // +16..+20 chỉ nón, áo, quần, vũ khí; món khác dừng ở +15
            Assert.AreEqual(20, Items.PlusMaxOf(W(0))); Assert.AreEqual(15, Items.PlusMaxOf(new Item { Slot = "ring" }));
        }

        [Test]
        public void BayDuongMonDatQuanhNguoi()
        {
            var g = Test("duongmon", "jx6"); var p = g.Player;
            var sd = Skills.At(Skills.SKILL["jx61"], g.SkillLv("jx61"));
            Assert.IsTrue(sd.Trap); Assert.IsTrue(Skills.SelfCast(sd), "bẫy tung quanh thân, không cần mục tiêu");
            foreach (var id in new[] { "jx61", "jx63", "jx67", "jx69", "jx72" }) Assert.IsTrue(Skills.SKILL[id].Trap, id);
            // Quay lưng về đám hình nhân rồi đặt quá số bẫy tối đa: bẫy cũ nhất mất, mọi bẫy nằm trong một ô quanh người
            var d0 = g.Mobs.Find(m => m.Def.Id == "honhan"); p.Dir = Math.Atan2(p.Y - d0.Y, p.X - d0.X);
            int max = (int)Math.Round(sd.Count.Value);
            for (int i = 0; i < max + 2; i++) { g.Use("jx61"); Idle(g); }
            var traps = g.Zones.FindAll(z => z.Trap);
            Assert.AreEqual(max, traps.Count);
            Assert.AreEqual(max, g.TrapsOf("jx61"));
            foreach (var z in traps) Assert.LessOrEqual(Dist(z.X, z.Y, p.X, p.Y), Skills.TRAP_NEAR + 1e-6);
            // Hình nhân bước vào bẫy: bẫy kích, hình nhân trúng độc, bẫy tan
            var z0 = traps[0]; d0.X = z0.X; d0.Y = z0.Y;
            Run(g, 0.3);
            Assert.IsFalse(g.Zones.Contains(z0), "bẫy kích xong phải tan");
            Assert.IsTrue(d0.Buffs.Exists(b => b.Id == "jx61"), "hình nhân chạm bẫy phải trúng độc");
        }

        [Test]
        public void BayDuongMonNhamXaThiChayToiDat()
        {
            var g = Test("duongmon", "jx6"); var p = g.Player;
            var sd = Skills.At(Skills.SKILL["jx61"], g.SkillLv("jx61"));
            Assert.AreEqual(Skills.TRAP_NEAR, Skills.TrapReach(sd), "bẫy thường chỉ đặt trong 1 ô quanh người");
            foreach (var id in new[] { "jx61", "jx63", "jx67", "jx69", "jx72" }) Assert.AreEqual(1, Skills.TrapReach(Skills.SKILL[id]), id);
            Assert.AreEqual(5, Skills.TRAP_BOOK);
            // Điểm trống cách người 5 ô, có đường đi tới
            double x = 0, y = 0; bool ok = false;
            for (int k = 0; k < 16 && !ok; k++)
            {
                double a = k * Math.PI / 8; x = p.X + Math.Cos(a) * 5; y = p.Y + Math.Sin(a) * 5;
                ok = !PathFind.Blocked(g.Map, x, y) && PathFind.FindPath(g.Map, new Pt(p.X, p.Y), new Pt(x, y)).Count > 0;
            }
            Assert.IsTrue(ok, "bản đồ thử phải có điểm trống cách 5 ô");
            Assert.AreEqual("ok", g.CastAt("jx61", x, y));
            Assert.AreEqual("jx61", g.TrapGoing, "nhắm xa thì chạy tới chứ chưa đặt");
            Assert.AreEqual(0, g.TrapsOf("jx61"));
            for (int i = 0; i < 200 && g.TrapsOf("jx61") == 0; i++) { g.Tick(DT); g.Events.Clear(); }
            var z = g.Zones.Find(q => q.Trap);
            Assert.IsNotNull(z, "tới nơi phải đặt bẫy");
            Assert.IsNull(g.TrapGoing);
            Assert.Less(Dist(z.X, z.Y, x, y), 1e-6, "bẫy nằm đúng điểm đã nhắm");
            Assert.LessOrEqual(Dist(p.X, p.Y, x, y), Skills.TRAP_NEAR + 0.3, "người đã chạy tới sát chỗ đặt");
            // Nhắm trong tầm thì đặt ngay, không chạy
            Idle(g); double px = p.X, py = p.Y, a2 = p.Dir + Math.PI / 2, nx = p.X + Math.Cos(a2) * 0.8, ny = p.Y + Math.Sin(a2) * 0.8;
            if (!PathFind.Blocked(g.Map, nx, ny))
            {
                Assert.AreEqual("ok", g.CastAt("jx63", nx, ny)); Assert.IsNull(g.TrapGoing); Idle(g);
                Assert.AreEqual(px, p.X, 1e-9); Assert.AreEqual(py, p.Y, 1e-9);
                var z2 = g.Zones.Find(q => q.Trap && q.Skill.Id == "jx63"); Assert.Less(Dist(z2.X, z2.Y, nx, ny), 1e-6);
            }
            // Đang chạy tới chỗ đặt mà dừng lại hay đi chỗ khác thì thôi đặt
            Idle(g); bool far = false;
            for (int k = 0; k < 16 && !far; k++)
            {
                double a = k * Math.PI / 8; x = p.X + Math.Cos(a) * 4; y = p.Y + Math.Sin(a) * 4;
                far = !PathFind.Blocked(g.Map, x, y) && PathFind.FindPath(g.Map, new Pt(p.X, p.Y), new Pt(x, y)).Count > 0;
            }
            Assert.IsTrue(far);
            Assert.AreEqual("ok", g.CastAt("jx67", x, y)); Assert.AreEqual("jx67", g.TrapGoing);
            g.Stop(); Assert.IsNull(g.TrapGoing);
        }

        [Test]
        public void BonLangThuongLaoToiRoiPhongDauSoi()
        {
            var g = Test("duonggia", "jx17"); var p = g.Player;
            var sd = Skills.SKILL["jx724"];
            Assert.IsTrue(sd.Rush); Assert.AreEqual(3, sd.Shot); Assert.AreEqual(2, sd.Count);
            // Tung theo hướng đám hình nhân (không chọn mục tiêu): lao ngay từ đầu đòn, không đứng vận chiêu
            Actor t = null; foreach (var m in g.Mobs) if (m.Def.Id == "honhan" && (t == null || Dist(m.X, m.Y, p.X, p.Y) > Dist(t.X, t.Y, p.X, p.Y))) t = m;
            double x0 = p.X, y0 = p.Y;
            Assert.AreEqual("ok", g.CastAt("jx724", t.X, t.Y));
            Assert.AreEqual("cast", p.State);
            Run(g, 0.1);
            Assert.Greater(Dist(p.X, p.Y, x0, y0), 0.3, "xung kích phải lao ngay từ đầu đòn");
            // Tới nơi thì gầm ra đầu sói: đạn bay thẳng phía trước, trúng tối đa 2 kẻ địch
            Projectile wolf = null;
            for (int i = 0; i < 40 && wolf == null; i++) { g.Tick(DT); g.Events.Clear(); wolf = g.Projs.Find(q => q.Skill?.Id == "jx724"); }
            Assert.IsNotNull(wolf, "không có đầu sói");
            Assert.AreEqual(2, wolf.Max); Assert.IsTrue(wolf.Pierce);
            Assert.Greater(Dist(p.X, p.Y, x0, y0), 0.5);
            // Đầu sói bay hết quãng (cho thấy hình) nhưng chỉ đánh tối đa 2 kẻ địch
            for (int i = 0; i < 40 && g.Projs.Contains(wolf); i++) { g.Tick(DT); g.Events.Clear(); }
            Assert.LessOrEqual(wolf.Hit.Count, 2); Assert.LessOrEqual(wolf.Left, 0);
        }

        [Test]
        public void TenDuongGiaCungKhongXuyenBayXaGapDoi()
        {
            foreach (var s in Skills.SKILLS) if (s.Branch == "jx18" && s.Kind == "bolt") { Assert.IsFalse(s.Pierce == true, s.Id); Assert.IsNotNull(s.Fly, s.Id); }
            Assert.AreEqual(4, Skills.SKILL["jx735"].Fly);
            Assert.AreEqual(0.75, Skills.PIERCE_YQ["jx18"], "Cung Pháp quyết theo bảng gốc: 75% nhân dòng Hỗ trợ tấn công của mật tịch");
            // Bắn theo hướng chỉ, không cần mục tiêu: tầm tung giữ 7 ô, tên bay 28 ô
            var g = Test("duonggia", "jx18"); var p = g.Player; p.Dir = 0;
            // Bỏ hình nhân: vùng trúng của tên đã nhân PROJ_HIT_K, có hình nhân gần là tên trúng ngay nhịp đầu
            g.Mobs.Clear();
            Assert.AreEqual("ok", g.CastAt("jx741", p.X + 3, p.Y));
            Projectile q = null;
            for (int i = 0; i < 120 && q == null; i++) { g.Tick(DT); g.Events.Clear(); q = g.Projs.Find(x => x.Skill?.Id == "jx741"); }
            Assert.IsNotNull(q, "không có tên");
            Assert.IsFalse(q.Pierce);
            Assert.Greater(q.Left, 25); Assert.LessOrEqual(q.Left, 7 * 4 + 1e-6);
            Assert.AreEqual(Skills.SKILL["jx741"].Radius * Skills.PROJ_HIT_K, q.R, 1e-9, "vùng trúng của đạn nhân theo cỡ hình");
        }

        /* ---------- Dương Gia Cung Kỵ chỉnh theo chủ dự án 22/12/2026: Lưu Quang, Toái Kim, Kỳ Môn ---------- */

        /// <summary>Chỉ giữ một hình nhân, đặt nó cách người chơi d ô theo một hướng thông thoáng (không ô chặn trên đường thẳng)</summary>
        static Actor Lone(Game g, double d)
        {
            var p = g.Player; var t = g.Mobs.Find(m => m.Def.Id == "honhan"); g.Mobs.RemoveAll(m => m != t);
            // Luật trúng trượt mới (chủ dự án chốt 29/12/2026): người chơi cũng trượt theo né; thử cơ chế chiêu nên đặt né của hình nhân bằng 0
            t.St.DodgeR = 0;
            bool Free(double x, double y) { int n = (int)g.Map.N, i = (int)Math.Floor(x), j = (int)Math.Floor(y); return i >= 0 && j >= 0 && i < n && j < n && g.Map.Block[j * n + i] == 0; }
            for (int k = 0; k < 16; k++)
            {
                double a = k * Math.PI / 8; bool ok = true;
                for (double s = 0; s <= d + 1 && ok; s += 0.25) ok = Free(p.X + Math.Cos(a) * s, p.Y + Math.Sin(a) * s);
                if (!ok) continue;
                t.X = p.X + Math.Cos(a) * d; t.Y = p.Y + Math.Sin(a) * d; t.Path.Clear(); p.Dir = a; return t;
            }
            Assert.Fail("không có hướng thông thoáng"); return null;
        }
        /// <summary>Chạy tới khi người chơi dứt đòn và đạn bay hết; đếm số nhịp trúng (cả trượt) lên con quái duy nhất</summary>
        static int Hits(Game g, Actor t)
        {
            int n = 0;
            for (int i = 0; i < 400 && (g.Player.State == "cast" || g.Projs.Count > 0); i++)
            {
                g.Tick(DT);
                foreach (var e in g.Events) if ((e is DmgEvent d && d.Id == t.Id && d.Dot != true) || e is MissEvent) n++;
                g.Events.Clear();
            }
            return n;
        }

        /// <summary>
        /// Tung Lưu Quang vào một hình nhân cách d ô ở cấp chiêu lv: mốc sinh từng đợt (giây từ lúc tung), số kim mỗi đợt, số nhịp trúng. Đạn bay
        /// ngay trong nhịp sinh (2,25 ô mỗi nhịp) nên đếm kim mỗi đợt phải để hình nhân xa hơn quãng đó, không thì kim trúng rồi tan trước khi thấy
        /// </summary>
        static (List<double> At, List<int> N, int Hit) LuuQuang(double lv, double d)
        {
            var g = Test("duonggia", "jx18"); g.C.Skills["jx744"] = lv; var t = Lone(g, d);
            Assert.AreEqual("ok", g.Cast("jx744", t));
            var seen = new HashSet<double>(); var at = new List<double>(); var ns = new List<int>(); int hit = 0; double t0 = g.C.Clock;
            for (int i = 0; i < 400 && (g.Player.State == "cast" || g.Projs.Count > 0); i++)
            {
                g.Tick(DT);
                int fresh = 0; foreach (var q in g.Projs) if (q.Skill?.Id == "jx744" && seen.Add(q.Id)) fresh++;
                if (fresh > 0) { at.Add(g.C.Clock - t0); ns.Add(fresh); }
                foreach (var e in g.Events) if ((e is DmgEvent dm && dm.Id == t.Id && dm.Dot != true) || e is MissEvent) hit++;
                g.Events.Clear();
            }
            return (at, ns, hit);
        }

        [Test]
        public void LuuQuangChinDotNoiDuoiMoiDotBonKim()
        {
            // Mã máy chủ SO2GameSvrD (chủ dự án báo kèm video JX2 29/12/2026): MissleGenerateOrder 6 cho mỗi viên một khung riêng trong 36 khung
            // sau MissleWaitTime 18, nên cấp 7 bắn 36 viên mỗi khung một viên suốt 2 giây; quy ra 9 đợt mỗi 4 khung, mỗi đợt 2 → 4 kim
            var sd = Skills.SKILL["jx744"];
            Assert.AreEqual(9, sd.Beats.Length); Assert.AreEqual(sd.Beats[0].At, sd.Impact); Assert.AreEqual(18 / 72.0, sd.Beats[0].At, 1e-3);
            for (int i = 1; i < 9; i++) Assert.AreEqual(4 / 72.0, sd.Beats[i].At - sd.Beats[i - 1].At, 2e-3, "đợt cách nhau 4 khung");
            Assert.IsTrue(sd.Ups.Length == 2 && sd.Ups[0].All && sd.Ups[1].All, "tầng là chiêu con thay cả lần tung");
            Assert.AreEqual(165, sd.Ups[0].Flat); Assert.AreEqual(330, sd.Ups[1].Flat);
            // Cấp 7: 9 đợt mỗi đợt 4 kim, các đợt cách nhau đều như Beats (4 khung chia tốc đánh, sai số một nhịp sim), 36 kim mỗi kim 110% lực đánh
            var r = LuuQuang(Skills.MaxLv(sd), 6.8);
            Assert.AreEqual(9, r.N.Count); Assert.IsTrue(r.N.TrueForAll(x => x == 4), string.Join(",", r.N));
            for (int i = 1; i < 9; i++) Assert.AreEqual(r.At[i] - r.At[i - 1], (sd.Beats[i].At - sd.Beats[i - 1].At) * (r.At[8] - r.At[0]) / (sd.Beats[8].At - sd.Beats[0].At), DT + 1e-9);
            Assert.AreEqual(1.1, Skills.At(sd, 7).Coef, 1e-9);
            // Một hình nhân đứng gần thẳng hướng bắn dính khoảng hai phần ba tới đủ 36 kim (các đợt lệch làn 0,2 ô lấp kín tường 12 làn như bản 26/12)
            int near = LuuQuang(Skills.MaxLv(sd), 2.5).Hit;
            Assert.GreaterOrEqual(near, 24); Assert.LessOrEqual(near, 36);
            // Cấp 1 tới 6: tổng đúng server 18, 21 … 33 kim chia đủ cho 9 đợt (đợt nhiều nhất hơn đợt ít nhất một kim)
            for (int lv = 1; lv <= 6; lv++)
            {
                var q = LuuQuang(lv, 6.8); int sum = 0; foreach (var x in q.N) sum += x;
                Assert.AreEqual(9, q.N.Count, "cấp " + lv); Assert.AreEqual(18 + 3 * (lv - 1), sum, "cấp " + lv);
                Assert.LessOrEqual(q.N.Max() - q.N.Min(), 1, "cấp " + lv);
            }
            // Xa thì kim ở mép tường có thể vướng vách bên đường (hình nhân chỉ chọn hướng thông ở đường giữa)
            Assert.Greater(r.Hit, 0); Assert.LessOrEqual(r.Hit, near);
        }

        [Test]
        public void TocDanTheoBangDanJx2()
        {
            // Chủ dự án chốt 26/12/2026: đạn bay theo tốc của bảng đạn JX2 (điểm mỗi khung × 18 ÷ 60), thay 13 ô mỗi giây chung
            Assert.AreEqual(45, Skills.SKILL["jx741"].Speed.Value, 1e-9, "Toái Kim Tiễn: đạn 409 tốc 150");
            Assert.AreEqual(24, Skills.SKILL["jx745"].Speed.Value, 1e-9, "phượng Bá Vương: đạn 158 tốc 80");
            Assert.AreEqual(18, Skills.SKILL["jx126"].Speed.Value, 1e-9, "Võ Đang Kiếm Pháp: đạn 8 tốc 60");
            Assert.AreEqual(Skills.PROJ_V, Skills.ProjV(new SkillDef()), 1e-9, "chiêu không ghi tốc bay 13 ô mỗi giây như cũ");
            var g = Test("duonggia", "jx18"); var p = g.Player; g.Mobs.Clear();
            Assert.AreEqual("ok", g.CastAt("jx741", p.X + 3, p.Y));
            Projectile q = null;
            for (int i = 0; i < 120 && q == null; i++) { g.Tick(DT); g.Events.Clear(); q = g.Projs.Find(x => x.Skill?.Id == "jx741"); }
            Assert.IsNotNull(q); Assert.AreEqual(45, Math.Sqrt(q.Vx * q.Vx + q.Vy * q.Vy), 1e-6);
            // Đạn nhanh không bay xuyên kẻ địch: bước con tối đa 0,35 ô
            g = Test("duonggia", "jx18"); var t = Lone(g, 5);
            Assert.AreEqual("ok", g.Cast("jx741", t)); bool hit = false;
            for (int i = 0; i < 200 && !hit; i++) { g.Tick(DT); foreach (var e in g.Events) hit |= e is DmgEvent d && d.Id == t.Id; g.Events.Clear(); }
            Assert.IsTrue(hit, "tên 45 ô mỗi giây vẫn trúng mục tiêu 5 ô");
        }

        [Test]
        public void BaVuongPhuongBayMuoiGiayMaoTienCoDan()
        {
            // Phượng bay 10 giây (180 khung, tốc 80: 240 ô), cứ nửa giây phóng một vòng mao tiễn có đạn thật (chiêu 556, đạn 159 tốc 30) như JX2
            var sd = Skills.SKILL["jx745"]; Assert.AreEqual(240, sd.Range * sd.Fly.Value, 0.1);
            var g = Test("duonggia", "jx18"); var p = g.Player; g.Mobs.Clear(); g.C.Skills["jx745"] = 10; g.Refresh();
            int n = (int)Skills.At(sd, 10).SubCount.Value; Assert.Greater(n, 0);
            Assert.AreEqual("ok", g.CastAt("jx745", p.X + 3, p.Y));
            List<Projectile> ring = null;
            for (int i = 0; i < 200 && (ring == null || ring.Count == 0); i++) { g.Tick(DT); g.Events.Clear(); ring = g.Projs.FindAll(x => x.Skill?.Id == "jx556"); }
            Assert.AreEqual(n, ring.Count, "một vòng SubCount mũi");
            foreach (var f in ring) Assert.AreEqual(9, Math.Sqrt(f.Vx * f.Vx + f.Vy * f.Vy), 1e-6, "mao tiễn tốc 30 điểm mỗi khung");
        }

        [Test]
        public void ToaiKimDayLuiXaVaLamKhung()
        {
            var g = Test("duonggia", "jx18"); var p = g.Player; var t = Lone(g, 3);
            Assert.AreEqual("ok", g.Cast("jx741", t));
            bool hit = false;
            for (int i = 0; i < 200 && !hit; i++) { g.Tick(DT); foreach (var e in g.Events) hit |= e is DmgEvent d && d.Id == t.Id; g.Events.Clear(); }
            Assert.IsTrue(hit, "tên phải trúng");
            Assert.AreEqual(5.5, Dist(t.X, t.Y, p.X, p.Y), 0.3, "đẩy lùi 2,5 ô");
            var st = t.Buffs.Find(b => b.Id == "jx741");
            Assert.IsNotNull(st, "phải dính choáng ngắn"); Assert.IsTrue(st.Stun == true); Assert.LessOrEqual(st.Dur, 0.5 + 1e-9);
        }

        [Test]
        public void ToaiKimNoKhiChamVaKhongHoiChieu()
        {
            // Chủ dự án 28/12/2026: bỏ hồi chiêu (một nhịp, không thành đòn thường nên thời gian ra đòn giữ nguyên), chạm mục tiêu thì nổ, mọi kẻ
            // địch trong 2 ô quanh mục tiêu ăn đòn và bị đẩy lùi ra xa tâm
            var sd = Skills.SKILL["jx741"];
            Assert.That(sd.Cd, Is.GreaterThan(0).And.LessThan(0.1), "không hồi chiêu nhưng không phải đòn thường");
            Assert.AreEqual(2.667, sd.Cast, 1e-6, "không bị chia tốc đánh như đòn thường"); Assert.AreEqual(2, sd.Blast.Value, 1e-9);
            var g = Test("duonggia", "jx18"); var p = g.Player;
            var all = g.Mobs.FindAll(m => m.Def.Id == "honhan"); var t = Lone(g, 4); var t2 = all.Find(m => m != t); Assert.IsNotNull(t2);
            bool Free(double x, double y) { int n = (int)g.Map.N, i = (int)Math.Floor(x), j = (int)Math.Floor(y); return i >= 0 && j >= 0 && i < n && j < n && g.Map.Block[j * n + i] == 0; }
            double side = p.Dir + Math.PI / 2, ox = t.X, oy = t.Y;
            if (!Free(ox + Math.Cos(side) * 1.2, oy + Math.Sin(side) * 1.2)) side = p.Dir - Math.PI / 2;
            t2.X = ox + Math.Cos(side) * 1.2; t2.Y = oy + Math.Sin(side) * 1.2; t2.Path.Clear(); t2.Hp = t2.St.HpMax; g.Mobs.Add(t2);
            Assert.AreEqual("ok", g.Cast("jx741", t));
            bool hit = false, hit2 = false;
            for (int i = 0; i < 200 && !(hit && hit2); i++) { g.Tick(DT); foreach (var e in g.Events) if (e is DmgEvent d) { hit |= d.Id == t.Id; hit2 |= d.Id == t2.Id; } g.Events.Clear(); }
            Assert.IsTrue(hit, "tên trúng mục tiêu"); Assert.IsTrue(hit2, "kẻ địch đứng 1,2 ô cạnh mục tiêu ăn đòn nổ");
            Assert.Greater(Dist(t2.X, t2.Y, ox, oy), 2.0, "bị đẩy lùi ra xa tâm nổ");
        }

        [Test]
        public void ToaiKimXuyenDanhMoiConQuanhDuongBay()
        {
            // Chủ dự án chốt 31/12/2026: Toái Kim Tiễn kích xuyên thấu (Cung Pháp quyết) thì không nổ ở con đầu mà bay hết quãng; mọi kẻ địch cách
            // đường bay trong 2 ô (SkillDef.Blast cộng bán kính thân) ăn đúng một đòn, con ngoài 2 ô không trúng dù còn trong vùng chạm q.R
            var g = Test("duonggia", "jx18"); var p = g.Player; var sd = Skills.SKILL["jx741"];
            var all = g.Mobs.FindAll(m => m.Def.Id == "honhan"); Assert.GreaterOrEqual(all.Count, 7);
            // Dọn ô chặn trên dải 17 ô, rộng 3 ô mỗi bên, hướng về giữa map để tên bay qua cả hàng mà không chạm vách
            int n = (int)g.Map.N; double dir = Math.Atan2(n / 2.0 - p.Y, n / 2.0 - p.X);
            for (double d = 0; d <= 17; d += 0.25) for (double s = -3.5; s <= 3.5; s += 0.25)
            {
                int i = (int)Math.Floor(p.X + Math.Cos(dir) * d - Math.Sin(dir) * s), j = (int)Math.Floor(p.Y + Math.Sin(dir) * d + Math.Cos(dir) * s);
                Assert.That(i >= 0 && j >= 0 && i < n && j < n, "dải thử nằm trong map"); g.Map.Block[j * n + i] = 0;
            }
            // Sáu con dọc đường bay lệch ngang tới 1,8 ô; con thứ bảy lệch quá 2 ô + bán kính thân nhưng vẫn trong vùng chạm của đạn không xuyên
            double outS = sd.Blast.Value + all[6].R + 0.2;
            Assert.Less(outS, sd.Radius * Skills.PROJ_HIT_K + all[6].R, "con thứ bảy phải nằm trong vùng chạm q.R để thử đúng bán kính 2 ô");
            double[] along = { 6, 7.5, 9, 10.5, 12, 13.5, 9 }, side = { 0, 1.5, -1.8, 0.8, -1, 1.8, outS };
            g.Mobs.Clear();
            for (int i = 0; i < 7; i++)
            {
                var m = all[i]; m.X = p.X + Math.Cos(dir) * along[i] - Math.Sin(dir) * side[i]; m.Y = p.Y + Math.Sin(dir) * along[i] + Math.Cos(dir) * side[i];
                m.Path.Clear(); m.Hp = m.St.HpMax; m.St.DodgeR = 0; g.Mobs.Add(m);
            }
            p.Dir = dir;
            Assert.AreEqual("ok", g.Cast("jx741", all[0]));
            Projectile q = null;
            for (int i = 0; i < 120 && q == null; i++) { g.Tick(DT); g.Events.Clear(); q = g.Projs.Find(x => x.Skill?.Id == "jx741"); }
            Assert.IsNotNull(q); Assert.IsEmpty(q.Hit, "tên chưa tới con đầu"); q.Pierce = true;
            double x0 = all[0].X, y0 = all[0].Y; FxEvent boom = null;
            var hits = new Dictionary<double, int>();
            for (int i = 0; i < 60 && g.Projs.Contains(q); i++)
            {
                g.Tick(DT);
                foreach (var e in g.Events) { if (e is DmgEvent d) hits[d.Id] = (hits.TryGetValue(d.Id, out var c) ? c : 0) + 1; if (boom == null && e is FxEvent f && f.Fx == "toaikim_no") boom = f; }
                g.Events.Clear();
            }
            for (int i = 0; i < 6; i++) Assert.AreEqual(1, hits.TryGetValue(all[i].Id, out var c) ? c : 0, $"con thứ {i + 1} trên đường bay ăn đúng một đòn");
            Assert.IsFalse(hits.ContainsKey(all[6].Id), "con lệch ngoài 2 ô không trúng");
            Assert.IsNotNull(boom, "có hình nổ"); Assert.AreEqual(0, Dist(boom.X, boom.Y, x0, y0), 1e-6, "hình nổ ở con trúng đầu tiên");
            Assert.Greater(Dist(all[0].X, all[0].Y, x0, y0), 2.0, "con đầu bị đẩy lùi theo hướng bay");
        }

        [Test]
        public void KyMonBamLaPhatMuoiMuiTenVaTheDung()
        {
            var g = Test("duonggia", "jx18"); var p = g.Player; g.Mobs.Clear(); p.Dir = 0.3;
            var sd = Skills.At(Skills.SKILL["jx739"], g.SkillLv("jx739"));
            Assert.IsTrue(Skills.SelfCast(sd), "không cần chọn mục tiêu"); Assert.IsNull(sd.Impact, "không niệm");
            g.Use("jx739");
            Assert.AreEqual("cast", p.State); Assert.LessOrEqual(p.CastDur, 0.3 + 1e-9);
            var buff = p.Buffs.Find(b => b.Id == "jx739");
            for (int i = 0; i < 10 && buff == null; i++) { g.Tick(DT); g.Events.Clear(); buff = p.Buffs.Find(b => b.Id == "jx739"); }
            Assert.IsNotNull(buff, "thế đứng phải có ngay khi phát chiêu");
            Assert.AreEqual(0.8, buff.Slow, 1e-9, "vẫn đi được với tốc 20%"); Assert.Greater(buff.DefP ?? 0, 0); Assert.AreEqual(10, buff.Dur);
            // Không có ai: 10 mũi tỏa vòng cung 150 độ quanh hướng đang quay mặt
            var arrows = g.Projs.FindAll(q => q.Skill?.Id == "jx739");
            Assert.AreEqual(10, arrows.Count);
            double a0 = Math.Atan2(arrows[0].Vy, arrows[0].Vx), a1 = Math.Atan2(arrows[9].Vy, arrows[9].Vx), da = Math.Abs(Math.Atan2(Math.Sin(a1 - a0), Math.Cos(a1 - a0)));
            Assert.AreEqual(150, da * 180 / Math.PI, 0.5);
            // Đứng sát dính cả 10 mũi; bấm chiêu không chọn mục tiêu thì tự quay về kẻ địch gần nhất
            g = Test("duonggia", "jx18"); var t = Lone(g, 0.8); g.Player.Dir += Math.PI;
            g.Use("jx739"); int h1 = 0;
            for (int i = 0; i < 0.9 / DT; i++) { g.Tick(DT); foreach (var e in g.Events) if (e is DmgEvent d && d.Id == t.Id && d.Dot != true || e is MissEvent) h1++; g.Events.Clear(); }
            Assert.AreEqual(10, h1, "loạt đầu: đứng sát dính cả 10 mũi");
            // Suốt thế đứng 10 giây: 5 loạt 10 mũi cách nhau 2 giây như JX2 (chiêu 960 → 964; chủ dự án chốt 26/12/2026 theo server)
            for (int i = 0; i < 11 / DT; i++) { g.Tick(DT); foreach (var e in g.Events) if (e is DmgEvent d && d.Id == t.Id && d.Dot != true || e is MissEvent) h1++; g.Events.Clear(); }
            Assert.AreEqual(50, h1, "5 loạt, mỗi loạt 10 mũi, đứng sát dính hết");
            Assert.IsNull(g.Player.Buffs.Find(b => b.Id == "jx739"), "hết thế đứng sau 10 giây");
        }

        [Test]
        public void KyMonKhienChanDonBay()
        {
            var g = Test("duonggia", "jx18"); var p = g.Player; var m = Lone(g, 4);
            Projectile Shot() => new Projectile { Id = 990000 + g.Projs.Count, X = p.X + 3, Y = p.Y, Vx = -7.5, Vy = 0, Left = 6, Owner = m.Id, Coef = 1, Hit = new List<double>(), Friendly = false, R = 0.4 };
            g.Use("jx739"); g.Tick(DT); g.Events.Clear();
            double hp = p.Hp; g.Projs.Add(Shot()); bool blocked = false, hurt = false;
            for (int i = 0; i < 0.8 / DT; i++) { g.Tick(DT); foreach (var e in g.Events) { blocked |= e is ResistEvent r && r.Block; hurt |= e is DmgEvent d && d.Id == p.Id; } g.Events.Clear(); }
            Assert.IsTrue(blocked, "khiên chặn đòn bay"); Assert.IsFalse(hurt, "đòn bay bị chặn không gây sát thương");
            // Hết thế đứng thì đòn bay lại trúng
            for (int i = 0; i < 10 / DT; i++) { g.Tick(DT); g.Events.Clear(); }
            Assert.IsNull(p.Buffs.Find(b => b.Id == "jx739")); var shot = Shot(); g.Projs.Add(shot); blocked = false;
            for (int i = 0; i < 0.8 / DT; i++) { g.Tick(DT); foreach (var e in g.Events) blocked |= e is ResistEvent r && r.Block; g.Events.Clear(); }
            Assert.IsFalse(blocked, "hết thế đứng thì không còn khiên"); Assert.Contains(p.Id, shot.Hit, "hết khiên thì đòn bay trúng người");
        }

        /* ---------- Thúy Yên rà soát 22/12/2026: vũ đạo Vũ Tiên, đòn Linh Điêu của Linh Nữ ---------- */

        [Test]
        public void VuDaoDuyTriMoiLucMotDieuVaDoanVanNgungMua()
        {
            var g = Test("thuyyen", "jx29"); var p = g.Player; var t = Lone(g, 1.5);
            var lm = Skills.SKILL["jx1167"];
            Assert.IsTrue(lm.Dance); Assert.IsNull(lm.Impact, "vũ đạo không niệm"); Assert.IsTrue(Skills.SelfCast(lm));
            g.Use("jx1167"); Idle(g);
            Assert.AreEqual("jx1167", g.Dancing);
            // Điệu vẫn múa sau 5 giây (Linh Miêu Vận dài 10 giây theo JX2, chủ dự án 23/12/2026), hình nhân trúng giảm chính xác
            Run(g, 5); Assert.AreEqual("jx1167", g.Dancing);
            // JX2 giảm điểm chính xác (−30 → −150 điểm, rà soát 24/12/2026), không phải phần trăm
            Assert.IsTrue(t.Buffs.Exists(b => b.Id == "jx1167" && b.Acc < 0), "phải giảm chính xác, không phải giảm công");
            // Múa điệu khác thì điệu cũ dừng
            g.Use("jx1169"); Idle(g); Run(g, 0.2);
            Assert.AreEqual("jx1169", g.Dancing); Assert.AreEqual(1, g.Zones.FindAll(z => z.Skill != null && z.Skill.Dance).Count);
            // Đoạn Vân Quyết ngưng múa và tăng tốc chạy
            g.Use("jx1170"); Idle(g);
            Assert.IsNull(g.Dancing); Assert.IsTrue(p.Buffs.Exists(b => b.Id == "jx1170" && b.Speed > 0));
            // Ngoài Thử võ công: hết nội lực thì dừng múa
            g.EndTest(); g = Test("thuyyen", "jx29"); g.Use("jx1176"); Idle(g); g.Testing = null; g.Player.Mp = 0; g.Player.St.MpRegen = 0;
            Run(g, 2); Assert.IsNull(g.Dancing, "hết nội lực phải dừng múa");
        }

        [Test]
        public void LinhNuTiengTieuRoiLinhDieuDanhNhieuNhat()
        {
            var g = Test("thuyyen", "jx30"); var t = Lone(g, 3);
            Assert.AreEqual("ok", g.Cast("jx1219", t)); Assert.AreEqual(7, Hits(g, t), "Lạc Hoa Quyết: tiếng tiêu và 6 nhát của Linh Điêu");
            g = Test("thuyyen", "jx30"); t = Lone(g, 3);
            Assert.AreEqual("ok", g.Cast("jx1227", t)); Assert.AreEqual(6, Hits(g, t), "Bách Điệp Nghênh Hương: tiếng tiêu và 5 lần Linh Điêu");
            // Đào Hoa Chương: khói độc tại chỗ, kẻ trúng độc nhận thêm sát thương
            g = Test("thuyyen", "jx30"); t = Lone(g, 3);
            Assert.AreEqual("ok", g.Cast("jx1220", t)); Run(g, 3);
            Assert.IsTrue(t.Buffs.Exists(b => b.Id == "jx1220" && b.Dps > 0 && b.Dr < 0), "khói độc: độc và tăng sát thương nhận");
            // Hoàn Thần Thuật hồi 20% sinh lực tối đa
            g = Test("thuyyen", "jx30"); var p = g.Player; p.Hp = p.St.HpMax * 0.5;
            g.Use("jx1223"); Idle(g); Assert.GreaterOrEqual(p.Hp, p.St.HpMax * 0.69); Assert.Less(p.Hp, p.St.HpMax * 0.8);
        }

        [Test]
        public void PhanDonVaBoQuaPhongNguTuDuLieuJx2()
        {
            // Dòng phản đòn của JX2 thành Buff.Thorns (trước xấp xỉ bằng giảm 10% sát thương); Thiếu Âm Quyết bỏ qua phòng ngự lúc ra đòn.
            // Kim Chung Tráo bản script server không có phản đòn (Vô cụ, ngoại phòng theo Gân cốt, rút ngắn thọ thương; khớp mô tả client)
            Assert.AreEqual(0, Skills.SKILL["jx26"].Buff.Thorns ?? 0, 1e-9, "Kim Chung Tráo bản server không phản đòn");
            var lh = Skills.SKILL["jx40"];
            Assert.AreEqual(0.05, Skills.At(lh, 1).Buff.Thorns ?? 0, 1e-9); Assert.AreEqual(0.2, Skills.At(lh, Skills.MaxLv(lh)).Buff.Thorns ?? 0, 1e-9, "La Hán Trận phản đòn 5% → 20% theo script server");
            Assert.AreEqual(1, Skills.SKILL["jx154"].Pen ?? 0, 1e-9, "Thiếu Âm Quyết bỏ qua toàn bộ phòng ngự của riêng đòn này (SkillDef.Pen, vòng 4)");
        }

        [Test]
        public void BiDongDaoPhapConPhapTheoVuKhiDangCam()
        {
            // Thiếu Lâm Tục Gia: côn pháp chỉ có tác dụng khi cầm côn (chủ dự án 22/12/2026)
            var g = Test("thieulam", "jx2"); var c = g.C;
            Assert.AreEqual("staff", Skills.SKILL["jx23"].Weapon); Assert.AreEqual("saber", Skills.SKILL["jx22"].Weapon);
            var w = c.Equip["weapon"]; Assert.IsNotNull(w);
            c.Skills = new JsMap<double>(); w.WeaponType = "saber";
            double bare = Chars.CalcStats(c).Patk;
            c.Skills["jx23"] = 10; Assert.AreEqual(bare, Chars.CalcStats(c).Patk, 1e-6, "cầm đao thì côn pháp không có tác dụng");
            w.WeaponType = "staff";
            Assert.Greater(Chars.CalcStats(c).Patk, bare, "cầm côn thì côn pháp có tác dụng");
        }

        [Test]
        public void SatThuongVaDocTangTheoTiemNang()
        {
            // Tỏa Tâm Quyết (Linh Nữ): độc kẹp 1,5 lần công mỗi giây nhưng cộng thêm theo Dẻo Dai (JX2 "liên quan gân cốt", chủ dự án 22/12/2026)
            var sd = Skills.SKILL["jx1222"];
            double k1 = 0; Assert.IsTrue(sd.DpsK != null && sd.DpsK.TryGet("thechat", out k1) && k1 > 0, "độc theo Dẻo Dai");
            k1 = Skills.At(sd, Skills.MaxLv(sd)).DpsK["thechat"];
            double Dot(double thechat)
            {
                var g = Test("thuyyen", "jx30"); var t = Lone(g, 3);
                g.C.Attr["thechat"] = thechat; g.Refresh();
                Assert.AreEqual("ok", g.Cast("jx1222", t));
                for (int i = 0; i < 60; i++) { g.Tick(DT); g.Events.Clear(); var b = t.Buffs.Find(x => x.Id == "jx1222"); if (b != null) return b.Dps ?? 0; }
                Assert.Fail("không trúng độc"); return 0;
            }
            // Nền chiến đấu JX2: phần theo thuộc tính cộng thẳng điểm độc mỗi giây (DpsK mỗi điểm), 300 điểm Dẻo Dai cộng đúng 300 × DpsK
            double lo = Dot(0), hi = Dot(300);
            Assert.AreEqual(300 * k1, hi - lo, 1, "300 điểm Dẻo Dai phải cộng thêm 300 × DpsK vào độc mỗi giây");
        }

        [Test]
        public void LinhDieuLaThuNuoiThat()
        {
            // Linh Nữ đã học Nuôi Tiểu Điêu: Linh Điêu xuất hiện, đi theo, tự đánh quái; chết thì PET_RESPAWN giây sau quay lại
            var g = Test("thuyyen", "jx30"); var t = Lone(g, 3);
            Run(g, 0.1); var d = g.LinhDieu; Assert.IsNotNull(d, "phải có Linh Điêu");
            // Quái đang nhắm người chơi thì Điêu tự vào đánh (như cổ trùng: hộ chủ, không tự gây sự)
            t.Target = g.Player.Id; double hp0 = t.Hp; Run(g, 4); Assert.Less(t.Hp, hp0, "Linh Điêu tự đánh quái đang nhắm chủ");
            // Lạc Hoa Quyết: tiếng tiêu rồi Điêu lao tới đánh
            g = Test("thuyyen", "jx30"); t = Lone(g, 5); Run(g, 0.1); d = g.LinhDieu; d.X = g.Player.X; d.Y = g.Player.Y;
            Assert.AreEqual("ok", g.Cast("jx1219", t)); Run(g, 1.2);
            Assert.Less(Dist(d.X, d.Y, t.X, t.Y), 1.5, "Điêu lao tới mục tiêu");
            // Điêu chết: chỉ còn nhát tiếng tiêu, rồi PET_RESPAWN giây sau Điêu quay lại
            g = Test("thuyyen", "jx30"); t = Lone(g, 3); Run(g, 0.1); g.LinhDieu.Hp = 0; Run(g, 0.1);
            Assert.IsNull(g.LinhDieu);
            Assert.AreEqual("ok", g.Cast("jx1219", t)); Assert.AreEqual(1, Hits(g, t), "Điêu chết thì chỉ còn đòn tiếng tiêu");
            Run(g, Skills.PET_RESPAWN); Assert.IsNotNull(g.LinhDieu, "Điêu quay lại sau thời gian chờ");
            // Không phải Linh Nữ thì không có Điêu
            g = Test("thuyyen", "jx29"); Run(g, 0.5); Assert.IsNull(g.LinhDieu);
        }
    }
}
