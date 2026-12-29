// Yếu quyết bỏ qua phòng ngự, bỏ qua né tránh có đối tượng là mục tiêu của chiêu (docs/thiet-ke/co-che-lech-29-12.md mục 4, vòng V3): Tâm Nhãn
// quyết vào tăng sức Tâm Nhãn, Thu Minh quyết thành chỉ số thường trực, Bá Hoàng Đoạn vào các đòn của chiêu; người chơi ảo có cùng hiệu ứng;
// hiệu ứng lên mục tiêu của yếu quyết chạy cả khi PK và cho người chơi ảo; tăng phòng ngự poi_add là tỷ lệ phòng đúng loại; dòng chỉnh chiêu
// state_physical_parmor_per_dec_no_ignore giảm phần trăm điểm ngoại phòng.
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
    public class YeuQuyetBoQuaTests
    {
        const BindingFlags NP = BindingFlags.NonPublic | BindingFlags.Instance;
        static readonly MethodInfo HIT = typeof(Game).GetMethod("Hit", NP);
        static readonly MethodInfo CAST = typeof(Game).GetMethod("JueCast", NP);
        static readonly MethodInfo PKNEW = typeof(Game).GetMethod("PkNew", NP);
        static readonly MethodInfo PKJUE = typeof(Game).GetMethod("PkJue", NP);
        static readonly MethodInfo PKKIT = typeof(Game).GetMethod("PkKit", NP);

        static void Can() { if (!Jx2Books.LoadDefault()) Assert.Ignore("chưa có Jx2Data/books.tsv, jue.tsv (chạy Tools/Jx2Gen/gen_books.py)"); }
        static Game Thu(string sect, string branch)
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 5);
            g.StartTest(sect, branch); g.Events.Clear(); return g;
        }
        /// <summary>Mang một cuốn của lưu phái yếu quyết id (đủ 4 trang, bốn dòng hỗ trợ bằng s) rồi khảm id</summary>
        static Book Kham(Game g, double id, double s = 100)
        {
            var jd = Jx2Books.Jue(id); var bk = Jx2Books.BOOKS.First(b => b.Route == jd.Route);
            var book = g.BookWorn; if (book == null || Jx2Books.Book(book.N).Route != jd.Route) { book = g.GainBook(bk.Id); Assert.IsTrue(g.BookEquip(book.Id), g.BookWhy(book)); }
            book.Pg = 4; for (int i = 0; i < book.S.Count; i++) book.S[i] = s;
            g.GainJue(id); Assert.IsTrue(g.JueInsert(id), g.JueWhy(id)); g.Refresh(); return book;
        }
        /// <summary>Hiệu lực trị gốc v theo dòng hỗ trợ type của cuốn đang mang (hàm 8682da: trunc(v × S / 100)), ra phần</summary>
        static double Hl(Game g, int type, double v) => Math.Truncate(v * g.JueS(type) / 100) / 100;
        static Actor Near(Game g, Actor a) =>
            g.Mobs.Where(x => x.Hp > 0 && x.Kind == "mob").OrderBy(x => (x.X - a.X) * (x.X - a.X) + (x.Y - a.Y) * (x.Y - a.Y)).First();

        /// <summary>
        /// Người chơi ảo: actor a mang nhân vật nhánh sect/branch chỉ học các chiêu cho sẵn, mật tịch hạng 2 (FighterBuild.TIERS: dòng hỗ trợ 100,
        /// 4 trang), dựng như lúc hiện thân (PkNew, PkJue, PkKit)
        /// </summary>
        static (PkMind k, List<SkillDef> kit) Ao(Game g, Actor a, string sect, string branch, params (string id, double lv)[] sk)
        {
            var c = Chars.SimChar("Ảo", BotConfig.DefaultBot()); c.Sect = sect; c.Branch = branch; c.Lvl = 60;
            c.Skills = new JsMap<double>(); foreach (var (id, lv) in sk) c.Skills[id] = lv;
            var st = Chars.CalcStats(c);
            var k = (PkMind)PKNEW.Invoke(g, new object[] { a, c }); PKJUE.Invoke(g, new object[] { k, c, st, 2 });
            var kit = (List<SkillDef>)PKKIT.Invoke(g, new object[] { k, c, sect, branch, 60.0, false });
            a.St = st; a.Hp = st.HpMax; return (k, kit);
        }
        static int Procs(PkMind k) => ((ICollection)typeof(PkMind).GetField("JueProcs", NP).GetValue(k)).Count;

        /// <summary>src đánh dst n đòn nhẹ (chiêu sd), đếm số đòn trượt</summary>
        static int Truot(Game g, Actor src, Actor dst, int n, SkillDef sd = null)
        {
            dst.St.HpMax = 1e12; dst.Hp = 1e12; int miss = 0;
            for (int i = 0; i < n; i++) { g.Events.Clear(); HIT.Invoke(g, new object[] { src, dst, 0.01, sd }); if (g.Events.Any(e => e is MissEvent)) miss++; }
            g.Events.Clear(); return miss;
        }

        [Test]
        public void TamNhanQuyetVaoTangSucTamNhan()
        {
            Can();
            // Dòng 33: "Tâm Nhãn: Bỏ qua phòng thủ của đối phương 10%*", đối tượng mục tiêu của chiêu 60 (tăng sức tự thân), theo thời gian chiêu
            var jd = Jx2Books.Jue(33); Assert.AreEqual("Tâm Nhãn quyết", jd.Name);
            Assert.IsTrue(jd.Fx.All(Game.JueLive), "Tâm Nhãn quyết phải có tác dụng (trước hiện mờ)");
            Assert.AreEqual((2, 2), Game.JueCover(jd));
            var sk = Skills.SKILL["jx60"]; var g = Thu("duongmon", sk.Branch);
            Assert.IsNull(g.SkillAt("jx60").Buff.Pen, "chưa khảm thì tăng sức không có bỏ qua phòng ngự");
            Kham(g, 33);
            var sd = g.SkillAt("jx60"); double hl = Hl(g, jd.Type, 10);
            Assert.AreEqual(0.10, hl, 1e-9, "dòng hỗ trợ 100 cho 10%");
            Assert.AreEqual(hl, sd.Buff.Pen ?? 0, 1e-9, "tăng sức Tâm Nhãn mang bỏ qua phòng ngự theo dòng hỗ trợ");
            Assert.AreEqual(Skills.At(sk, g.C.Skills["jx60"]).Buff.Dur, sd.Buff.Dur, 1e-9, "hết cùng tăng sức (180 giây)");
            Assert.IsNull(Skills.At(sk, g.C.Skills["jx60"]).Buff.Pen, "không sửa bảng chiêu gốc");
            StringAssert.Contains("bỏ qua phòng ngự", g.JueNote("jx60"));
            // Dòng hỗ trợ 200 cho 20%
            var book = g.BookWorn; for (int i = 0; i < book.S.Count; i++) book.S[i] = 200; g.Refresh();
            Assert.AreEqual(Hl(g, jd.Type, 10), g.SkillAt("jx60").Buff.Pen ?? 0, 1e-9); Assert.AreEqual(0.20, g.SkillAt("jx60").Buff.Pen ?? 0, 1e-9);
            // Chưa học Tâm Nhãn thì không có
            g.C.Skills["jx60"] = 0; g.Refresh(); Assert.IsNull(g.JueNote("jx60"));
        }

        [Test]
        public void TamNhanBoQuaPhongNguKhiDanh()
        {
            Can();
            var g = Thu("duongmon", Skills.SKILL["jx60"].Branch); Kham(g, 33);
            var p = g.Player; var m = Near(g, p);
            m.St.DodgeR = 0; m.St.PdefP = 0.9; m.St.MdefP = 0.9; m.St.Pdef = 50; m.St.Mdef = 50; m.St.HalfDmg = 0; m.St.IgnIgnDef = 0;
            m.St.HpMax = 1e12; m.Hp = 1e12; m.Lvl = p.Lvl; p.St.Pen = 0; p.St.Crit = 0;
            List<double> Danh(int n) { var r = new List<double>(); for (int i = 0; i < n; i++) { double h0 = m.Hp; HIT.Invoke(g, new object[] { p, m, 1.0, null }); r.Add(h0 - m.Hp); g.Events.Clear(); } return r; }
            var x0 = Danh(400);
            // Ra Tâm Nhãn: tăng sức của chiêu (bản đã chỉnh) lên người thi triển
            var sd = g.SkillAt("jx60"); var b = sd.Buff.Clone(); b.Id = "jx60"; b.Name = sd.Name; b.T = b.Dur; p.Buffs.Add(b);
            var x1 = Danh(2000);
            double lo = x0.Max() * 1.5; int ign = x1.Count(d => d > lo);
            Assert.AreEqual(0, x0.Count(d => d > lo));
            Assert.That(ign, Is.InRange(2000 * 0.1 - 60, 2000 * 0.1 + 60), "khoảng 10% số đòn bỏ qua hết phòng ngự");
            // Miễn dịch phá phòng 100% của mục tiêu: không đòn nào bỏ qua
            m.St.IgnIgnDef = 1; Assert.AreEqual(0, Danh(400).Count(d => d > lo));
        }

        [Test]
        public void ThuMinhQuyetThanhChiSoThuongTruc()
        {
            Can();
            // Dòng 39 gắn vào 66 Thu Hào Minh Tra, tâm pháp bị động không bao giờ được tung: thường trực khi học và mang sách
            var jd = Jx2Books.Jue(39); Assert.AreEqual("passive", Skills.SKILL["jx66"].Kind);
            Assert.IsTrue(jd.Fx.All(Game.JueLive));
            var g = Thu("duongmon", Skills.SKILL["jx66"].Branch); Assert.Greater(g.C.Skills["jx66"], 0);
            double ig0 = g.Player.St.IgnDodge;
            Kham(g, 39);
            Assert.AreEqual(ig0 + Hl(g, jd.Type, 10), g.Player.St.IgnDodge, 1e-9, "Stats.IgnDodge tăng ngay, không cần tung chiêu");
            StringAssert.Contains("bỏ qua né tránh", g.JueNote("jx66"));
            // Chưa học chiêu thì không có
            g.C.Skills["jx66"] = 0; g.Refresh(); Assert.AreEqual(ig0, g.Player.St.IgnDodge, 1e-9);
        }

        [Test]
        public void BaHoangDoanChiCacDonCuaChieu()
        {
            Can();
            var jd = Jx2Books.Jue(191); var sk = Skills.SKILL["jx1062"];
            var g = Thu(sk.Sect, sk.Branch); Kham(g, 191);
            Assert.AreEqual(Hl(g, jd.Type, 10), g.SkillAt("jx1062").IgnDodge ?? 0, 1e-9, "các đòn của Bá Hoàng Đoạn bỏ qua né theo dòng hỗ trợ");
            Assert.AreEqual(0.10, g.SkillAt("jx1062").IgnDodge ?? 0, 1e-9);
            foreach (var s in Skills.Of(sk.Sect, sk.Branch)) if (s.Id != "jx1062" && g.C.Skills[s.Id] > 0) Assert.IsNull(g.SkillAt(s.Id).IgnDodge, s.Id);
            Assert.IsFalse(g.Player.Buffs.Exists(b => b.IgnDodge > 0));
            CAST.Invoke(g, new object[] { "jx1062" }); Assert.IsFalse(g.Player.Buffs.Exists(b => b.IgnDodge > 0), "không còn buff 1,5 giây khi ra chiêu");
            // Đánh mục tiêu né rất cao bằng Bá Hoàng Đoạn trượt ít hơn đòn không có yếu quyết
            var p = g.Player; var m = Near(g, p); m.St.DodgeR = 1e7;
            int with = Truot(g, p, m, 3000, g.SkillAt("jx1062")), without = Truot(g, p, m, 3000, Skills.At(sk, g.C.Skills["jx1062"]));
            Assert.Less(with, without - 50, "Bá Hoàng Đoạn có yếu quyết phải trúng nhiều hơn");
        }

        [Test]
        public void NguoiChoiAoMangHueNhanTamNhan()
        {
            Can();
            var g = Thu("thieulam", "votong"); var p = g.Player; var a = Near(g, p);
            // Đấu thủ Võ Tông chỉ học Huệ Nhãn Chú: mật tịch hạng 2 khảm Huệ Nhãn quyết, tăng sức trong bộ chiêu mang bỏ qua né 10%
            var (k, kit) = Ao(g, a, "thieulam", "votong", ("jx37", 6));
            CollectionAssert.Contains(k.Jues, "Huệ Nhãn quyết");
            var hue = kit.First(s => s.Id == "jx37"); Assert.AreEqual(0.10, hue.Buff.IgnDodge ?? 0, 1e-9);
            // Tăng sức đó trên người nó: đánh người chơi né rất cao thì trượt ít hơn
            p.St.DodgeR = 1e7; p.Buffs.Clear();
            int without = Truot(g, a, p, 3000);
            var b = hue.Buff.Clone(); b.Id = "jx37"; b.Name = hue.Name; b.T = b.Dur; a.Buffs.Add(b);
            int with = Truot(g, a, p, 3000);
            Assert.Less(with, without - 50, "người chơi ảo mang Huệ Nhãn quyết phải bỏ qua né như người chơi");
            // Đường Môn chỉ học Tâm Nhãn: khảm Tâm Nhãn quyết, tăng sức có bỏ qua phòng ngự 10%
            var a2 = g.Mobs.First(x => x.Kind == "mob" && x.Hp > 0 && x != a);
            var (k2, kit2) = Ao(g, a2, "duongmon", Skills.SKILL["jx60"].Branch, ("jx60", 7));
            CollectionAssert.Contains(k2.Jues, "Tâm Nhãn quyết"); Assert.AreEqual(0.10, kit2.First(s => s.Id == "jx60").Buff.Pen ?? 0, 1e-9);
            // Thu Minh quyết: chỉ số thường trực của người chơi ảo
            var a3 = g.Mobs.First(x => x.Kind == "mob" && x.Hp > 0 && x != a && x != a2);
            var (k3, _) = Ao(g, a3, "duongmon", Skills.SKILL["jx66"].Branch, ("jx66", 6));
            CollectionAssert.Contains(k3.Jues, "Thu Minh quyết"); Assert.AreEqual(0.10, a3.St.IgnDodge, 1e-9);
        }

        [Test]
        public void HieuUngLenMucTieuChoNguoiChoiAoVaKhiPk()
        {
            Can();
            // Vị Ương Kiếm quyết (91): Vị Ương Kiếm Pháp đánh trúng làm chậm 40%* trong 2 giây, tỉ lệ 100%
            const string SLOW = "gear:jue91:state_slow";
            var g = Thu("vodang", "daogia"); var p = g.Player; var a = Near(g, p);
            var (k, kit) = Ao(g, a, "vodang", "daogia", ("jx128", 8));
            CollectionAssert.Contains(k.Jues, "Vị Ương Kiếm quyết"); Assert.Greater(Procs(k), 0, "người chơi ảo có hiệu ứng kích của yếu quyết");
            p.Buffs.Clear(); p.St.DodgeR = 0; p.St.HpMax = 1e12; p.Hp = 1e12;
            HIT.Invoke(g, new object[] { a, p, 0.01, kit.First(s => s.Id == "jx128") });
            var sl = p.Buffs.Find(b => b.Id == SLOW); Assert.IsNotNull(sl, "người chơi ảo đánh trúng phải gắn hiệu ứng của yếu quyết");
            Assert.AreEqual(0.4, sl.Slow ?? 0, 1e-9); Assert.AreEqual(a.Id, sl.Src);
            // Chiêu khác không kích
            p.Buffs.Clear(); HIT.Invoke(g, new object[] { a, p, 0.01, null }); Assert.IsFalse(p.Buffs.Exists(b => b.Id == SLOW));

            // Người chơi đánh đấu thủ lôi đài (PK): hiệu ứng yếu quyết của người chơi cũng kích (trước chỉ khi đánh quái)
            var c2 = Chars.SimChar("Đấu sĩ", BotConfig.DefaultBot(), "tho"); c2.Lvl = 60; c2.Fame = 300; c2.Side = Points.SIDE_TONG;
            c2.Sect = "vodang"; c2.Branch = "daogia"; c2.Skills["jx128"] = 8;
            var g2 = new Game(c2, 11); g2.Refresh(); Kham(g2, 91);
            Assert.IsTrue(g2.StartDuel(1), g2.DuelWhy());
            var foe = g2.Mobs.Find(x => x.Id == g2.Duel.MobId); var p2 = g2.Player;
            foe.Buffs.Clear(); foe.St.DodgeR = 0; foe.St.HpMax = 1e12; foe.Hp = 1e12;
            HIT.Invoke(g2, new object[] { p2, foe, 0.01, g2.SkillAt("jx128") });
            Assert.IsTrue(foe.Buffs.Exists(b => b.Id == SLOW), "đánh đấu thủ lôi đài phải kích hiệu ứng yếu quyết");
        }

        [Test]
        public void TangPhongNguPoiAddLaTyLePhong()
        {
            Can();
            // Thế Vân Tung quyết (112): ra Thế Vân Tung thì tỷ lệ phòng ngoại, nội +50%* trong 3 giây (trước: phần trăm điểm phòng)
            var jd = Jx2Books.Jue(112); var sk = Skills.SKILL["jx151"];
            var g = Thu(sk.Sect, sk.Branch); Kham(g, 112); double hl = Hl(g, jd.Type, 50);
            CAST.Invoke(g, new object[] { "jx151" });
            var bp = g.Player.Buffs.Find(b => b.PdefR > 0); var bm = g.Player.Buffs.Find(b => b.MdefR > 0);
            Assert.IsNotNull(bp); Assert.IsNotNull(bm);
            Assert.AreEqual(hl, bp.PdefR.Value, 1e-9); Assert.IsNull(bp.MdefR); Assert.AreEqual(hl, bm.MdefR.Value, 1e-9); Assert.IsNull(bm.PdefR);
            Assert.IsFalse(g.Player.Buffs.Exists(b => b.DefP != null || b.MdefP != null), "không còn phần trăm điểm phòng");
            Assert.AreEqual(3, bp.Dur, 1e-9);
            // Bí kiếp Ngũ Độc Đao Pháp (142), thường trực khi mang sách: tỷ lệ phòng ngoại, nội +5%*
            var jd2 = Jx2Books.Jue(142); var g2 = Thu("ngudoc", Skills.SKILL["jx365"].Branch);
            Assert.IsTrue(jd2.Fx.Where(e => e.Magic.EndsWith("parmor_poi_add")).All(Game.JueLive));
            var jd2b = Jx2Books.BOOKS.First(b => b.Route == jd2.Route); var book = g2.GainBook(jd2b.Id); Assert.IsTrue(g2.BookEquip(book.Id));
            book.Pg = 4; for (int i = 0; i < book.S.Count; i++) book.S[i] = 100; g2.Refresh();
            double p0 = g2.Player.St.PdefP, m0 = g2.Player.St.MdefP;
            Kham(g2, 142); double h2 = Hl(g2, jd2.Type, 5);
            Assert.AreEqual(Math.Min(0.95, p0 + h2), g2.Player.St.PdefP, 1e-9); Assert.AreEqual(Math.Min(0.95, m0 + h2), g2.Player.St.MdefP, 1e-9);
        }

        [Test]
        public void DongChinhChieuGiamPhongLaPhanTramDiem()
        {
            // state_physical_parmor_per_dec_no_ignore (SkillMods.DEB_DEF, 13632 Tỏa Hầu Cầm Nã Thủ 100): hiệu ứng xấu của chiêu giảm phần trăm
            // điểm ngoại phòng (Buff.PdefP), không đụng tỷ lệ phòng
            var jt = typeof(Game).GetNestedType("JueMod", BindingFlags.NonPublic); var jm = Activator.CreateInstance(jt);
            jt.GetField("DebPdefP").SetValue(jm, 1.0);
            var s0 = Skills.SKILL.Values().First(s => s.Debuff != null && s.Debuff.PdefP == null && s.Debuff.PdefR == null && s.Kind != "passive");
            var s = (SkillDef)typeof(Game).GetMethod("JueApply", BindingFlags.NonPublic | BindingFlags.Static).Invoke(null, new object[] { Skills.At(s0, 1), jm });
            Assert.AreEqual(-1.0, s.Debuff.PdefP ?? 0, 1e-9); Assert.IsNull(s.Debuff.PdefR); Assert.IsNull(s.Debuff.MdefP);
            Assert.IsNull(s0.Debuff.PdefP, "không sửa bảng chiêu gốc");
        }
    }
}
