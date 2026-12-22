// Luật chiêu JX2 chủ dự án chỉnh ngày 22/12/2026: bẫy Đường Môn đặt quanh người (SkillDef.Trap), xung kích Dương Gia thương lao
// tới rồi ra đòn theo sau (SkillDef.Rush, Shot: đầu sói của Bôn Lang Thương), tên Dương Gia Cung không tự xuyên và bay xa gấp đôi.
using System;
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
            Assert.AreEqual(12, Items.PLUS_DROP);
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

        [Test]
        public void LuuQuangMuoiHaiHangTienMoiHangBaDenNamNhip()
        {
            var sd = Skills.SKILL["jx744"];
            Assert.AreEqual(12, sd.Beats.Length); Assert.AreEqual(5, sd.Count); Assert.AreEqual(sd.Beats[0].At, sd.Impact);
            // Đứng gần: mỗi hàng dính đủ 5 mũi; đứng xa gần hết tầm: mỗi hàng dính 3 mũi
            var g = Test("duonggia", "jx18"); var t = Lone(g, 2.5);
            Assert.AreEqual("ok", g.Cast("jx744", t)); Assert.AreEqual(60, Hits(g, t));
            g = Test("duonggia", "jx18"); t = Lone(g, 6.8);
            Assert.AreEqual("ok", g.Cast("jx744", t)); Assert.AreEqual(36, Hits(g, t));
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
            Assert.AreEqual(0.9, buff.Slow); Assert.Greater(buff.DefP ?? 0, 0); Assert.AreEqual(4, buff.Dur);
            // Không có ai: 10 mũi tỏa vòng cung 150 độ quanh hướng đang quay mặt
            var arrows = g.Projs.FindAll(q => q.Skill?.Id == "jx739");
            Assert.AreEqual(10, arrows.Count);
            double a0 = Math.Atan2(arrows[0].Vy, arrows[0].Vx), a1 = Math.Atan2(arrows[9].Vy, arrows[9].Vx), da = Math.Abs(Math.Atan2(Math.Sin(a1 - a0), Math.Cos(a1 - a0)));
            Assert.AreEqual(150, da * 180 / Math.PI, 0.5);
            // Đứng sát dính cả 10 mũi; bấm chiêu không chọn mục tiêu thì tự quay về kẻ địch gần nhất
            g = Test("duonggia", "jx18"); var t = Lone(g, 0.8); g.Player.Dir += Math.PI;
            g.Use("jx739"); Assert.AreEqual(10, Hits(g, t));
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
            // Điệu vẫn múa sau 20 giây (Thử võ công không tốn nội lực), hình nhân trúng giảm chính xác
            Run(g, 20); Assert.AreEqual("jx1167", g.Dancing);
            Assert.IsTrue(t.Buffs.Exists(b => b.Id == "jx1167" && b.AccP < 0), "phải giảm chính xác, không phải giảm công");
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
            // Dòng phản đòn của JX2 thành Buff.Thorns (trước xấp xỉ bằng giảm 10% sát thương); Thiếu Âm Quyết bỏ qua phòng ngự lúc ra đòn
            Assert.AreEqual(0.1, Skills.SKILL["jx26"].Buff.Thorns ?? 0, 1e-9, "Kim Chung Tráo phản đòn 10%");
            var lh = Skills.SKILL["jx40"];
            Assert.AreEqual(0.05, Skills.At(lh, 1).Buff.Thorns ?? 0, 1e-9); Assert.AreEqual(0.1, Skills.At(lh, Skills.MaxLv(lh)).Buff.Thorns ?? 0, 1e-9, "La Hán Trận phản đòn 5% → 10% theo cấp");
            Assert.Greater(Skills.SKILL["jx154"].Buff.Pen ?? 0, 0.5, "Thiếu Âm Quyết bỏ qua phòng ngự");
        }
    }
}
