// Vòng V4 cơ chế lệch 29/12/2026 (docs/thiet-ke/co-che-lech-29-12.md mục 2.3): dòng kích hoạt của Kim Xà và đồ dưỡng thành theo điều kiện phát sinh
// của item_attribute. Đánh trúng lên địch (độc sát, cổ độc, giảm phòng đúng lớp, đúng loại), bị đánh lên bản thân (13473 né +1.000 thôi cộng vĩnh
// viễn), dòng hai hiệu ứng đủ cả hai, dòng sự kiện (hút sinh lực có giãn cách, khống chế theo xác suất của dòng), người chơi ảo mặc Kim Xà cũng kích,
// đá quý Hắc Diệu độc sát có tác dụng, không tính hai lần.
using System;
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
    public class KimXaKichHoatTests
    {
        static readonly MethodInfo HIT = typeof(Game).GetMethod("Hit", BindingFlags.NonPublic | BindingFlags.Instance);
        /// <summary>src đánh trúng dst một đòn thường rất nhẹ (hệ số 0,01, không chết)</summary>
        static void Hit(Game g, Actor src, Actor dst) => HIT.Invoke(g, new object[] { src, dst, 0.01, null });
        /// <summary>Đánh tới khi dst có tăng sức id (dòng có xác suất), tối đa 120 đòn</summary>
        static Buff HitTill(Game g, Actor src, Actor dst, string id)
        {
            dst.St.DodgeR = 0; Buff b = null;
            for (int i = 0; i < 120 && b == null && src.Hp > 0 && dst.Hp > 0; i++) { Hit(g, src, dst); b = dst.Buffs.Find(x => x.Id == id); }
            return b;
        }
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
        /// <summary>Món dưỡng thành mẫu tpl (mặc định Áo Choàng Tạo Bố 1 sao) mang các dòng hiện (mã dòng, cấp dòng), không dòng ẩn</summary>
        static Item Kx(double id, string tpl, params (string J, int L)[] lines)
        {
            var p = KimXa.Dt(tpl); Assert.IsNotNull(p, tpl);
            var it = new Item { Id = id, Slot = p.Slot, T = p.Id, Lvl = p.Lvl, Q = 1, Name = p.Name, Dur = p.Dur, DurMax = p.Dur, Affix = new List<Affix>(), Hide = new List<Affix>() };
            foreach (var (j, l) in lines) { var a = KimXa.Effect(KimXa.LineOf(j), l); Assert.IsNotNull(a, "dòng " + j); it.Affix.Add(a); }
            return it;
        }
        static List<ProcLine> ProcsOf(Item it) { var l = new List<ProcLine>(); KimXa.Procs(it, l); return l; }

        [Test]
        public void DuLieuDongKichHoat()
        {
            // Cột thêm của item_attribute: điều kiện phát sinh, xác suất phần nghìn, thời gian khung, hiệu ứng 2, mã sự kiện
            var l13126 = KimXa.LineOf("13126"); Assert.AreEqual(5, l13126.Trig); Assert.AreEqual(1000, l13126.Prob); Assert.AreEqual(18, l13126.Time);
            var l444 = KimXa.LineOf("444"); Assert.AreEqual("state_magic_parmor_per_dec", l444.M2); Assert.AreEqual(5, l444.Trig2); Assert.AreEqual(500, l444.Prob);
            var l13473 = KimXa.LineOf("13473"); Assert.AreEqual(3, l13473.Trig); Assert.AreEqual(200, l13473.Prob); Assert.AreEqual(90, l13473.Time);
            Assert.AreEqual(58, KimXa.LineOf("13276").Ev); Assert.AreEqual(55, KimXa.LineOf("13286").Ev); Assert.AreEqual(77, KimXa.LineOf("14096").Ev);
            // Dòng không có cột thêm giữ như cũ
            Assert.IsFalse(KimXa.LineOf("13088").Extra); Assert.AreEqual(0, KimXa.LineOf("13088").Trig);
            // Rút được: độc sát, cổ độc, giảm phòng %, giảm điểm phòng (điều kiện 5), né, tốc chạy khi bị đánh (3), hút, khống chế (sự kiện)
            foreach (var id in new[] { "13126", "13127", "13320", "13322", "13464", "13466", "13473", "613", "13286", "13276", "13281", "13285", "13394" })
                Assert.IsTrue(KimXa.Live(KimXa.LineOf(id)), id);
            // Không rút: điều kiện 5 thời gian 0 (tốc lên ngựa, thu hồi triệu hồi), sự kiện chưa có cơ chế (56 hút thể lực, 65 miễn tiêu hao, 77 không có bảng)
            foreach (var id in new[] { "13252", "13254", "13284", "13222", "14096", "14097" }) Assert.IsFalse(KimXa.Live(KimXa.LineOf(id)), id);
            // Khóa, trị theo đơn vị của kiểu: độc sát 16 điểm (160/10), giảm phòng % phần (100/10/100), giảm điểm phòng cấp 3 (500 + 2 × 500)/10
            var p = KimXa.Effect(l13126, 1); Assert.AreEqual("proc_poison", p.K); Assert.AreEqual(16, p.V, 1e-9);
            var d = KimXa.Effect(KimXa.LineOf("13320"), 2); Assert.AreEqual("proc_pdefdown", d.K); Assert.AreEqual(0.15, d.V, 1e-9);
            Assert.AreEqual("proc_mdefdown", KimXa.Effect(KimXa.LineOf("13322"), 1).K);
            var pt = KimXa.Effect(KimXa.LineOf("13464"), 3); Assert.AreEqual("proc_pdefptdown", pt.K); Assert.AreEqual(150, pt.V, 1e-9);
            var dg = KimXa.Effect(l13473, 1); Assert.AreEqual(KimXa.HURT_K + "dodge", dg.K); Assert.AreEqual(1000, dg.V, 1e-9);
            // Miễn dịch phá phòng 13243 đi đường MAGIC chung (V1)
            Assert.AreEqual("ignIgnDef", KimXa.Effect(KimXa.LineOf("13243"), 1).K);
        }

        [Test]
        public void RutNghinMonMoiBac()
        {
            // Rút 1.000 món mỗi bậc Kim Xà, 20 món mỗi món dưỡng thành khác: không có dòng điều kiện 5 thời gian 0, không có mã sự kiện chưa có cơ chế,
            // nhóm xung đột không lặp; dòng kích hoạt mới có ra
            var bad = new HashSet<string> { "13252", "13254", "13284", "13222", "14096", "14097" };
            int proc = 0;
            void Check(KxPiece p, Item it)
            {
                foreach (var a in it.Affix.Concat(it.Hide))
                {
                    Assert.IsFalse(bad.Contains(a.J), p.Id + " rút dòng " + a.J);
                    var l = KimXa.LineOf(a.J); if (l.Extra && !KimXa.Worn(l)) proc++;
                }
                // Nhóm xung đột như DuongThanhTests.Confs: dòng hiện tra trong nhóm của bảng phát triển, dòng ẩn trong nhóm của bảng mở khóa
                var gs = KimXa.GROW[p.Grow].Select(x => x.Group).ToList(); var us = KimXa.UNLOCK.TryGetValue(p.Unlock, out var u) ? u.Select(x => x.Group).ToList() : new List<int>();
                var conf = it.Affix.Select(a => KimXa.LINES.First(x => x.Id == a.J && gs.Contains(x.Group)).Conflict)
                    .Concat(it.Hide.Select(a => KimXa.LINES.First(x => x.Id == a.J && us.Contains(x.Group)).Conflict)).ToList();
                Assert.AreEqual(conf.Count, conf.Distinct().Count(), p.Id);
            }
            foreach (var star in KimXa.PIECES.Select(p => p.Star).Distinct())
            {
                var p = KimXa.PIECES.First(x => x.Star == star);
                for (int s = 0; s < 1000; s++) Check(p, KimXa.Make(p, s + 1, new Rng(s * 7919 + 13)));
            }
            foreach (var p in KimXa.DUONG_THANH.Concat(KimXa.HAO_HIEP))
                for (int s = 0; s < 20; s++) { var it = new Item { Id = s + 1, Slot = p.Slot, T = p.Id }; KimXa.RollLines(it, p, new Rng(s * 31 + 5)); Check(p, it); }
            TestContext.Progress.WriteLine("Dòng kích hoạt đã rút: " + proc);
            Assert.Greater(proc, 0, "dòng kích hoạt mới phải rút được");
        }

        [Test]
        public void Trig5KichKhiDanhTrung()
        {
            var g = Thu(); var c = g.C;
            var it = Kx(c.NextId++, "152_1", ("13126", 1), ("13320", 1)); c.Equip[it.Slot] = it; g.Refresh();
            var pl = ProcsOf(it); Assert.AreEqual(2, pl.Count);
            var ps = pl.Find(x => x.Id == "kx:13126:0"); Assert.IsNotNull(ps.Buff); Assert.AreEqual(1, ps.Chance, 1e-12); Assert.AreEqual(1, ps.Dur, 1e-9);
            var pd = pl.Find(x => x.Id == "kx:13320:0"); Assert.AreEqual("pdefdown", pd.Kind); Assert.AreEqual(0.10, pd.V, 1e-9); Assert.AreEqual(0.5, pd.Chance, 1e-12); Assert.AreEqual(10, pd.Dur, 1e-9);
            var m = Near(g, g.Player);
            // Độc sát kích mỗi đòn (xác suất 100%): 16 điểm mỗi giây
            Hit(g, g.Player, m);
            var poison = m.Buffs.Find(x => x.Id == "proc:kx:13126:0"); Assert.IsNotNull(poison, "đánh trúng mà độc sát của Kim Xà không kích");
            Assert.AreEqual(16, poison.Dps ?? 0, 1e-9); Assert.AreEqual(g.Player.Id, poison.Src); Assert.IsFalse(poison.Good);
            // Giảm phòng thủ trang bị ngoại: cùng đường dòng đồ (Buff.PdefP), không đụng tỉ lệ phòng, không đụng nội phòng
            var b = HitTill(g, g.Player, m, "gear:kx:13320:0"); Assert.IsNotNull(b, "giảm ngoại phòng 50% không kích sau 120 đòn");
            Assert.AreEqual("Giảm ngoại phòng", b.Name); Assert.AreEqual(-0.10, b.PdefP ?? 0, 1e-9);
            Assert.IsNull(b.PdefR); Assert.IsNull(b.MdefP); Assert.IsNull(b.MdefR); Assert.AreEqual(10, b.Dur, 1e-9);
            // Cổ độc: phát mỗi 3 giây (Dps chia 3), không gây tử vong như độc cổ của chiêu
            var gu = ProcsOf(Kx(9, "152_1", ("13127", 1)))[0]; Assert.AreEqual("Cổ độc", gu.Buff.Name); Assert.AreEqual(11, gu.Buff.Dps ?? 0, 1e-9);
            Assert.AreEqual(true, gu.Buff.NoKill); Assert.AreEqual(10, gu.Dur, 1e-9);
            // Giảm điểm phòng nội ngoại (dòng hai hiệu ứng 13466): hai kiểu điểm, 25%
            var two = ProcsOf(Kx(10, "152_1", ("13466", 1)));
            CollectionAssert.AreEquivalent(new[] { "pdefptdown", "mdefptdown" }, two.Select(x => x.Kind).ToArray());
            Assert.IsTrue(two.All(x => Math.Abs(x.V - 50) < 1e-9 && Math.Abs(x.Chance - 0.25) < 1e-12));
        }

        [Test]
        public void Dong13473KichKhiBiDanhKhongCongNe()
        {
            var g = Thu(); var c = g.C;
            double dodge0 = Chars.CalcStats(c).DodgeR;
            // Món mới (khóa procs_dodge) và món cũ đã rút 13473 khi dòng còn quy nhầm là né cộng khi mặc (khóa dodgeR): không cộng né vĩnh viễn
            var it = Kx(c.NextId++, "152_1", ("13473", 1)); c.Equip[it.Slot] = it; g.Refresh();
            Assert.AreEqual(dodge0, Chars.CalcStats(c).DodgeR, 1e-9, "dòng khi bị đánh không cộng né khi mặc");
            it.Affix[0] = new Affix { K = "dodgeR", V = 1000, J = "13473", L = 1 }; g.Refresh();
            Assert.AreEqual(dodge0, Chars.CalcStats(c).DodgeR, 1e-9, "món cũ lưu khóa dodgeR cũng thôi cộng né");
            // Kích khi bị đánh: 20%, 5 giây, né +1.000 lên bản thân
            var pr = ProcsOf(it).Single();
            Assert.AreEqual("hurt", pr.On); Assert.IsTrue(pr.Self); Assert.AreEqual(0.2, pr.Chance, 1e-12); Assert.AreEqual(5, pr.Dur, 1e-9); Assert.AreEqual(1000, pr.Buff.DodgePt ?? 0, 1e-9);
            var m = Near(g, g.Player);
            var b = HitTill(g, m, g.Player, "proc:kx:13473:0"); Assert.IsNotNull(b, "bị đánh trúng mà dòng 13473 không kích");
            Assert.AreEqual(1000, b.DodgePt ?? 0, 1e-9); Assert.AreEqual(5, b.Dur, 1e-9); Assert.IsTrue(b.Good);
            // Tốc chạy khi bị đánh (14586 "400;10"): 40%
            var sp = ProcsOf(Kx(11, "152_1", ("14586", 1))).Single(); Assert.AreEqual(0.4, sp.Buff.Speed ?? 0, 1e-9); Assert.AreEqual("hurt", sp.On);
        }

        [Test]
        public void DongHaiHieuUngDuCaHai()
        {
            var g = Thu(); var c = g.C;
            // Dòng kích hoạt 444 trên Linh Đồ Kiếm (dòng ẩn thứ hai, nhóm 65 mở ở cấp dưỡng thành 6) cấp dòng 5: hai buff ngoại, nội −10%, 50%, 10 giây
            var w = Kx(c.NextId++, "2_30211"); w.Hide.Add(KimXa.Effect(KimXa.LineOf("13088"), 1)); w.Hide.Add(KimXa.Effect(KimXa.LineOf("444"), 5));
            Assert.AreEqual(6, KimXa.UnlockLv(w, 1));
            Assert.AreEqual(0, ProcsOf(w).Count, "dòng ẩn chưa mở không kích");
            w.Fl = 6; Assert.IsTrue(KimXa.Unlocked(w, 1));
            var two = ProcsOf(w);
            CollectionAssert.AreEquivalent(new[] { "pdefdown", "mdefdown" }, two.Select(x => x.Kind).ToArray());
            Assert.IsTrue(two.All(x => Math.Abs(x.V - 0.10) < 1e-9 && Math.Abs(x.Chance - 0.5) < 1e-12 && Math.Abs(x.Dur - 10) < 1e-9));
            // Dòng khi mặc hai hiệu ứng 495 "Nội ngoại phòng +2%": cộng cả tỉ lệ ngoại phòng lẫn nội phòng (trước V4 chỉ ngoại)
            var s0 = Chars.CalcStats(c);
            var it = Kx(c.NextId++, "152_1", ("495", 1)); c.Equip[it.Slot] = it;
            var s1 = Chars.CalcStats(c);
            Assert.AreEqual(s0.PdefP + 0.02, s1.PdefP, 1e-9); Assert.AreEqual(s0.MdefP + 0.02, s1.MdefP, 1e-9);
            // "Công kích +x%" (13735) ra cả ngoại công lẫn nội công
            it.Affix[0] = KimXa.Effect(KimXa.LineOf("13735"), 1); var s2 = Chars.CalcStats(c);
            Assert.Greater(s2.Matk, s0.Matk, "Công kích % thiếu phần nội công"); Assert.Greater(s2.Patk, s0.Patk);
            // "Nội ngoại công +x" (13803): điểm công ngoại, nội cùng vào Sát thương, tính một lần
            Assert.IsFalse(KimXa.WornAt(KimXa.LineOf("13803"), 1, 1, out _, out _));
            Assert.IsTrue(KimXa.WornAt(KimXa.LineOf("495"), 1, 1, out var k495, out var v495)); Assert.AreEqual("mdefP", k495); Assert.AreEqual(0.02, v495, 1e-9);
        }

        [Test]
        public void DongSuKienHutVaKhongChe()
        {
            var g = Thu(); var c = g.C;
            // 13286 "Hút sinh lực/2" cấp 1: 200 sinh lực, luôn kích, giãn cách 2 giây (mã 55)
            var it = Kx(c.NextId++, "152_1", ("13286", 1)); c.Equip[it.Slot] = it; g.Refresh();
            var pr = ProcsOf(it).Single(); Assert.AreEqual("lifesuck", pr.Kind); Assert.AreEqual(200, pr.V, 1e-9); Assert.AreEqual(1, pr.Chance, 1e-12); Assert.AreEqual(2, pr.Cd, 1e-9);
            var m = Near(g, g.Player); var p = g.Player; p.Hp = p.St.HpMax / 2;
            double hp0 = p.Hp, mh0 = m.Hp; Hit(g, p, m);
            Assert.AreEqual(hp0 + 200, p.Hp, 1e-6, "người đánh nhận 200 sinh lực"); Assert.LessOrEqual(m.Hp, mh0 - 200 + 1e-6, "đối phương mất 200 sinh lực");
            // Trong giãn cách: không hút thêm; hết giãn cách thì hút lại
            double hp1 = p.Hp; Hit(g, p, m); Assert.AreEqual(hp1, p.Hp, 1e-6, "giãn cách 2 giây");
            c.Clock += 2.01; Hit(g, p, m); Assert.AreEqual(hp1 + 200, p.Hp, 1e-6);
            // 13281 choáng cấp 3: xác suất 3% (state_none 30 / 10), 3 giây; 13276 giảm tốc 30%; 13285 hút nội lực 4 điểm
            var st = ProcsOf(Kx(12, "152_1", ("13281", 3))).Single(); Assert.AreEqual("stun", st.Kind); Assert.AreEqual(0.03, st.Chance, 1e-12); Assert.AreEqual(3, st.V, 1e-9);
            var sl = ProcsOf(Kx(13, "152_1", ("13276", 2))).Single(); Assert.AreEqual("slow", sl.Kind); Assert.AreEqual(0.3, sl.V, 1e-9); Assert.AreEqual(0.02, sl.Chance, 1e-12); Assert.AreEqual(3, sl.Dur, 1e-9);
            var mp = ProcsOf(Kx(14, "152_1", ("13285", 1))).Single(); Assert.AreEqual("manasuck", mp.Kind); Assert.AreEqual(4, mp.V, 1e-9);
            // 13394 (mã 66): 400 mỗi giây một lần
            var h66 = ProcsOf(Kx(15, "152_1", ("13394", 1))).Single(); Assert.AreEqual(400, h66.V, 1e-9); Assert.AreEqual(1, h66.Cd, 1e-9);
        }

        [Test]
        public void NguoiChoiAoMacKimXaCungKich()
        {
            // Đấu thủ lôi đài (người chơi ảo, bộ não PK) mặc Kim Xà có độc sát: đánh trúng người chơi thì người chơi trúng độc (Game.ActorProcHit)
            var c = Chars.SimChar("Đấu sĩ", BotConfig.DefaultBot(), "tho"); c.Lvl = 30; c.Fame = 300; c.Side = Points.SIDE_TONG;
            var g = new Game(c, 11); g.Refresh();
            Assert.IsTrue(g.StartDuel(1)); var foe = g.Mobs.Find(x => x.Id == g.Duel.MobId); Assert.IsNotNull(foe);
            var dc = g.Duel.Char; var it = Kx(dc.NextId++, "153_1", ("13126", 2)); dc.Equip[it.Slot] = it;
            Assert.GreaterOrEqual(g.ProcCount(foe), 1, "đấu thủ mặc Kim Xà có dòng kích hoạt");
            var b = HitTill(g, foe, g.Player, "proc:kx:13126:0");
            Assert.IsNotNull(b, "đấu thủ đánh trúng người chơi mà độc sát Kim Xà không kích");
            Assert.AreEqual(20, b.Dps ?? 0, 1e-9); Assert.AreEqual(foe.Id, b.Src);
        }

        [Test]
        public void KhongTinhHaiLan()
        {
            // Dòng 251 có hàng trong attrs.tsv và trong bảng dưỡng thành: món dưỡng thành chỉ ra một dòng kích hoạt (KimXa.Procs thay Jx2Attrs.AddProcs)
            var g = Thu(); var c = g.C;
            var it = Kx(c.NextId++, "152_1", ("251", 1)); c.Equip[it.Slot] = it; g.Refresh();
            var mine = g.ProcsOf(g.Player).Where(x => x.Id != null && x.Id.Contains("251")).ToList();
            Assert.AreEqual(1, mine.Count, string.Join(",", mine.Select(x => x.Id))); Assert.AreEqual("kx:251:0", mine[0].Id);
            Assert.AreEqual(50, mine[0].Buff.Dps ?? 0, 1e-9, "251 \"500;500\" cấp 1: 50 điểm mỗi giây");
        }

        [Test]
        public void DaQuyDocSat()
        {
            // Hắc Diệu cấp 1 ở vũ khí: độc sát 40 điểm mỗi giây (400 / 10), 100%, 1 giây; hai viên cộng dồn
            var w = new Item { Id = 9100, Slot = "weapon", Lvl = 1, Q = 1, Dur = 100, DurMax = 100, Affix = new List<Affix>(), Gem = new List<double> { 401, 1, 0 } };
            var l = new List<ProcLine>(); Gem.Procs(w, l); Assert.AreEqual(1, l.Count); Assert.AreEqual(40, l[0].Buff.Dps ?? 0, 1e-9); Assert.AreEqual(1, l[0].Chance, 1e-12); Assert.AreEqual(1, l[0].Dur, 1e-9);
            w.Gem[1] = 402; l.Clear(); Gem.Procs(w, l); Assert.AreEqual(120, l[0].Buff.Dps ?? 0, 1e-9);
            // Đá khác ô không có độc sát; viên ở mũ không kích
            var h = new Item { Id = 9101, Slot = "helm", Lvl = 1, Q = 1, Dur = 100, DurMax = 100, Affix = new List<Affix>(), Gem = new List<double> { 401 } };
            l.Clear(); Gem.Procs(h, l); Assert.AreEqual(0, l.Count);
            Assert.AreEqual("Kèm theo độc sát: 40 (đánh trúng, 1 giây)", Gem.Text(Gem.Def(Gem.Key(4, 1)), 3));
            // Trong trận: người chơi đánh trúng thì quái trúng độc
            var g = Thu(); var c = g.C; w.Gem[1] = 1; c.Equip["weapon"] = w; g.Refresh();
            var m = Near(g, g.Player); Hit(g, g.Player, m);
            var b = m.Buffs.Find(x => x.Id == "proc:gem:poison"); Assert.IsNotNull(b, "độc sát của Hắc Diệu không kích"); Assert.AreEqual(40, b.Dps ?? 0, 1e-9);
        }

        [Test]
        public void ChuTheDo()
        {
            Affix A(string j, int n) => KimXa.Effect(KimXa.LineOf(j), n) ?? new Affix { K = "x", V = 0, J = j, L = n };
            Assert.AreEqual("Tấn công khiến tổng nội ngoại phòng đối phương -10% (xác suất 50%, 10 giây)", KimXa.LineText(A("444", 5)));
            Assert.AreEqual("Kèm theo độc sát: 16 (1 giây)", KimXa.LineText(A("13126", 1)));
            Assert.AreEqual("Khi bị tấn công có thể tăng né tránh của bản thân 1.000 (xác suất 20%, 5 giây)", KimXa.LineText(A("13473", 1)));
            Assert.AreEqual("Hút sinh lực 200 (giãn cách 2 giây)", KimXa.LineText(A("13286", 1)));
            Assert.AreEqual("2% tỉ lệ khiến cho đối phương giảm tốc 3 giây", KimXa.LineText(A("13276", 2)));
            Assert.AreEqual("Nội ngoại phòng +2%", KimXa.LineText(A("495", 1)));
            StringAssert.EndsWith("(chưa có tác dụng)", KimXa.LineText(A("14096", 1)));
            // Dòng không có lời gốc in như dòng đồ
            Assert.AreEqual(Jx2Attrs.Lines(new[] { A("13088", 1) })[0], KimXa.LineText(A("13088", 1)));
        }
    }
}
