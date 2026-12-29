// Yếu quyết có Time −1 (theo trạng thái của chiêu) và Rate −1 (đi theo hiệu ứng đã kích trước nó), vòng V5 của docs/thiet-ke/co-che-lech-29-12.md
// (hàm 868b00 của server; docs/thiet-ke/jx2-yeu-quyet-mat-tich.md mục 2.11): Khất Thảo quyết vào tăng sức Khất Thiên Thảo Địa, Tạ Giáp quyết lâu
// bằng hiệu ứng xấu của Bá Vương Tạ Giáp, Túy Điệp chỉ choáng khi tăng sức còn, hai hiệu ứng của Kim Cang yếu quyết và Bí kiếp Hương Cổ cùng kích
// một lần gieo và chỉ khi đang có tăng sức của chiêu; người chơi ảo có cùng kết quả.
using System;
using System.Collections;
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
    public class YeuQuyetTheoChieuTests
    {
        const BindingFlags NP = BindingFlags.NonPublic | BindingFlags.Instance;
        static readonly MethodInfo HIT = typeof(Game).GetMethod("Hit", NP);
        static readonly MethodInfo CAST = typeof(Game).GetMethod("JueCast", NP);
        static readonly MethodInfo JUEHIT = typeof(Game).GetMethod("JueHit", NP);
        static readonly MethodInfo PKJUEHIT = typeof(Game).GetMethod("PkJueHit", NP);
        static readonly MethodInfo PKNEW = typeof(Game).GetMethod("PkNew", NP);
        static readonly MethodInfo PKJUE = typeof(Game).GetMethod("PkJue", NP);
        static readonly MethodInfo PKKIT = typeof(Game).GetMethod("PkKit", NP);
        static readonly Type JP = typeof(Game).GetNestedType("JueProc", BindingFlags.NonPublic);

        static void Can() { if (!Jx2Books.LoadDefault()) Assert.Ignore("chưa có Jx2Data/books.tsv, jue.tsv (chạy Tools/Jx2Gen/gen_books.py)"); }
        static Game Thu(string sect, string branch)
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 5);
            g.StartTest(sect, branch); g.Events.Clear(); return g;
        }
        /// <summary>Mang một cuốn của lưu phái yếu quyết id (đủ 4 trang, bốn dòng hỗ trợ bằng s) rồi khảm id</summary>
        static void Kham(Game g, double id, double s = 100)
        {
            var jd = Jx2Books.Jue(id); var bk = Jx2Books.BOOKS.First(b => b.Route == jd.Route);
            var book = g.BookWorn; if (book == null || Jx2Books.Book(book.N).Route != jd.Route) { book = g.GainBook(bk.Id); Assert.IsTrue(g.BookEquip(book.Id), g.BookWhy(book)); }
            book.Pg = 4; for (int i = 0; i < book.S.Count; i++) book.S[i] = s;
            g.GainJue(id); Assert.IsTrue(g.JueInsert(id), g.JueWhy(id)); g.Refresh();
        }
        static double Hl(Game g, int type, double v) => Math.Truncate(v * g.JueS(type) / 100) / 100;
        static Actor Near(Game g, Actor a) =>
            g.Mobs.Where(x => x.Hp > 0 && x.Kind == "mob").OrderBy(x => (x.X - a.X) * (x.X - a.X) + (x.Y - a.Y) * (x.Y - a.Y)).First();
        static (PkMind k, List<SkillDef> kit) Ao(Game g, Actor a, string sect, string branch, params (string id, double lv)[] sk)
        {
            var c = Chars.SimChar("Ảo", BotConfig.DefaultBot()); c.Sect = sect; c.Branch = branch; c.Lvl = 60;
            c.Skills = new JsMap<double>(); foreach (var (id, lv) in sk) c.Skills[id] = lv;
            var st = Chars.CalcStats(c);
            var k = (PkMind)PKNEW.Invoke(g, new object[] { a, c }); PKJUE.Invoke(g, new object[] { k, c, st, 2 });
            var kit = (List<SkillDef>)PKKIT.Invoke(g, new object[] { k, c, sect, branch, 60.0, false });
            a.St = st; a.Hp = st.HpMax; return (k, kit);
        }

        /// <summary>Hiệu ứng kích (JueProc) của người chơi hay người chơi ảo có ProcLine.Id chứa key</summary>
        static List<object> Procs(object list, string key) =>
            ((IEnumerable)list).Cast<object>().Where(o => ((ProcLine)JP.GetField("P").GetValue(o)).Id?.Contains(key) == true).ToList();
        static object Mine(Game g) => typeof(Game).GetField("jueProcs", NP).GetValue(g);
        static object Bot(PkMind k) => typeof(PkMind).GetField("JueProcs", NP).GetValue(k);
        static T F<T>(object jp, string name) => (T)JP.GetField(name).GetValue(jp);
        static void Tang(Actor a, SkillDef sd) { var b = sd.Buff.Clone(); b.Id = sd.Id; b.Name = sd.Name; b.T = b.Dur; a.Buffs.Add(b); }

        [Test]
        public void KhatThaoQuyetLauBangTangSuc()
        {
            Can();
            // Dòng 82: Khất Thiên Thảo Địa (117, tăng sức tự thân 300 giây) thêm tỷ lệ phòng ngoại, nội 75%*, đối tượng bản thân, Time −1
            var jd = Jx2Books.Jue(82); Assert.AreEqual("Khất Thảo quyết", jd.Name);
            var sk = Skills.SKILL["jx117"]; Assert.AreEqual("buff", sk.Kind);
            var g = Thu(sk.Sect, sk.Branch); Kham(g, 82);
            double hl = Hl(g, jd.Type, 75); Assert.AreEqual(0.75, hl, 1e-9);
            var sd = g.SkillAt("jx117"); var goc = Skills.At(sk, g.C.Skills["jx117"]);
            Assert.AreEqual((goc.Buff.PdefR ?? 0) + hl, sd.Buff.PdefR ?? 0, 1e-9, "tỷ lệ ngoại phòng vào tăng sức của chiêu");
            Assert.AreEqual((goc.Buff.MdefR ?? 0) + hl, sd.Buff.MdefR ?? 0, 1e-9, "tỷ lệ nội phòng vào tăng sức của chiêu");
            Assert.AreEqual(goc.Buff.Dur, sd.Buff.Dur, 1e-9, "lâu đúng bằng tăng sức (300 giây), trước là buff riêng 5 giây");
            Assert.AreEqual(300, sd.Buff.Dur, 1e-9);
            Assert.AreEqual(goc.Buff.PdefR, Skills.At(sk, g.C.Skills["jx117"]).Buff.PdefR, "không sửa bảng chiêu gốc");
            Assert.AreEqual(0, Procs(Mine(g), "jue82:").Count, "không còn hiệu ứng ra chiêu 5 giây");
            CAST.Invoke(g, new object[] { "jx117" }); Assert.IsFalse(g.Player.Buffs.Exists(b => b.Id.StartsWith("proc:jue82")));
            StringAssert.Contains("ngoại phòng", g.JueNote("jx117"));
            // Người chơi ảo chỉ học Khất Thiên Thảo Địa: khảm Khất Thảo quyết, tăng sức trong bộ chiêu có cùng tỷ lệ phòng
            var a = Near(g, g.Player); var (k, kit) = Ao(g, a, sk.Sect, sk.Branch, ("jx117", 6));
            CollectionAssert.Contains(k.Jues, "Khất Thảo quyết");
            var ak = kit.First(s => s.Id == "jx117"); var g6 = Skills.At(sk, 6);
            Assert.AreEqual((g6.Buff.PdefR ?? 0) + 0.75, ak.Buff.PdefR ?? 0, 1e-9); Assert.AreEqual((g6.Buff.MdefR ?? 0) + 0.75, ak.Buff.MdefR ?? 0, 1e-9);
            Assert.AreEqual(g6.Buff.Dur, ak.Buff.Dur, 1e-9);
        }

        [Test]
        public void ThongTyNguLinhVaoTangSuc()
        {
            Can();
            // Thông Tý quyết (72): mục tiêu của tăng sức Thông Tý Quyền là chính người thi triển, tăng công 10%* theo tăng sức (trước không có tác dụng)
            var sk = Skills.SKILL["jx105"]; var g = Thu(sk.Sect, sk.Branch); Kham(g, 72);
            var goc = Skills.At(sk, g.C.Skills["jx105"]);
            Assert.AreEqual((goc.Buff.AtkP ?? 0) + Hl(g, Jx2Books.Jue(72).Type, 10), g.SkillAt("jx105").Buff.AtkP ?? 0, 1e-9);
            // Yêu quyết Ngũ Linh Quy Nguyên (206): trước hiện mờ
            Assert.IsTrue(Jx2Books.Jue(206).Fx.All(Game.JueLive));
        }

        [Test]
        public void TaGiapQuyetLauBangHieuUngXau()
        {
            Can();
            // Tạ Giáp quyết (86): Bá Vương Tạ Giáp đánh trúng giảm điểm phòng ngoại, nội 250 theo trạng thái của chiêu (trước 2 giây)
            var sk = Skills.SKILL["jx121"]; var g = Thu(sk.Sect, sk.Branch); Kham(g, 86);
            double d = g.SkillAt("jx121").Debuff.Dur; Assert.Greater(d, 2);
            var ps = Procs(Mine(g), "jue86:"); Assert.AreEqual(2, ps.Count);
            foreach (var jp in ps) { Assert.AreEqual(d, F<ProcLine>(jp, "P").Dur, 1e-9); Assert.AreEqual("jx121", F<string>(jp, "Skill")); }
            var p = g.Player; var m = Near(g, p); m.Buffs.Clear(); m.St.DodgeR = 0; m.St.HpMax = 1e12; m.Hp = 1e12;
            HIT.Invoke(g, new object[] { p, m, 0.01, g.SkillAt("jx121") });
            var b = m.Buffs.Find(x => x.Id == "gear:jue86:state_physical_def_point_dec"); Assert.IsNotNull(b);
            Assert.AreEqual(d, b.Dur, 1e-9); Assert.AreEqual(-Hl(g, Jx2Books.Jue(86).Type, 250) * 100, b.Pdef ?? 0, 1e-9);
            // Người chơi ảo: cùng thời gian của chiêu ở cấp nó học
            var a = m; var (k, _) = Ao(g, a, sk.Sect, sk.Branch, ("jx121", 6));
            CollectionAssert.Contains(k.Jues, "Tạ Giáp quyết");
            foreach (var jp in Procs(Bot(k), "jue86:")) Assert.AreEqual(Skills.At(sk, 6).Debuff.Dur, F<ProcLine>(jp, "P").Dur, 1e-9);
        }

        [Test]
        public void TuyDiepChiChoangKhiCoTangSuc()
        {
            Can();
            // Túy Điệp (78): mọi đòn 8%* choáng, gắn vào tăng sức Túy Điệp (Time −1): chỉ khi tăng sức còn
            var sk = Skills.SKILL["jx111"]; var g = Thu(sk.Sect, sk.Branch); Kham(g, 78);
            var ps = Procs(Mine(g), "jue78:"); Assert.AreEqual(1, ps.Count);
            Assert.AreEqual("jx111", F<string>(ps[0], "Need")); Assert.IsNull(F<string>(ps[0], "Skill"));
            var p = g.Player; var m = Near(g, p); p.Buffs.Clear();
            int Choang(int n) { int c = 0; for (int i = 0; i < n; i++) { m.Buffs.Clear(); JUEHIT.Invoke(g, new object[] { m, "ngoai", "hit", "jx110" }); if (m.Buffs.Exists(b => b.Id == "gear:jue78:state_vertigo_attack")) c++; } m.Buffs.Clear(); return c; }
            Assert.AreEqual(0, Choang(500), "không có tăng sức thì không choáng");
            Tang(p, g.SkillAt("jx111"));
            Assert.That(Choang(3000), Is.InRange(3000 * 0.08 - 60, 3000 * 0.08 + 60), "có tăng sức thì khoảng 8% đòn choáng");
        }

        [Test]
        public void KimCangYeuQuyetHaiHieuUngCungKich()
        {
            Can();
            // Kim Cang yếu quyết (25): bị công kích 30%* trong 2 giây tỷ lệ nội phòng +15%, ngoại phòng +25%; hiệu ứng ngoại phòng có Rate −1
            var jd = Jx2Books.Jue(25); Assert.AreEqual(-1, jd.Fx[1].Rate);
            var sk = Skills.SKILL["jx50"]; var g = Thu(sk.Sect, sk.Branch); Kham(g, 25);
            var ps = Procs(Mine(g), "jue25:"); Assert.AreEqual(2, ps.Count);
            var noi = ps.First(o => F<ProcLine>(o, "P").Id.EndsWith("magic_parmor_poi_add")); var ngoai = ps.First(o => F<ProcLine>(o, "P").Id.EndsWith("physical_parmor_poi_add"));
            Assert.IsFalse(F<bool>(noi, "Follow")); Assert.IsTrue(F<bool>(ngoai, "Follow"), "Rate −1 đi theo hiệu ứng trước");
            Assert.AreEqual(0.30, F<ProcLine>(noi, "P").Chance, 1e-9); Assert.AreEqual("jx50", F<string>(ngoai, "Need"));
            Assert.AreEqual(2, F<ProcLine>(ngoai, "P").Dur, 1e-9);
            var p = g.Player; var m = Near(g, p); p.Buffs.Clear();
            const string N = "proc:jue25:state_magic_parmor_poi_add", G = "proc:jue25:state_physical_parmor_poi_add";
            (int noi, int ngoai, int lech) Bi(int n)
            {
                int a = 0, b = 0, c = 0;
                for (int i = 0; i < n; i++)
                {
                    p.Buffs.RemoveAll(x => x.Id.StartsWith("proc:jue25")); JUEHIT.Invoke(g, new object[] { m, "ngoai", "hurt", null });
                    bool x1 = p.Buffs.Exists(x => x.Id == N), x2 = p.Buffs.Exists(x => x.Id == G); if (x1) a++; if (x2) b++; if (x1 != x2) c++;
                }
                return (a, b, c);
            }
            Assert.AreEqual((0, 0, 0), Bi(500), "không có tăng sức Kim Cang Bất Hoại thì không kích");
            Tang(p, g.SkillAt("jx50"));
            var r = Bi(3000);
            Assert.AreEqual(0, r.lech, "hai hiệu ứng cùng kích hay cùng không");
            Assert.That(r.noi, Is.InRange(3000 * 0.3 - 90, 3000 * 0.3 + 90), "khoảng 30% lần bị đánh");
            Assert.AreEqual(0.25, F<ProcLine>(ngoai, "P").Buff.PdefR ?? 0, 1e-9, "trị cố định (cờ 1) 25%");
            // Người chơi ảo chỉ học Kim Cang Bất Hoại: cùng luật
            var (k, kit) = Ao(g, m, sk.Sect, sk.Branch, ("jx50", 6));
            CollectionAssert.Contains(k.Jues, "Kim Cang yếu quyết");
            var bp = Procs(Bot(k), "jue25:"); Assert.AreEqual(2, bp.Count); Assert.IsTrue(bp.Any(o => F<bool>(o, "Follow")));
            Tang(m, kit.First(s => s.Id == "jx50"));
            int na = 0, lech = 0;
            for (int i = 0; i < 3000; i++)
            {
                m.Buffs.RemoveAll(x => x.Id.StartsWith("proc:jue25")); PKJUEHIT.Invoke(g, new object[] { m, k, p, "ngoai", "hurt", null });
                bool x1 = m.Buffs.Exists(x => x.Id == N), x2 = m.Buffs.Exists(x => x.Id == G); if (x1) na++; if (x1 != x2) lech++;
            }
            Assert.AreEqual(0, lech, "người chơi ảo: hai hiệu ứng cùng kích");
            Assert.That(na, Is.InRange(3000 * 0.3 - 90, 3000 * 0.3 + 90));
        }

        [Test]
        public void HuongCoHaiHieuUngCungKich()
        {
            Can();
            // Bí kiếp Hương Cổ (162): bị công kích 35%* tăng ngoại phòng 20%, nội phòng 20%; hiệu ứng nội phòng có Rate −1
            var sk = Skills.SKILL["jx357"]; var g = Thu(sk.Sect, sk.Branch); Kham(g, 162);
            var ps = Procs(Mine(g), "jue162:"); Assert.AreEqual(2, ps.Count);
            Assert.AreEqual(1, ps.Count(o => F<bool>(o, "Follow")));
            var p = g.Player; var m = Near(g, p); p.Buffs.Clear(); Tang(p, g.SkillAt("jx357"));
            int n = 0;
            for (int i = 0; i < 2000; i++)
            {
                p.Buffs.RemoveAll(x => x.Id.StartsWith("proc:jue162")); JUEHIT.Invoke(g, new object[] { m, "ngoai", "hurt", null });
                bool x1 = p.Buffs.Exists(x => x.Id == "proc:jue162:state_physical_parmor_poi_add"), x2 = p.Buffs.Exists(x => x.Id == "proc:jue162:state_magic_parmor_poi_add");
                Assert.AreEqual(x1, x2); if (x1) n++;
            }
            Assert.That(n, Is.InRange(2000 * 0.35 - 80, 2000 * 0.35 + 80));
        }
    }
}
