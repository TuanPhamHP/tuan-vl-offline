// Dòng kích hoạt khi đánh trúng giảm phòng (chủ dự án chốt 29/12/2026 "sửa hết"): tách ngoại, nội và đúng lớp phòng của engine (tỉ lệ phòng,
// phần trăm điểm phòng, điểm phòng), dòng 63, 64 kích mỗi lần đánh trúng trong 10 giây, yếu quyết giảm phòng đúng loại, dòng kích hoạt của đồ
// chạy cho mọi phe mặc đồ (đồng đội, đấu thủ lôi đài đánh người chơi), đổi khóa cũ proc_defdown trong save. Bảng không lên git: máy chưa sinh
// bảng thì bỏ qua.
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
    public class DongKichHoatGiamPhongTests
    {
        const double DT = 0.05;
        [SetUp]
        public void Nap()
        {
            if (!Jx2Items.LoadDefault() || !Jx2Attrs.Loaded) Assert.Ignore("chưa có Jx2Data/items.tsv, attrs.tsv (chạy Tools/Jx2Gen/gen_items.py)");
        }
        [TearDown] public void Bo() => Jx2Items.LoadDefault();

        static readonly MethodInfo HIT = typeof(Game).GetMethod("Hit", BindingFlags.NonPublic | BindingFlags.Instance);
        static readonly MethodInfo APPLY = typeof(Game).GetMethod("ApplyProc", BindingFlags.NonPublic | BindingFlags.Instance);
        /// <summary>src đánh trúng dst một đòn thường rất nhẹ (hệ số 0,01, không chết)</summary>
        static void Hit(Game g, Actor src, Actor dst, SkillDef sd = null) => HIT.Invoke(g, new object[] { src, dst, 0.01, sd });
        static void Apply(Game g, ProcLine pr, Actor dst) => APPLY.Invoke(g, new object[] { pr, dst, null, null });
        /// <summary>Dòng kích hoạt của dòng id cấp n trên món cấp 60 (dòng chỉ một hiệu ứng)</summary>
        static ProcLine One(string id, int n = 5)
        {
            var l = new List<ProcLine>(); Jx2Attrs.AddProcs(Jx2Attrs.Line(Jx2Attrs.Get(id), n, 0.5, 60), l);
            Assert.AreEqual(1, l.Count, "dòng " + id); return l[0];
        }
        /// <summary>Nhẫn cấp 1 mang dòng id cấp n (không mẫu)</summary>
        static Item Ring(string id, int n = 5) => new Item { Id = 9001, Slot = "ring", Lvl = 1, Q = 1, Dur = 100, DurMax = 100, Affix = Jx2Attrs.Line(Jx2Attrs.Get(id), n, 0.5, 60) };
        /// <summary>Võ Đang Đạo Gia ở chế độ thử võ công (7 hình nhân quanh người)</summary>
        static Game Thu()
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 5);
            g.StartTest("vodang", "daogia"); g.Events.Clear(); return g;
        }
        static Actor Near(Game g, Actor a)
        {
            var m = g.Mobs.Where(x => x.Hp > 0 && x.Kind == "mob").OrderBy(x => (x.X - a.X) * (x.X - a.X) + (x.Y - a.Y) * (x.Y - a.Y)).First();
            m.St.DodgeR = 0; return m;
        }

        [Test]
        public void Dong63Va64TachNgoaiNoiKichMoiDon10Giay()
        {
            // Bảng server: dòng 63, 64 xác suất 500 (50%), 180 khung; chủ dự án chốt 100%, 10 giây. Dòng khác giữ xác suất server (61: 25%)
            Assert.AreEqual(1, Jx2Attrs.Get("63").Prob, 1e-12); Assert.AreEqual(1, Jx2Attrs.Get("64").Prob, 1e-12);
            Assert.AreEqual(0.25, Jx2Attrs.Get("61").Prob, 1e-12);
            var p63 = One("63"); var p64 = One("64");
            Assert.AreEqual("pdefrdown", p63.Kind, "ngoại phòng −x% của engine là tỉ lệ phòng ngoại công");
            Assert.AreEqual("mdefrdown", p64.Kind);
            foreach (var p in new[] { p63, p64 }) { Assert.AreEqual(1, p.Chance, 1e-12); Assert.AreEqual(10, p.Dur, 1e-9); Assert.Greater(p.V, 0, "trị là độ lớn, dương"); }
            // Thẻ đồ không còn ghi xác suất cho hai dòng này; dòng khác vẫn ghi
            foreach (var id in new[] { "63", "64" }) StringAssert.DoesNotContain("xác suất", Jx2Attrs.Lines(Jx2Attrs.Line(Jx2Attrs.Get(id), 5, 0.5, 60))[0]);
            StringAssert.Contains("xác suất 25%", Jx2Attrs.Lines(Jx2Attrs.Line(Jx2Attrs.Get("61"), 5, 0.5, 60))[0]);

            // Người chơi mặc nhẫn có dòng 63: mỗi đòn trúng hình nhân đều gắn giảm tỉ lệ ngoại phòng, nội phòng không đổi
            var g = Thu(); g.C.Equip["ring"] = Ring("63"); g.Refresh();
            var m = Near(g, g.Player); m.St.PdefP = 0.3; m.St.MdefP = 0.3;
            for (int i = 0; i < 8; i++)
            {
                m.Buffs.Clear(); Hit(g, g.Player, m);
                var b = m.Buffs.Find(x => x.Id == "gear:63:0");
                Assert.IsNotNull(b, "đòn " + (i + 1) + " không kích dòng 63");
                Assert.AreEqual("Giảm ngoại phòng", b.Name); Assert.AreEqual(-p63.V, b.PdefR ?? 0, 1e-12); Assert.AreEqual(10, b.Dur, 1e-9);
                Assert.IsTrue(b.MdefR == null && b.MdefP == null && b.Mdef == null && b.DefP == null && b.PdefP == null && b.Pdef == null, "dòng ngoại đụng tới nội phòng hay điểm phòng");
            }
            // Dòng 64 trên người chơi: chỉ giảm tỉ lệ nội phòng
            g.C.Equip["ring"] = Ring("64"); g.Refresh(); m.Buffs.Clear(); Hit(g, g.Player, m);
            var b64 = m.Buffs.Find(x => x.Id == "gear:64:0");
            Assert.IsNotNull(b64); Assert.AreEqual("Giảm nội phòng", b64.Name); Assert.Less(b64.MdefR ?? 0, 0);
            Assert.IsTrue(b64.PdefR == null && b64.PdefP == null && b64.DefP == null && b64.Pdef == null);
        }

        [Test]
        public void PhanTramDiemPhongVaDiemPhongDungLoai()
        {
            // "Tấn công khiến tổng ngoại phòng đối phương −x%" (382, *_parmor_per_dec): phần trăm phòng thủ trang bị, game nhân vào điểm phòng
            Assert.AreEqual("pdefdown", One("382").Kind); Assert.AreEqual("mdefdown", One("383").Kind);
            // "Tấn công khiến ngoại phòng đối phương −x" (61): điểm, đúng trị bảng chia 10 như engine (cấp 7: 60 + 6 × 40 = 300 → 30 điểm)
            var a61 = Jx2Attrs.Line(Jx2Attrs.Get("61"), 7, 1, 80);
            Assert.AreEqual("proc_pdefptdown", a61[0].K); Assert.AreEqual(30, a61[0].V, 1e-9);
            StringAssert.Contains("-30", Jx2Attrs.Lines(a61)[0]);
            Assert.AreEqual("mdefptdown", One("62").Kind);
            // Dòng 90 hai hiệu ứng (ngoại, nội) ra hai kích hoạt, mỗi cái đúng loại của nó
            var l90 = new List<ProcLine>(); Jx2Attrs.AddProcs(Jx2Attrs.Line(Jx2Attrs.Get("90"), 3, 0.5, 60), l90);
            CollectionAssert.AreEqual(new[] { "pdefrdown", "mdefrdown" }, l90.Select(x => x.Kind).ToArray());

            var g = Thu(); var m = Near(g, g.Player); double pd = m.St.Pdef, md = m.St.Mdef;
            Assert.Greater(pd, 0); Assert.Greater(md, 0);
            var p382 = One("382"); Apply(g, p382, m); var s = g.StNow(m);
            Assert.AreEqual(pd * (1 - p382.V), s.Pdef, 1e-9, "giảm phần trăm điểm ngoại phòng"); Assert.AreEqual(md, s.Mdef, 1e-9, "nội phòng không đổi");
            Assert.AreEqual("Giảm ngoại phòng", m.Buffs.Find(x => x.Id == "gear:382:0").Name);
            m.Buffs.Clear(); var p383 = One("383"); Apply(g, p383, m); s = g.StNow(m);
            Assert.AreEqual(pd, s.Pdef, 1e-9); Assert.AreEqual(md * (1 - p383.V), s.Mdef, 1e-9);
            m.Buffs.Clear(); var l61 = new List<ProcLine>(); Jx2Attrs.AddProcs(a61, l61); Apply(g, l61[0], m); s = g.StNow(m);
            // điểm phòng hiệu lực không dưới 0 như engine (vòng V6 docs/thiet-ke/co-che-lech-29-12.md)
            Assert.AreEqual(System.Math.Max(0, pd - 30), s.Pdef, 1e-9); Assert.AreEqual(md, s.Mdef, 1e-9);
            m.Buffs.Clear(); Apply(g, One("62", 7), m); s = g.StNow(m);
            Assert.AreEqual(pd, s.Pdef, 1e-9); Assert.Less(s.Mdef, md);
            // Tỉ lệ phòng (63, 64) chỉ đụng tỉ lệ đúng loại
            m.Buffs.Clear(); Apply(g, One("63"), m); Assert.Less(m.Buffs[0].PdefR ?? 0, 0); Assert.IsNull(m.Buffs[0].MdefR);
        }

        [Test]
        public void YeuQuyetGiamNgoaiPhongKhongDungNoiPhong()
        {
            if (!Jx2Books.LoadDefault()) Assert.Ignore("chưa có Jx2Data/books.tsv, jue.tsv (chạy Tools/Jx2Gen/gen_books.py)");
            // Nhiên Mộc Đao quyết (6): "Khiến đối phương giảm 25%* phòng thủ ngoại công trong 10 giây" (state_physical_parmor_per_dec)
            var jd = Jx2Books.Jue(6); Assert.IsNotNull(jd);
            Assert.IsTrue(jd.Fx.Any(e => e.Magic == "state_physical_parmor_per_dec"));
            var br = Skills.BRANCHES.Find(b => b.Id == jd.Branch); Assert.IsNotNull(br, "nhánh " + jd.Branch);
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 5); g.StartTest(br.Sect, br.Id); g.Events.Clear();
            string sk = "jx" + jd.Fx.First(e => e.Magic == "state_physical_parmor_per_dec").Skill;
            if (!(g.C.Skills[sk] > 0)) g.C.Skills[sk] = 10;
            var bk = Jx2Books.BOOKS.First(b => b.Route == jd.Route);
            var book = g.GainBook(bk.Id); Assert.IsNotNull(book); g.BookEquip(book.Id); book.Pg = 4; for (int i = 0; i < book.S.Count; i++) book.S[i] = 100;
            g.GainJue(6); Assert.IsTrue(g.JueInsert(6), g.JueWhy(6)); g.Refresh();
            var m = Near(g, g.Player); double pd = m.St.Pdef, md = m.St.Mdef;
            Buff b = null;
            for (int i = 0; i < 40 && b == null; i++) { Hit(g, g.Player, m, Skills.SKILL[sk]); b = m.Buffs.Find(x => x.Id.StartsWith("gear:jue6:")); }
            Assert.IsNotNull(b, "yếu quyết chưa kích");
            Assert.AreEqual("Giảm ngoại phòng", b.Name); Assert.Less(b.PdefP ?? 0, 0);
            Assert.IsTrue(b.MdefP == null && b.DefP == null && b.Mdef == null && b.MdefR == null, "yếu quyết ngoại đụng tới nội phòng");
            var s = g.StNow(m); Assert.Less(s.Pdef, pd); Assert.AreEqual(md, s.Mdef, 1e-9);
        }

        [Test]
        public void ToaiTienQuyetGiamNgoaiPhong6GiayVaTangCong()
        {
            if (!Jx2Books.LoadDefault()) Assert.Ignore("chưa có Jx2Data/books.tsv, jue.tsv (chạy Tools/Jx2Gen/gen_books.py)");
            // Chủ dự án 02/01/2027 (Jx2Books.JUE_OVER): ngoại phòng đối phương giảm 25%* trong 6 giây, Dương Gia Toái Kim Tiễn lực công +15%*
            var jd = Jx2Books.Jue(138); Assert.IsNotNull(jd); StringAssert.Contains("ngoại phòng", jd.Text); StringAssert.Contains("6 giây", jd.Text);
            Assert.AreEqual(3, jd.Fx.Count); Assert.IsTrue(jd.Fx.All(Game.JueLive), "mọi hiệu ứng có tác dụng");
            Assert.IsFalse(jd.Fx.Any(e => e.Magic == "state_physical_def_point_dec"), "bỏ giảm điểm ngoại phòng");
            var br = Skills.BRANCHES.Find(b => b.Id == jd.Branch); Assert.IsNotNull(br, "nhánh " + jd.Branch);
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 5); g.StartTest(br.Sect, br.Id); g.Events.Clear();
            const string sk = "jx741"; if (!(g.C.Skills[sk] > 0)) g.C.Skills[sk] = 10;
            var bk = Jx2Books.BOOKS.First(b => b.Route == jd.Route);
            var book = g.GainBook(bk.Id); Assert.IsNotNull(book); g.BookEquip(book.Id); book.Pg = 4; for (int i = 0; i < book.S.Count; i++) book.S[i] = 100;
            g.Refresh(); double coef0 = g.SkillAt(sk).Coef;
            g.GainJue(138); Assert.IsTrue(g.JueInsert(138), g.JueWhy(138)); g.Refresh();
            Assert.AreEqual(coef0 * 1.15, g.SkillAt(sk).Coef, coef0 * 1e-6, "lực công Toái Kim Tiễn +15% ở dòng hỗ trợ 100%");
            var m = Near(g, g.Player); double pd = m.St.Pdef, md = m.St.Mdef;
            Buff b = null;
            for (int i = 0; i < 40 && b == null; i++) { Hit(g, g.Player, m, Skills.SKILL[sk]); b = m.Buffs.Find(x => x.Id.StartsWith("gear:jue138:")); }
            Assert.IsNotNull(b, "yếu quyết chưa kích");
            Assert.AreEqual("Giảm ngoại phòng", b.Name); Assert.Less(b.PdefP ?? 0, 0); Assert.AreEqual(6, b.Dur, 1e-6, "6 giây");
            Assert.IsTrue(b.MdefP == null && b.Mdef == null && b.MdefR == null, "không đụng nội phòng");
            var st = g.StNow(m); Assert.Less(st.Pdef, pd); Assert.AreEqual(md, st.Mdef, 1e-9);
        }

        static string FieldFor(double lv)
        {
            foreach (var m in World.MAPS)
                if (World.Open(m.Id) && m.Town != true && m.Camps != null && m.Camps.Count > 0 && m.Min <= lv && lv <= m.Max) return m.Id;
            return null;
        }

        [Test]
        public void DongDoiMacDoCoDongKichHoat()
        {
            var c = Chars.NewChar("Thiếu hiệp", new NewLook { Gender = "nam" }, BotConfig.DefaultBot(), Economy.SIM_EPOCH + 13 * 3600e3);
            c.Lvl = 50; var g = new Game(c, 3); g.Tick(DT); g.Enter(FieldFor(50));
            var bd = Bots.ALL.First(x => x.Sect == "duonggia" && x.Branch == "jx17");
            Assert.IsTrue(g.InviteById(bd.Id), g.InviteBlock(bd.Id));
            var al = g.Allies.First(x => g.AllyDef(x) == bd);
            g.AllyChar(al).Equip["ring"] = Ring("63");
            Assert.GreaterOrEqual(g.ProcCount(al), 1, "đồng đội mặc đồ có dòng kích hoạt");
            var m = Near(g, al);
            Hit(g, al, m);
            var b = m.Buffs.Find(x => x.Id == "gear:63:0");
            Assert.IsNotNull(b, "đồng đội đánh trúng quái mà dòng kích hoạt của đồ không chạy");
            Assert.AreEqual(al.Id, b.Src); Assert.Less(b.PdefR ?? 0, 0);
            // Người không mặc đồ (quái) không có dòng kích hoạt
            Assert.AreEqual(0, g.ProcCount(m));
        }

        [Test]
        public void DauThuDanhNguoiChoiThiNguoiChoiDinh()
        {
            var c = Chars.SimChar("Đấu sĩ", BotConfig.DefaultBot(), "tho"); c.Lvl = 30; c.Fame = 300; c.Side = Points.SIDE_TONG;
            var g = new Game(c, 11); g.Refresh();
            Assert.IsTrue(g.StartDuel(1)); var foe = g.Mobs.Find(x => x.Id == g.Duel.MobId); Assert.IsNotNull(foe);
            g.Duel.Char.Equip["ring"] = Ring("64");
            g.Player.St.DodgeR = 0;
            Hit(g, foe, g.Player);
            var b = g.Player.Buffs.Find(x => x.Id == "gear:64:0");
            Assert.IsNotNull(b, "đấu thủ đánh trúng người chơi mà dòng kích hoạt của đồ nó mặc không chạy");
            Assert.AreEqual("Giảm nội phòng", b.Name); Assert.Less(b.MdefR ?? 0, 0); Assert.AreEqual(foe.Id, b.Src);
        }

        [Test]
        public void DoiKhoaCuTrongSave()
        {
            // Món lưu trước 29/12/2026: khóa gộp proc_defdown, dòng 63 trị âm (lỗi dấu của MAGIC), dòng điểm 61 lưu phần theo đường cong
            var list = new List<Affix>
            {
                new Affix { K = "proc_defdown", V = -0.08, J = "63", L = 5 },
                new Affix { K = "proc_defdown", V = 0.05, J = "61", L = 7 },
            };
            // Chưa đổi: AddProcs vẫn lấy kiểu theo loại hiệu ứng của dòng, trị theo độ lớn
            var l = new List<ProcLine>(); Jx2Attrs.AddProcs(list, l);
            Assert.AreEqual("pdefrdown", l[0].Kind); Assert.AreEqual(0.08, l[0].V, 1e-12); Assert.AreEqual("pdefptdown", l[1].Kind);
            Assert.AreEqual(2, Jx2Attrs.ToProcKinds(list, 80));
            Assert.AreEqual("proc_pdefrdown", list[0].K); Assert.AreEqual(0.08, list[0].V, 1e-12);
            // Điểm: rv = 0,05 × 300 ÷ (0,03 + 80 × 0,001) rồi chia 10
            Assert.AreEqual("proc_pdefptdown", list[1].K); Assert.AreEqual(System.Math.Round(0.05 * 300 / 0.11 / 10, 2), list[1].V, 1e-9);
            Assert.AreEqual(0, Jx2Attrs.ToProcKinds(list, 80), "đổi một lần");

            // Nạp save: đồ mặc mang khóa cũ đổi một lần, đánh dấu trong Mats
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); c.Lvl = 60; c.Mats[Game.K_DONG_RAW] = 1; c.Mats[Game.K_DONG_RAW2] = 1;
            var t = Jx2Items.ALL.FirstOrDefault(x => x.Slot == "ring" && x.Set == 0 && x.Lvl <= 60); Assert.IsNotNull(t);
            var it = Items.FromTpl(t, 77, c.Sect); it.Affix = new List<Affix> { new Affix { K = "proc_defdown", V = -0.08, J = "64", L = 5 } };
            c.Equip["ring"] = it;
            var g = new Game(c, 5);
            Assert.AreEqual("proc_mdefrdown", g.C.Equip["ring"].Affix[0].K); Assert.AreEqual(0.08, g.C.Equip["ring"].Affix[0].V, 1e-12);
            Assert.AreEqual(1, g.C.Mats[Game.K_DONG_PROC], 1e-12);
        }
    }
}
