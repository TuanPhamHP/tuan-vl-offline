// Trúng hay trượt cho mọi người đánh (chủ dự án chốt 29/12/2026 bỏ luật "người chơi đánh luôn trúng"): trúng theo chính xác / (chính xác + né),
// sàn Jx2Combat.HIT_MIN (66% từ 30/12/2026), như nhau cho người chơi, đồng đội, người chơi ảo, đấu thủ, quái; bỏ qua né tránh (Huệ Nhãn quyết,
// dòng bộ chiến trường) có tác dụng. Chiêu UseAR = 0 (Toái Kim Tiễn), mục tiêu đang ngủ thì không gieo; người đánh tê liệt mất 25% đòn;
// thú gieo bằng chính xác của chủ (engine SO2GameSvrD, chủ dự án chốt 30/12/2026).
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
    public class TrungTruotTests
    {
        const double DT = 0.05;
        static readonly MethodInfo HIT = typeof(Game).GetMethod("Hit", BindingFlags.NonPublic | BindingFlags.Instance);

        /// <summary>src đánh dst n đòn nhẹ bằng chiêu sd (null là đòn thường), đếm số đòn trượt (MissEvent); dst không chết</summary>
        static int Truot(Game g, Actor src, Actor dst, int n, SkillDef sd = null)
        {
            dst.St.HpMax = 1e12; dst.Hp = 1e12; int miss = 0;
            for (int i = 0; i < n; i++)
            {
                g.Events.Clear(); HIT.Invoke(g, new object[] { src, dst, 0.01, sd });
                if (g.Events.Any(e => e is MissEvent)) miss++;
            }
            g.Events.Clear(); return miss;
        }
        static Game Thu(string sect = "vodang", string branch = "daogia")
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 5);
            g.StartTest(sect, branch); g.Events.Clear(); return g;
        }
        static Actor Near(Game g, Actor a) =>
            g.Mobs.Where(x => x.Hp > 0 && x.Kind == "mob").OrderBy(x => (x.X - a.X) * (x.X - a.X) + (x.Y - a.Y) * (x.Y - a.Y)).First();

        [Test]
        public void NguoiChoiDanhQuaiTruotTheoNe()
        {
            var g = Thu(); var p = g.Player; var m = Near(g, p);
            // Né 0: luôn trúng
            m.St.DodgeR = 0; Assert.AreEqual(0, Truot(g, p, m, 200), "né 0 mà vẫn trượt");
            // Né rất cao: tỉ lệ trúng chạm sàn 66%, trượt khoảng 34% (136 trên 400)
            m.St.DodgeR = 1e7; int miss = Truot(g, p, m, 400);
            Assert.That(miss, Is.InRange(100, 175), "né rất cao thì khoảng một phần ba số đòn trượt (sàn 66%)");
            // Né bằng chính xác: trúng 50%; né bằng một phần ba chính xác: trúng 75%
            m.St.DodgeR = p.St.AccR / 3; miss = Truot(g, p, m, 800);
            Assert.That(miss, Is.InRange(150, 250), "chính xác / (chính xác + né) = 75%");
        }

        [Test]
        public void BoQuaNeTranhTangTiLeTrung()
        {
            var g = Thu(); var p = g.Player; var m = Near(g, p); m.St.DodgeR = 1e7;
            int baseMiss = Truot(g, p, m, 600);
            // Bỏ qua né tránh 50% (Buff.IgnDodge): còn khoảng một nửa số đòn trượt so với không có
            p.Buffs.Add(new Buff { Id = "thu-ignDodge", Name = "Thử", T = 1e9, Dur = 1e9, Good = true, IgnDodge = 0.5 });
            int ignMiss = Truot(g, p, m, 600);
            Assert.That(ignMiss, Is.InRange(baseMiss * 0.5 - 50, baseMiss * 0.5 + 50), "bỏ qua né tránh 50% thì số đòn trượt còn khoảng một nửa");
            p.Buffs.RemoveAll(b => b.Id == "thu-ignDodge");
            // Dòng bộ chiến trường 326 (state_ignore_dodge) thành Stats.IgnDodge
            if (Jx2Items.LoadDefault() && Jx2Attrs.Loaded)
            {
                Assert.IsTrue(Jx2Attrs.MagicKey("state_ignore_dodge", out var k, out _)); Assert.AreEqual("ignDodge", k);
                var a = Jx2Attrs.Line(Jx2Attrs.Get("326"), 1, 0.5, 80, 1, true);
                Assert.AreEqual("ignDodge", a[0].K); Assert.AreEqual(0.1, a[0].V, 1e-9, "100 / 10 / 100 = 10%");
                var c = Chars.SimChar("Thử", BotConfig.DefaultBot());
                c.Equip["ring"] = new Item { Id = 9002, Slot = "ring", Lvl = 1, Q = 1, Dur = 100, DurMax = 100, Affix = a };
                Assert.AreEqual(0.1, Chars.CalcStats(c).IgnDodge, 1e-9);
            }
        }

        [Test]
        public void HueNhanQuyetGanBoQuaNeTranh()
        {
            if (!Jx2Books.LoadDefault()) Assert.Ignore("chưa có Jx2Data/books.tsv, jue.tsv (chạy Tools/Jx2Gen/gen_books.py)");
            // Huệ Nhãn quyết (14): "Huệ Nhãn Chú: Tất cả công kích có tỷ lệ 10%* bỏ qua né tránh đối phương"
            var jd = Jx2Books.Jue(14); Assert.IsNotNull(jd); Assert.AreEqual("votong", jd.Branch);
            var g = Thu("thieulam", "votong"); g.C.Skills["jx37"] = 6;
            var bk = Jx2Books.BOOKS.First(b => b.Route == jd.Route);
            var book = g.GainBook(bk.Id); g.BookEquip(book.Id); book.Pg = 4; for (int i = 0; i < book.S.Count; i++) book.S[i] = 100;
            g.GainJue(14); Assert.IsTrue(g.JueInsert(14), g.JueWhy(14)); g.Refresh();
            // Từ 29/12/2026 (co-che-lech-29-12.md mục 4.3) bỏ qua né nằm trong tăng sức của chiêu (SkillAt), không còn buff riêng gắn khi ra chiêu
            var sd = g.SkillAt("jx37");
            Assert.Greater(sd.Buff.IgnDodge ?? 0, 0.05, "tăng sức Huệ Nhãn Chú có yếu quyết mà không có bỏ qua né tránh");
            Assert.AreEqual(Skills.At(Skills.SKILL["jx37"], 6).Buff.Dur, sd.Buff.Dur, 1e-9, "kéo dài suốt tăng sức của chiêu");
            typeof(Game).GetMethod("JueCast", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(g, new object[] { "jx37" });
            Assert.IsFalse(g.Player.Buffs.Exists(x => x.IgnDodge > 0), "không còn hiệu ứng ra chiêu riêng của Huệ Nhãn quyết");
            var b0 = sd.Buff.Clone(); b0.Id = "jx37"; b0.Name = sd.Name; b0.T = b0.Dur; g.Player.Buffs.Add(b0);
            // Có yếu quyết thì trượt ít hơn khi đánh mục tiêu né rất cao
            var m = Near(g, g.Player); m.St.DodgeR = 1e7;
            int with = Truot(g, g.Player, m, 3000);
            g.Player.Buffs.Remove(b0);
            int without = Truot(g, g.Player, m, 3000);
            Assert.Less(with, without - 50, "Huệ Nhãn quyết phải làm tăng tỉ lệ trúng");
        }

        static string FieldFor(double lv)
        {
            foreach (var mp in World.MAPS)
                if (World.Open(mp.Id) && mp.Town != true && mp.Camps != null && mp.Camps.Count > 0 && mp.Min <= lv && lv <= mp.Max) return mp.Id;
            return null;
        }

        [Test]
        public void DongDoiVaNguoiDanhNguoiTruotCungCongThuc()
        {
            // Đồng đội đánh quái: né 0 luôn trúng, né rất cao khoảng nửa số đòn trượt
            var c = Chars.NewChar("Thiếu hiệp", new NewLook { Gender = "nam" }, BotConfig.DefaultBot(), Economy.SIM_EPOCH + 13 * 3600e3);
            c.Lvl = 50; var g = new Game(c, 3); g.Tick(DT); g.Enter(FieldFor(50));
            var bd = Bots.ALL.First(x => x.Sect == "duonggia" && x.Branch == "jx17");
            Assert.IsTrue(g.InviteById(bd.Id), g.InviteBlock(bd.Id));
            var al = g.Allies.First(x => g.AllyDef(x) == bd); var m = Near(g, al);
            m.St.DodgeR = 0; Assert.AreEqual(0, Truot(g, al, m, 200), "đồng đội đánh quái né 0 mà trượt");
            m.St.DodgeR = 1e7; Assert.That(Truot(g, al, m, 400), Is.InRange(100, 175), "đồng đội đánh quái né rất cao phải trượt khoảng một phần ba (sàn 66%)");

            // Đấu thủ lôi đài (người chơi ảo) đánh người chơi, người chơi đánh đấu thủ: trượt theo chính xác và né
            var c2 = Chars.SimChar("Đấu sĩ", BotConfig.DefaultBot(), "tho"); c2.Lvl = 30; c2.Fame = 300; c2.Side = Points.SIDE_TONG;
            var g2 = new Game(c2, 11); g2.Refresh(); Assert.IsTrue(g2.StartDuel(1));
            var foe = g2.Mobs.Find(x => x.Id == g2.Duel.MobId); var p = g2.Player;
            p.St.DodgeR = 0; Assert.AreEqual(0, Truot(g2, foe, p, 200), "đấu thủ đánh người chơi né 0 mà trượt");
            p.St.DodgeR = 1e7; Assert.That(Truot(g2, foe, p, 400), Is.InRange(100, 175), "đấu thủ đánh người chơi né rất cao phải trượt khoảng một phần ba");
            foe.St.DodgeR = 1e7; Assert.That(Truot(g2, p, foe, 400), Is.InRange(100, 175), "người chơi đánh đấu thủ né rất cao phải trượt khoảng một phần ba");
        }

        [Test]
        public void ChieuKhongGieoTrungTruotKhongBaoGioTruot()
        {
            // Dữ liệu sinh từ cột UseAR của skills.txt server: Toái Kim Tiễn 741 và chiêu con 762 là 0; đòn thường cung (12), Liên Xạ Thuật 735
            // là 1, chiêu con 759 của Liên Xạ Thuật là 0
            var tk = Skills.SKILL["jx741"]; Assert.IsFalse(tk.UseAR, "Toái Kim Tiễn không gieo trúng trượt");
            Assert.IsFalse(tk.Ups[0].UseAR, "tầng Bách Bộ Xuyên Dương (chiêu con 762) cũng không gieo");
            var lx = Skills.SKILL["jx735"]; Assert.IsTrue(lx.UseAR, "Liên Xạ Thuật gieo trúng trượt");
            Assert.IsFalse(lx.Ups[0].UseAR, "chiêu con 759 của Liên Xạ Thuật không gieo");
            Assert.IsTrue(Skills.SKILL["jxb18"].UseAR, "đòn thường cung gieo trúng trượt");
            Assert.IsFalse(Skills.SKILL["jx427"].UseAR, "Xuyên Vân Trụy Nguyệt Tiễn không gieo");
            // Mục tiêu né rất cao, có bùa né 50%: chiêu UseAR = 0 trúng mọi đòn; Liên Xạ Thuật thì trượt nhiều
            var g = Thu("duonggia", "jx18"); var p = g.Player; var m = Near(g, p); m.St.DodgeR = 1e7;
            m.Buffs.Add(new Buff { Id = "thu-bua-ne", Name = "Thử", T = 1e9, Dur = 1e9, Good = true, Dodge = 0.5 });
            Assert.AreEqual(0, Truot(g, p, m, 600, g.SkillAt("jx741")), "Toái Kim Tiễn mà trượt");
            Assert.Greater(Truot(g, p, m, 400, g.SkillAt("jx735")), 150, "Liên Xạ Thuật phải trượt khi mục tiêu né cao, có bùa né");
            // Người chơi ảo, đấu thủ, quái dùng chiêu cũng vậy: cờ nằm trên chiêu, Hit không phân biệt người đánh
            var foe = g.Mobs.First(x => x != m && x.Hp > 0 && x.Kind == "mob");
            Assert.AreEqual(0, Truot(g, foe, m, 300, Skills.At(Skills.SKILL["jx741"], 8)), "người đánh khác dùng Toái Kim Tiễn mà trượt");
        }

        [Test]
        public void SanTiLeTrung66PhanTram()
        {
            Assert.AreEqual(0.66, Jx2Combat.HIT_MIN, 1e-12);
            var g = Thu(); var p = g.Player; var m = Near(g, p);
            // Người chơi đánh quái né rất cao: trúng 66%, trượt khoảng 34%
            m.St.DodgeR = 1e7; double r = Truot(g, p, m, 3000) / 3000.0;
            Assert.That(r, Is.InRange(0.30, 0.38), "người chơi đánh quái né rất cao phải trượt khoảng 34%");
            // Quái đánh người chơi né rất cao: cùng sàn
            p.St.DodgeR = 1e7; r = Truot(g, m, p, 1000) / 1000.0;
            Assert.That(r, Is.InRange(0.28, 0.40), "quái đánh người chơi né rất cao phải trượt khoảng 34%");
        }

        [Test]
        public void MucTieuDangNguLuonTrung()
        {
            var g = Thu(); var p = g.Player; var m = Near(g, p); m.St.DodgeR = 1e7; m.St.HpMax = 1e12; m.Hp = 1e12;
            int miss = 0;
            for (int i = 0; i < 400; i++)
            {
                // bị đánh trúng thì tỉnh (Buff.Sleep), nên mỗi đòn ru ngủ lại
                m.Buffs.RemoveAll(b => b.Id == "thu-ngu");
                m.Buffs.Add(new Buff { Id = "thu-ngu", Name = "Ngủ say", T = 99, Dur = 99, Good = false, Stun = true, Sleep = true });
                g.Events.Clear(); HIT.Invoke(g, new object[] { p, m, 0.01, null });
                if (g.Events.Any(e => e is MissEvent)) miss++;
            }
            Assert.AreEqual(0, miss, "đánh người đang ngủ mà trượt");
            Assert.IsFalse(m.Buffs.Exists(b => b.Id == "thu-ngu"), "trúng đòn thì tỉnh");
            // Ngủ đã bị kháng (Stun bỏ, Game.CcResist) không tính là đang ngủ: gieo như thường
            m.Buffs.Add(new Buff { Id = "thu-ngu2", Name = "Ngủ say", T = 99, Dur = 99, Good = false, Stun = false, Sleep = true });
            Assert.Greater(Truot(g, p, m, 400), 80, "ngủ bị kháng mà vẫn luôn trúng");
        }

        [Test]
        public void NguoiDanhTeLietMatMotPhanTuDon()
        {
            var g = Thu(); var p = g.Player; var m = Near(g, p); m.St.DodgeR = 0; m.St.HpMax = 1e12; m.Hp = 1e12;
            int Lost(int n)
            {
                int k = 0;
                for (int i = 0; i < n; i++)
                {
                    double hp = m.Hp; g.Events.Clear(); HIT.Invoke(g, new object[] { p, m, 0.01, null });
                    // đòn mất: không gây gì, không báo trượt
                    if (!g.Events.Any(e => e is MissEvent) && m.Hp >= hp) k++;
                }
                return k;
            }
            Assert.AreEqual(0, Lost(300), "chưa tê liệt mà mất đòn");
            p.Buffs.Add(new Buff { Id = "thu-teliet", Name = "Tê liệt", T = 1e9, Dur = 1e9, Good = false, Stun = true, Palsy = true });
            double r = Lost(4000) / 4000.0;
            Assert.That(r, Is.InRange(0.21, 0.29), "người đánh tê liệt mất khoảng 25% đòn");
            // Choáng thường (không Palsy) không mất đòn
            p.Buffs.RemoveAll(b => b.Id == "thu-teliet");
            p.Buffs.Add(new Buff { Id = "thu-choang", Name = "Choáng", T = 1e9, Dur = 1e9, Good = false, Stun = true });
            Assert.AreEqual(0, Lost(300), "choáng không phải tê liệt mà mất đòn");
            // Dữ liệu: Mộng Xà (state_paralysis) gắn tê liệt
            var mx = Skills.SKILL["jx1176"];
            Assert.IsTrue(mx.Debuff?.Palsy == true || mx.Debuff2?.Palsy == true, "Mộng Xà phải gắn Buff.Palsy");
        }

        [Test]
        public void ThuGieoTrungTruotBangChinhXacCuaChu()
        {
            var g = Thu(); var p = g.Player; var m = Near(g, p);
            var clone = typeof(Game).GetMethod("CloneStats", BindingFlags.NonPublic | BindingFlags.Static);
            var st = (Stats)clone.Invoke(null, new object[] { p.St }); st.AccR = 1;
            var pet = new Actor { Id = 987654, Kind = "pet", Name = "Thú thử", Lvl = p.Lvl, X = m.X, Y = m.Y, R = 0.25, Hp = 1e9, St = st, Buffs = new List<Buff>(), State = "idle", Path = new List<Pt>() };
            // Chủ chính xác rất cao, mục tiêu né vừa: chủ gần như không trượt nên thú (tự nó chính xác 1) cũng vậy
            p.St.AccR = 1e9; m.St.DodgeR = 1000;
            Assert.LessOrEqual(Truot(g, pet, m, 400), 2, "thú phải gieo bằng chính xác của chủ");
            // Chủ chính xác thấp thì thú chạm sàn 66%
            p.St.AccR = 1; Assert.That(Truot(g, pet, m, 400), Is.InRange(100, 175), "chủ chính xác thấp thì thú trượt theo sàn");
        }
    }
}
