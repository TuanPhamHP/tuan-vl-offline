// Mật tịch đầy đủ vòng M4 (docs/thiet-ke/mat-tich-day-du.md mục 3.3, 7): chiêu chung route 0 có tác dụng thật theo script server
// (Tools/Jx2Gen/ovr_chung.py, Sim/Game.MatTichChung.cs): Bổ Kim, Bổ Thạch ngồi hồi độ bền tốn Tinh Thiết; Thiên Hà rút ngắn hiệu ứng xấu;
// Tử Hà kéo dài hiệu ứng mình gây; Triêm Y, Tứ Linh đẩy lùi kẻ đánh, Tứ Linh cộng điểm né; tâm pháp Như Ý Kim Đỉnh kéo dài tăng sức.
using System;
using System.Reflection;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class MatTichChungTests
    {
        const double DT = 0.05;
        const BindingFlags NP = BindingFlags.NonPublic | BindingFlags.Instance;

        [SetUp]
        public void Nap()
        {
            if (!Jx2Books.LoadDefault()) Assert.Ignore("chưa có Jx2Data/books.tsv, jue.tsv (chạy Tools/Jx2Gen/gen_books.py)");
        }

        static Game Real(string sect = "vodang", string branch = "daogia")
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); c.Sect = sect; c.Branch = branch; c.Lvl = 90;
            var g = new Game(c, 5); g.Mobs.Clear(); g.Events.Clear(); return g;
        }
        static Game Test(string sect = "vodang", string branch = "daogia")
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 5);
            g.StartTest(sect, branch); g.Events.Clear(); return g;
        }
        static void Run(Game g, double sec) { for (int i = 0; i < Math.Round(sec / DT); i++) { g.Tick(DT); g.Events.Clear(); } }
        /// <summary>Mang cuốn n với số thành cho trước</summary>
        static void Wear(Game g, double n, double thanh) { var b = g.GainBook(n, false); b.Thanh = thanh; Assert.IsTrue(g.BookEquip(b.Id), g.BookWhy(b)); }
        /// <summary>Tung chiêu id (đủ nội lực) rồi chờ tăng sức gắn lên người</summary>
        static Buff CastBuff(Game g, string id)
        {
            var p = g.Player;
            for (int i = 0; i < 100 && p.State == "cast"; i++) { g.Tick(DT); g.Events.Clear(); }
            p.Mp = p.St.MpMax; Assert.AreEqual("ok", g.Cast(id), id);
            for (int i = 0; i < 100 && !p.Buffs.Exists(x => x.Id == id); i++) { g.Tick(DT); g.Events.Clear(); }
            var b = p.Buffs.Find(x => x.Id == id); Assert.IsNotNull(b, id + " phải gắn tăng sức"); return b;
        }
        static void AddBuff(Game g, Actor a, Buff b) => typeof(Game).GetMethod("AddBuff", NP).Invoke(g, new object[] { a, b });
        static void Hit(Game g, Actor src, Actor dst) => typeof(Game).GetMethod("Hit", NP).Invoke(g, new object[] { src, dst, 0.01, null });
        static double Dist(Actor a, Actor b) => Math.Sqrt((a.X - b.X) * (a.X - b.X) + (a.Y - b.Y) * (a.Y - b.Y));

        [Test]
        public void BoKimHoiBenVuKhiTieuTinhThiet()
        {
            var g = Real(); var c = g.C; var p = g.Player;
            Wear(g, 61, 10); Assert.AreEqual(10, c.Skills["jx460"]);
            var w = c.Equip["weapon"]; Assert.IsNotNull(w, "chưa cầm vũ khí"); w.DurMax = 100; w.Dur = 90; c.Iron = 3;
            var b = CastBuff(g, "jx460");
            Assert.AreEqual(1200, b.T.Value, 1e-6, "ngồi 20 phút"); Assert.AreEqual(18, b.RepairT.Value, 1e-9, "thành 10: 18 giây một điểm");
            Assert.AreEqual(600, Skills.At(Skills.SKILL["jx460"], 10).Cd, 1e-9, "giãn cách theo server 10800 khung");
            Assert.AreEqual(60, Skills.At(Skills.SKILL["jx460"], 1).Buff.RepairT.Value, 1e-9, "thành 1: 60 giây");
            Run(g, 18 * 3 + 1);
            Assert.AreEqual(93, w.Dur, 1e-9, "ba chu kỳ hồi ba điểm"); Assert.AreEqual(0, c.Iron, 1e-9, "mỗi điểm một Tinh Thiết");
            Assert.IsTrue(p.Buffs.Exists(x => x.Id == "jx460"), "vẫn đang ngồi");
            bool logged = false;
            for (int i = 0; i < 18 / DT; i++) { g.Tick(DT); logged |= g.Events.Exists(e => e is LogEvent l && l.Text.Contains("hết Tinh Thiết")); g.Events.Clear(); }
            Assert.IsFalse(p.Buffs.Exists(x => x.Id == "jx460"), "hết Tinh Thiết thì đứng dậy"); Assert.AreEqual(93, w.Dur, 1e-9);
            Assert.IsTrue(logged, "ghi nhật ký");
        }

        [Test]
        public void BoKimDungKhiDiChuyenVaKhiBiDanh()
        {
            var g = Real(); var c = g.C; var p = g.Player;
            Wear(g, 61, 10); var w = c.Equip["weapon"]; w.DurMax = 100; w.Dur = 50; c.Iron = 50;
            CastBuff(g, "jx460"); Run(g, 2);
            g.Nudge(1, 0); Run(g, 0.5);
            Assert.IsFalse(p.Buffs.Exists(x => x.Id == "jx460"), "bước đi là đứng dậy"); Assert.AreEqual(50, w.Dur, 1e-9);
            // bị đánh trúng cũng dừng (Thử võ công có hình nhân gỗ để đánh)
            var t = Test(); var tp = t.Player; t.C.Skills["jx460"] = 10; t.Refresh();
            CastBuff(t, "jx460"); var m = t.Mobs.Find(x => x.Hp > 0); m.St.AccR = 1e9;
            Hit(t, m, tp); Assert.IsFalse(tp.Buffs.Exists(x => x.Id == "jx460"), "bị đánh trúng là đứng dậy");
        }

        [Test]
        public void BoKimKhongChayKhiThuVoCong()
        {
            var g = Test(); var c = g.C; c.Skills["jx460"] = 10; g.Refresh();
            var w = c.Equip["weapon"]; w.DurMax = 100; w.Dur = 50; double iron = c.Iron = 10;
            g.Mobs.Clear(); CastBuff(g, "jx460"); Run(g, 40);
            Assert.AreEqual(50, w.Dur, 1e-9); Assert.AreEqual(iron, c.Iron, 1e-9);
        }

        [Test]
        public void BoThachHoiMonYPhucThapNhat()
        {
            var g = Real(); var c = g.C; var rng = new Rng(3);
            Wear(g, 62, 10); c.Iron = 5;
            Item Put(string s, double dur) { var it = Items.MakeItem(rng, c.NextId++, c.Sect, 60, 0, s); it.DurMax = 100; it.Dur = dur; c.Equip[s] = it; return it; }
            var helm = Put("helm", 80); var armor = Put("armor", 40); var pants = Put("pants", 60); g.Refresh();
            Assert.AreSame(armor, g.RepairTarget("armor"), "món thấp độ bền nhất");
            CastBuff(g, "jx461"); Run(g, 18 + 0.5);
            Assert.AreEqual(41, armor.Dur, 1e-9); Assert.AreEqual(80, helm.Dur, 1e-9); Assert.AreEqual(60, pants.Dur, 1e-9); Assert.AreEqual(4, c.Iron, 1e-9);
            // món hỏng có lại độ bền thì có lại tác dụng
            armor.Dur = 0; g.Refresh(); Assert.AreEqual("broken", Chars.InactiveWhy(c, armor)); Run(g, 18);
            Assert.AreEqual(1, armor.Dur, 1e-9); Assert.IsNull(Chars.InactiveWhy(c, armor));
        }

        [Test]
        public void ThienHaRutNganDocVaHieuUngXau()
        {
            var g = Real(); var p = g.Player;
            Wear(g, 64, 3); var th = CastBuff(g, "jx463");
            Assert.AreEqual(0.2, th.InCut.Value, 1e-9, "thành 3 rút ngắn 20%"); Assert.AreEqual(120, th.T.Value, 1e-6);
            AddBuff(g, p, new Buff { Id = "doc", Name = "Độc", T = 10, Dur = 10, Dps = 5, Tick = 0.5, Good = false, Src = 999 });
            AddBuff(g, p, new Buff { Id = "cham", Name = "Chậm", T = 5, Dur = 5, Slow = 0.3, Good = false, Src = 999 });
            Assert.AreEqual(8, p.Buffs.Find(x => x.Id == "doc").T.Value, 1e-9, "độc ngắn đi 20%");
            Assert.AreEqual(4, p.Buffs.Find(x => x.Id == "cham").T.Value, 1e-9, "hiệu ứng xấu ngắn đi 20%");
            // tăng sức của chính mình không bị rút ngắn
            AddBuff(g, p, new Buff { Id = "tot", Name = "Tốt", T = 10, Dur = 10, AtkP = 0.1, Good = true });
            Assert.AreEqual(10, p.Buffs.Find(x => x.Id == "tot").T.Value, 1e-9);
            // thành 10: rút ngắn 30%, tăng sức tự tung yếu đi 15%
            var s10 = Skills.At(Skills.SKILL["jx463"], 10).Buff; Assert.AreEqual(0.3, s10.InCut.Value, 1e-9); Assert.AreEqual(-0.15, s10.AssistK.Value, 1e-9);
            Assert.AreEqual(0, Skills.At(Skills.SKILL["jx463"], 5).Buff.AssistK.Value, 1e-9, "dưới thành 6 chưa đổi tăng sức");
        }

        /// <summary>Phật Quang Chiến Khí (Nga Mi Phật gia, hỗ trợ tấn công) tung trong game g: trả tăng sức</summary>
        static Buff ChienKhi(Game g) { g.C.Skills["jx86"] = 3; g.Refresh(); return CastBuff(g, "jx86"); }

        [Test]
        public void ThienHaThanh10TangSucTuTungYeuDi()
        {
            var g0 = Real("ngami", "jx8"); var b0 = ChienKhi(g0);
            var g = Real("ngami", "jx8"); Wear(g, 64, 10); CastBuff(g, "jx463"); var b = ChienKhi(g);
            Assert.AreEqual(b0.AtkP.Value * 0.85, b.AtkP.Value, 1e-9, "hiệu quả tăng sức −15%"); Assert.AreEqual(b0.T.Value, b.T.Value, 1e-6, "thời gian giữ nguyên");
        }

        [Test]
        public void TuHaKeoDaiHieuUngMinhGay()
        {
            var g0 = Real("ngami", "jx8"); var b0 = ChienKhi(g0);
            var g = Real("ngami", "jx8"); var p = g.Player; Wear(g, 65, 10); var th = CastBuff(g, "jx464");
            Assert.AreEqual(0.3, th.OutExt.Value, 1e-9); Assert.AreEqual(0.15, th.AssistK.Value, 1e-9);
            var b = ChienKhi(g);
            Assert.AreEqual(b0.T.Value * 1.3, b.T.Value, 1e-6, "tăng sức tự tung dài thêm 30%"); Assert.AreEqual(b0.AtkP.Value * 1.15, b.AtkP.Value, 1e-9, "mạnh thêm 15%");
            // hiệu ứng xấu mình gây lên đối thủ dài thêm 30%; người khác gây thì không
            var m = new Actor { Id = 777, Kind = "mob", Buffs = new System.Collections.Generic.List<Buff>(), X = p.X, Y = p.Y };
            AddBuff(g, m, new Buff { Id = "doc", T = 10, Dur = 10, Dps = 5, Good = false, Src = p.Id });
            AddBuff(g, m, new Buff { Id = "khac", T = 10, Dur = 10, Slow = 0.2, Good = false, Src = 555 });
            Assert.AreEqual(13, m.Buffs.Find(x => x.Id == "doc").T.Value, 1e-9); Assert.AreEqual(10, m.Buffs.Find(x => x.Id == "khac").T.Value, 1e-9);
        }

        /// <summary>Hình nhân gỗ cách người chơi 1 ô theo hướng có 4 ô trống phía sau (chỗ để bị đẩy lùi)</summary>
        static Actor Foe(Game g)
        {
            var p = g.Player; var t = g.Mobs.Find(m => m.Def.Id == "honhan"); g.Mobs.RemoveAll(m => m != t);
            bool Free(double x, double y) { int n = (int)g.Map.N, i = (int)Math.Floor(x), j = (int)Math.Floor(y); return i >= 0 && j >= 0 && i < n && j < n && g.Map.Block[j * n + i] == 0; }
            for (int k = 0; k < 16; k++)
            {
                double a = k * Math.PI / 8; bool ok = true;
                for (double s = 0; s <= 5 && ok; s += 0.25) ok = Free(p.X + Math.Cos(a) * s, p.Y + Math.Sin(a) * s);
                if (!ok) continue;
                t.X = p.X + Math.Cos(a); t.Y = p.Y + Math.Sin(a); t.Path.Clear(); t.St.AccR = 1e9; t.St.Patk = t.St.Matk = 50; return t;
            }
            Assert.Fail("không có hướng thông thoáng"); return null;
        }

        [Test]
        public void TriemYDayLuiKeDanhTheoTiLe()
        {
            var g = Test(); var p = g.Player; g.C.Skills["jx465"] = 10; g.Refresh();
            var b = CastBuff(g, "jx465"); Assert.AreEqual(0.1, b.KnockHurt.Value, 1e-9, "thành 10: 10%"); Assert.AreEqual(90, b.T.Value, 1e-6);
            Assert.AreEqual(0.01, Skills.At(Skills.SKILL["jx465"], 1).Buff.KnockHurt.Value, 1e-9, "thành 1: 1%");
            var m = Foe(g); double x0 = m.X, y0 = m.Y;
            int n = 400, knocked = 0;
            for (int i = 0; i < n; i++)
            {
                m.X = x0; m.Y = y0; p.Hp = p.St.HpMax; Hit(g, m, p);
                if (Dist(m, p) > 2) knocked++;
            }
            Assert.That(knocked, Is.InRange(20, 70), "khoảng 10% đòn trúng đẩy lùi kẻ đánh (" + knocked + "/" + n + ")");
            // chắc chắn đẩy: lùi 2,4 ô ra xa người chơi
            b.KnockHurt = 1; m.X = x0; m.Y = y0; Hit(g, m, p);
            Assert.AreEqual(1 + Skills.KNOCK_HURT, Dist(m, p), 0.3);
            // không mang tăng sức thì không đẩy
            p.Buffs.RemoveAll(x => x.Id == "jx465"); m.X = x0; m.Y = y0; for (int i = 0; i < 50; i++) Hit(g, m, p);
            Assert.AreEqual(1, Dist(m, p), 1e-9);
        }

        [Test]
        public void TuLinhGopTriemYNeVaThienHa()
        {
            var g = Real(); var p = g.Player;
            Wear(g, 159, 10); var cy = CastBuff(g, "jx967");
            Assert.AreEqual(60, cy.DodgePt.Value, 1e-9, "Chiến Ý: né +60 điểm"); Assert.AreEqual(0.1, cy.KnockHurt.Value, 1e-9); Assert.IsNull(cy.Dodge, "không còn né quy đổi 10%");
            double dp = (double)typeof(Game).GetMethod("DodgePts", BindingFlags.NonPublic | BindingFlags.Static).Invoke(null, new object[] { p });
            Assert.AreEqual(60, dp, 1e-9);
            Assert.AreEqual(10, Skills.At(Skills.SKILL["jx967"], 1).Buff.DodgePt.Value, 1e-9, "thành 1: +10 điểm");
            // Thiên Ý: Triêm Y cộng Thiên Hà; Tử Ý chỉ có đẩy lùi theo script server; Vô Song đủ cả ba
            var ty = Skills.At(Skills.SKILL["jx968"], 10).Buff; Assert.AreEqual(0.3, ty.InCut.Value, 1e-9); Assert.AreEqual(0.1, ty.KnockHurt.Value, 1e-9); Assert.AreEqual(90, ty.Dur, 1e-9);
            var tu = Skills.At(Skills.SKILL["jx969"], 10).Buff; Assert.AreEqual(0.1, tu.KnockHurt.Value, 1e-9); Assert.IsNull(tu.InCut); Assert.IsNull(tu.OutExt); Assert.AreEqual(120, tu.Dur, 1e-9);
            var vs = Skills.At(Skills.SKILL["jx970"], 10).Buff;
            Assert.AreEqual(60, vs.DodgePt.Value, 1e-9); Assert.AreEqual(0.3, vs.InCut.Value, 1e-9); Assert.AreEqual(0.1, vs.KnockHurt.Value, 1e-9); Assert.AreEqual(120, vs.Dur, 1e-9);
            // né điểm làm quái trượt nhiều hơn: chính xác gấp ba né thì trúng 75%, thêm nhiều điểm né thì xuống tới sàn 66% (Jx2Combat.HIT_MIN)
            var g2 = Test(); var p2 = g2.Player; var m = Foe(g2); double dr = p2.St.DodgeR; m.St.AccR = Math.Max(dr, 100) * 3;
            int Hits(Game gg) { int h = 0; for (int i = 0; i < 400; i++) { p2.Hp = p2.St.HpMax; gg.Events.Clear(); Hit(gg, m, p2); if (!gg.Events.Exists(e => e is MissEvent)) h++; } return h; }
            int h0 = Hits(g2);
            p2.Buffs.Add(new Buff { Id = "ne", T = 99, Dur = 99, Good = true, DodgePt = 5000 });
            Assert.Less(Hits(g2), h0, "thêm điểm né thì trúng ít hơn");
        }

        [Test]
        public void TamPhapNhuYKimDinhKeoDaiTangSuc()
        {
            // atkBuffT, defBuffT của tâm pháp Nga Mi Phật gia (+10 → +35%) nối vào thời gian tăng sức hỗ trợ tấn công, phòng thủ (ThuongHai.BuffTimeK)
            var g0 = Real("ngami", "jx8"); var b0 = ChienKhi(g0);
            var bd = Game.BookOfSkill("jx987"); Assert.IsNotNull(bd);
            var g = Real("ngami", "jx8"); Wear(g, bd.Id, 10); Assert.AreEqual(0.35, g.Player.St.AtkBuffT, 1e-9);
            var b = ChienKhi(g); Assert.AreEqual(b0.T.Value * 1.35, b.T.Value, 1e-6);
        }

        [Test]
        public void HoiPhongBacTrenGiuCoCheSoCap()
        {
            // Rà ở M4: script server của Hồi Phong Trảm Nhật Công giữ cơ chế của Hồi Phong Liệt Diệm (nộ khí quy ra tốc ra đòn), duy trì 1 → 12
            // giây thay 1 → 10, chiêu tán thêm hồi 1% sinh lực; không phải chiêu hồi máu theo lực đánh như mô hình chung đọc
            foreach (var id in new[] { "jx1296", "jx1456", "jx30253" })
            {
                var s = Skills.SKILL[id]; Assert.AreEqual("buff", s.Kind, id);
                var hi = Skills.At(s, 10); Assert.AreEqual(0.2, hi.Buff.Haste.Value, 1e-9, id); Assert.AreEqual(0.01, hi.Buff.HpRegenP.Value, 1e-9, id);
                Assert.AreEqual(16, hi.Buff.Dur, 1e-9, id); Assert.AreEqual(16, hi.Cd, 1e-9, id); Assert.AreEqual(9, Skills.At(s, 4).Buff.Dur, 1e-9, id);
            }
            Assert.AreEqual(14, Skills.At(Skills.SKILL["jx1202"], 10).Buff.Dur, 1e-9, "sơ cấp giữ nguyên");
        }

        [Test]
        public void TuLaCongGiamTiLePhong()
        {
            // 修罗功.lua: state_*_parmor_poi_dec 100 → 60 (thành 9) → 50, engine ghi là phần trăm giảm sát thương trực tiếp (tỉ lệ phòng)
            var s = Skills.SKILL["jx459"];
            Assert.AreEqual(-1.0, Skills.At(s, 1).Buff.PdefR.Value, 1e-9); Assert.AreEqual(-1.0, Skills.At(s, 1).Buff.MdefR.Value, 1e-9);
            Assert.AreEqual(-0.6, Skills.At(s, 9).Buff.PdefR.Value, 1e-9); Assert.AreEqual(-0.5, Skills.At(s, 10).Buff.MdefR.Value, 1e-9);
            Assert.AreEqual(0.5, Skills.At(s, 10).Buff.AtkP.Value, 1e-9, "công giữ nguyên");
            var g = Real(); Wear(g, 60, 10); var b = CastBuff(g, "jx459");
            Assert.AreEqual(-0.5, b.PdefR.Value, 1e-9); Assert.AreEqual(-0.5, b.MdefR.Value, 1e-9); Assert.AreEqual(10, b.T.Value, 1e-6);
            // phần âm chỉ hạ tỉ lệ phòng tới 0, không làm nhận thêm sát thương; phần dương cộng như cũ
            var rd = typeof(Game).GetMethod("RateDown", BindingFlags.NonPublic | BindingFlags.Static);
            double R(double r, double m) => (double)rd.Invoke(null, new object[] { r, m });
            Assert.AreEqual(0, R(0.3, -1), 1e-9); Assert.AreEqual(0.3, R(0.8, -0.5), 1e-9); Assert.AreEqual(-0.2, R(-0.2, -1), 1e-9); Assert.AreEqual(0.4, R(0.3, 0.1), 1e-9);
        }

        [Test]
        public void NguQuyChuaCoTacDung()
        {
            var s = Skills.SKILL["jx462"]; Assert.AreEqual("passive", s.Kind); Assert.AreEqual(0, s.Passive.Count);
            Assert.IsNotNull(s.LineOn); Assert.IsFalse(s.LineOn[0], "thẻ chiêu ghi chưa có tác dụng");
        }
    }
}
