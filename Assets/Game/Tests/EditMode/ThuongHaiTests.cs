// Thương Hải Châu (docs/thiet-ke/thuong-hai-chau.md, Data/ThuongHai.cs, Sim/Game.ThuongHai.cs): dữ liệu server, sinh châu, giám định,
// tôi luyện, tách, bộ, luật đeo, chỉ số vào CalcStats, save bản 24.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Save;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class ThuongHaiTests
    {
        /// <summary>Nhân vật đã vào phái, cấp 100 (đủ điều kiện mở Thương Hải Châu), ở kiểu PK Luyện công</summary>
        static Game Ready()
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 7); g.StartTest("vodang", "daogia");
            g.C.Lvl = 100; g.Refresh(); g.Events.Clear(); return g;
        }
        static LpPearl Find(string name, int lv) { foreach (var p in ThuongHai.PEARLS) if (p.Name == name && p.Lv == lv) return p; return null; }

        [Test]
        public void DuLieuServer()
        {
            // 560 châu (20 loại × cấp 1–7, server không có Vạn Tượng), trị gấp 10: Vọng Thư +5 → 50 Sức mạnh
            Assert.AreEqual(560, ThuongHai.PEARLS.Length);
            var vt = Find("Nguyệt-Vọng Thư", 1); Assert.IsNotNull(vt); Assert.AreEqual(2, vt.Cat);
            var m1 = ThuongHai.Main(vt)[0]; Assert.AreEqual("coluc", m1.K); Assert.AreEqual(5, m1.V, 1e-9);
            Assert.AreEqual(50, ThuongHai.Main(Find("Nguyệt-Vọng Thư", 7))[0].V, 1e-9);
            var hu = ThuongHai.Main(Find("Nguyệt-Hồn Uyên", 7))[0]; Assert.AreEqual("allPot5", hu.K, "state_add_allability là tất cả thuộc tính"); Assert.AreEqual(50, hu.V, 1e-9);
            // tôi luyện: lần 1 tốn 10 vàng, 20 bột; tối đa 20 lần; tỉ lệ cấp 3 lần 1 là 20%, lần 5 luôn trúng, cấp 7 luôn trúng
            CollectionAssert.AreEqual(new[] { 20, 20, 20, 20, 20, 20, 20 }, ThuongHai.QUENCH_MAX);
            Assert.AreEqual(10, ThuongHai.QUENCH[0, 2, 0], 1e-9); Assert.AreEqual(20, ThuongHai.QUENCH[0, 2, 1], 1e-9); Assert.AreEqual(2000, ThuongHai.QUENCH[0, 2, 2], 1e-9);
            Assert.AreEqual(10000, ThuongHai.QUENCH[4, 2, 2], 1e-9); Assert.AreEqual(10000, ThuongHai.QUENCH[0, 6, 2], 1e-9);
            Assert.AreEqual(200, ThuongHai.QUENCH[19, 2, 0], 1e-9); Assert.AreEqual(400, ThuongHai.QUENCH[19, 2, 1], 1e-9);
            CollectionAssert.AreEqual(new[] { 10, 20, 30, 60, 100, 150, 200 }, ThuongHai.DISASM);
            // 25 bộ, bảy loại theo thứ tự ô; Vị Ương cộng cả Sức mạnh và Gân cốt
            var ids = new HashSet<int>(); foreach (var s in ThuongHai.SUITS) ids.Add(s.Id); Assert.AreEqual(25, ids.Count);
            LpSuit vu = null; foreach (var s in ThuongHai.SUITS) if (s.Name == "Vị Ương" && s.Lv == 1) vu = s;
            Assert.IsNotNull(vu); CollectionAssert.AreEqual(new[] { 7, 5, 10, 16, 17, 4, 9 }, vu.Perm);
            var sa = ThuongHai.SuitAffixes(vu); Assert.IsTrue(sa.Exists(a => a.K == "coluc" && Math.Abs(a.V - 25) < 1e-9)); Assert.IsTrue(sa.Exists(a => a.K == "thechat" && Math.Abs(a.V - 25) < 1e-9));
            // đủ loại châu ra được khi giám định
            int live = 0; foreach (var p in ThuongHai.PEARLS) if (p.Lv == 1 && ThuongHai.MainLive(p)) live++;
            TestContext.Progress.WriteLine($"Châu cấp 1 có dòng chính có tác dụng: {live}/80");
            Assert.Greater(live, 40);
            // Ngự Kình (loại nào cũng có): hộ giáp ngoại và nội
            LpPearl nk = null; foreach (var p in ThuongHai.PEARLS) if (p.Name == "Thiên-Ngự Kình" && p.Lv == 7) nk = p;
            var am = ThuongHai.Main(nk); Assert.AreEqual(2, am.Count); Assert.AreEqual("parmor", am[0].K); Assert.AreEqual(80, am[0].V, 1e-9); Assert.AreEqual("marmor", am[1].K);
        }

        [Test]
        public void SinhChauVaGiamDinh()
        {
            var rng = new Rng(3);
            // số dòng phụ theo cấp 0, 0, 1, 1, 2, 3, 4; không lặp dòng
            int[] want = { 0, 0, 1, 1, 2, 3, 4 };
            for (int lv = 1; lv <= 7; lv++)
            {
                var p = Find("Nguyệt-Vọng Thư", lv); var it = ThuongHai.Make(p, 1, rng, false);
                Assert.AreEqual(ThuongHai.SLOT, it.Slot); Assert.AreEqual(lv, it.Lvl); Assert.AreEqual("Nguyệt-Vọng Thư(cấp " + lv + ")", it.Name);
                Assert.AreEqual("m" + p.Main, it.Affix[0].J);
                var js = new HashSet<string>(); foreach (var a in it.Affix) js.Add(a.J); Assert.LessOrEqual(js.Count - 1, want[lv - 1], "số dòng phụ");
                var seen = new HashSet<string>(); foreach (var a in it.Affix) Assert.IsTrue(seen.Add(a.J + ":" + a.K), "dòng không lặp");
            }
            // giám định chỉ ra châu đúng cấp, dòng chính có tác dụng
            for (int i = 0; i < 200; i++) { var p = ThuongHai.Identify(4, rng); Assert.IsNotNull(p); Assert.AreEqual(4, p.Lv); Assert.IsTrue(ThuongHai.MainLive(p)); }
        }

        [Test]
        public void MoTinhNangVaDeoChau()
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g0 = new Game(c, 7);
            StringAssert.Contains("môn phái", g0.PearlWhy(), "Tân Thủ chưa dùng được");
            var g = Ready(); Assert.IsNull(g.PearlWhy());
            g.C.Lvl = 80; StringAssert.Contains("100", g.PearlWhy(), "chưa đủ cấp, chưa trùng sinh"); g.C.Rebirth = 1; Assert.IsNull(g.PearlWhy(), "đã trùng sinh thì mở"); g.C.Lvl = 100; g.C.Rebirth = 0;
            // giám định vào Tráp
            g.C.Mats[ThuongHai.Unid(5, false)] = 3;
            Assert.IsTrue(g.IdentifyPearl(5, false)); Assert.AreEqual(2, g.UnidCount(5, false), 1e-9); Assert.AreEqual(1, g.C.PearlBag.Count);
            // đeo Vọng Thư cấp 7: Sức mạnh +50 vào tiềm năng
            int si = Array.IndexOf(Attrs.ATTR_IDS, "coluc"); double str0 = g.Player.St.Pts[si];
            var vt = ThuongHai.Make(Find("Nguyệt-Vọng Thư", 7), g.C.NextId++, new Rng(1), false); vt.Affix.RemoveAll(a => a.J != "m" + ThuongHai.Of(vt).Main); g.C.PearlBag.Add(vt);
            Assert.IsTrue(g.EquipPearl(vt.Id, 1)); Assert.AreEqual(str0 + 50, g.Player.St.Pts[si], 1e-9);
            // cùng loại (Nguyệt) hay cùng dòng chính thì không đeo thêm được
            var hk = ThuongHai.Make(Find("Nguyệt-Hải Kính", 3), g.C.NextId++, new Rng(1), false); g.C.PearlBag.Add(hk);
            StringAssert.Contains("cùng loại", g.EquipPearlWhy(hk.Id, 2));
            // chỉ đổi châu ở kiểu Luyện công
            g.C.Pk.Mode = "chien1"; StringAssert.Contains("Luyện Công", g.UnequipPearlWhy(1)); g.C.Pk.Mode = "luyen";
            Assert.IsTrue(g.UnequipPearl(1)); Assert.AreEqual(str0, g.Player.St.Pts[si], 1e-9, "tháo ra thì mất chỉ số");
            // tách: châu cấp 7 ra 200 bột; viên chưa giám định chỉ cấp 1–3 tách được
            Assert.IsTrue(g.SplitPearl(vt.Id)); Assert.AreEqual(200, g.C.Mats[ThuongHai.DUST], 1e-9);
            Assert.IsFalse(g.SplitUnid(5, false)); g.C.Mats[ThuongHai.Unid(2, false)] = 1; Assert.IsTrue(g.SplitUnid(2, false)); Assert.AreEqual(220, g.C.Mats[ThuongHai.DUST], 1e-9);
        }

        [Test]
        public void ToiLuyen()
        {
            var g = Ready();
            var lo = ThuongHai.Make(Find("Nguyệt-Vọng Thư", 2), g.C.NextId++, new Rng(1), false); g.C.PearlBag.Add(lo);
            StringAssert.Contains("không thể Tôi Luyện", g.QuenchPearlWhy(lo.Id), "dưới cấp 3");
            // châu cấp 7 (luôn trúng): mỗi lần một dòng phụ tăng một mức, số lần tăng; tốn 10n vàng và 20n bột
            var it = ThuongHai.Make(Find("Nguyệt-Vọng Thư", 7), g.C.NextId++, new Rng(2), false); g.C.PearlBag.Add(it);
            var sj = new HashSet<string>(); foreach (var a in it.Affix) if (a.J.StartsWith("s")) sj.Add(a.J); Assert.AreEqual(4, sj.Count, "cấp 7 có 4 dòng phụ");
            g.C.Mats[ThuongHai.DUST] = 100000; g.C.Money = Economy.Vang(100000);
            double L(Item x) { double s0 = 0; var seenJ = new HashSet<string>(); foreach (var a in x.Affix) if (seenJ.Add(a.J)) s0 += a.L ?? 0; return s0; }
            double sumL0 = L(it);
            double money0 = g.C.Money;
            Assert.IsTrue(g.QuenchPearl(it.Id)); Assert.AreEqual(1, it.Plus, 1e-9);
            Assert.AreEqual(Economy.Vang(10), money0 - g.C.Money, 1e-6); Assert.AreEqual(100000 - 20, g.C.Mats[ThuongHai.DUST], 1e-9);
            for (int i = 1; i < 20; i++) Assert.IsTrue(g.QuenchPearl(it.Id));
            Assert.AreEqual(sumL0 + 20, L(it), 1e-9, "cấp 7 trúng cả 20 lần");
            Assert.AreEqual("m" + ThuongHai.Of(it).Main, it.Affix[0].J); Assert.AreEqual(50, it.Affix[0].V, 1e-9, "dòng chính không đổi");
            StringAssert.Contains("không cần Tôi Luyện", g.QuenchPearlWhy(it.Id), "đủ 20 lần");
            // dòng phụ sau n lần trúng = khởi đầu + n × mức tăng (Sức mạnh +10, mỗi lần +2)
            var s82 = ThuongHai.Sub(ThuongHai.Attr(82), 5)[0]; Assert.AreEqual("coluc", s82.K); Assert.AreEqual(20, s82.V, 1e-9);
        }

        /// <summary>Chọn 7 châu cấp lv đúng thứ tự loại của bộ, mỗi dòng chính một viên, dòng chính có tác dụng (quay lui); null nếu không ráp được</summary>
        static LpPearl[] Assign(int[] perm, int lv)
        {
            var pick = new LpPearl[perm.Length]; var used = new HashSet<int>();
            bool Go(int i)
            {
                if (i == perm.Length) return true;
                foreach (var p in ThuongHai.PEARLS)
                {
                    if (p.Cat != perm[i] || p.Lv != lv || !ThuongHai.MainLive(p) || used.Contains(p.Main)) continue;
                    pick[i] = p; used.Add(p.Main); if (Go(i + 1)) return true; used.Remove(p.Main);
                }
                return false;
            }
            return Go(0) ? pick : null;
        }

        [Test]
        public void BoChau()
        {
            // bảy châu đúng loại và thứ tự ô của một bộ ráp được bằng các dòng game đã có; một ô cấp thấp hơn thì cấp bộ bằng cấp thấp nhất
            LpSuit suit = null; LpPearl[] hi = null, lo = null;
            foreach (var s in ThuongHai.SUITS)
                if (s.Lv == 5 && (hi = Assign(s.Perm, 5)) != null && (lo = Assign(s.Perm, 3)) != null) { suit = s; break; }
            Assert.IsNotNull(suit, "có bộ ráp được");
            TestContext.Progress.WriteLine("Bộ thử: " + suit.Name);
            var g = Ready(); var rng = new Rng(9);
            for (int i = 0; i < 7; i++)
            {
                var it = ThuongHai.Make(i == 3 ? lo[i] : hi[i], g.C.NextId++, rng, false); g.C.PearlBag.Add(it);
                Assert.IsTrue(g.EquipPearl(it.Id, i + 1), g.EquipPearlWhy(it.Id, i + 1));
            }
            var on = ThuongHai.Suit(g.C.Pearls); Assert.IsNotNull(on); Assert.AreEqual(suit.Name, on.Name); Assert.AreEqual(3, on.Lv, "cấp bộ bằng cấp thấp nhất");
            Assert.Greater(ThuongHai.SuitAffixes(on).Count, 0);
            // đổi chỗ hai ô thì không còn bộ
            var a1 = g.C.Pearls["1"]; var a2 = g.C.Pearls["2"];
            if (ThuongHai.Of(a1).Cat != ThuongHai.Of(a2).Cat)
            {
                Assert.IsTrue(g.EquipPearl(a1.Id, 2)); Assert.AreSame(a1, g.C.Pearls["2"]); Assert.AreSame(a2, g.C.Pearls["1"]);
                Assert.IsNull(ThuongHai.Suit(g.C.Pearls));
            }
        }

        [Test]
        public void BoChauLuuPhai()
        {
            // bộ cấp 7 có dòng riêng của Thiền Tăng (lưu phái 3): Kim Cang Bất Hoại giảm chờ 1080 khung (60 giây), Đại Lực Kim Cang Chỉ +10%
            // (bộ cấp 6 chỉ có dòng giảm chờ)
            var s = Array.Find(ThuongHai.SUITS, x => x.Lv == 7 && Array.Exists(x.Lines, l => l.Route == 3 && l.Magic == ThuongHai.SPEC_DMG));
            Assert.IsNotNull(s, "bộ cấp 7 có dòng riêng lưu phái");
            Assert.IsTrue(ThuongHai.SkillLine(Array.Find(s.Lines, l => l.Route == 3 && l.Magic == ThuongHai.SPEC_CD), out var cdId, out var cdV));
            Assert.AreEqual("jx50", cdId); Assert.AreEqual(1080, cdV, 1e-9);
            Assert.IsTrue(ThuongHai.SkillLine(Array.Find(s.Lines, l => l.Route == 3 && l.Magic == ThuongHai.SPEC_DMG), out var dmgId, out var dmgV));
            Assert.AreEqual("jx56", dmgId); Assert.AreEqual(10, dmgV, 1e-9);
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 7); g.StartTest("thieulam", "jx3"); g.C.Lvl = 100; g.Refresh();
            double cd0 = g.SkillAt("jx50").Cd, k0 = g.SkillAt("jx56").Coef;
            Assert.Greater(cd0, 0); Assert.Greater(k0, 0);
            var rng = new Rng(3);
            for (int i = 0; i < 7; i++) g.C.Pearls[(i + 1).ToString()] = ThuongHai.Make(Array.Find(ThuongHai.PEARLS, p => p.Cat == s.Perm[i] && p.Lv == 7), g.C.NextId++, rng, false);
            g.Refresh();
            Assert.AreEqual(s.Id, ThuongHai.Suit(g.C.Pearls).Id);
            Assert.AreEqual(Math.Max(Math.Min(cd0, 0.5), cd0 - 60), g.SkillAt("jx50").Cd, 1e-9, "giảm chờ 60 giây");
            Assert.AreEqual(k0 * 1.1, g.SkillAt("jx56").Coef, 1e-9, "sát thương +10%");
            // nhánh khác không nhận dòng riêng của Thiền Tăng
            g.C.Branch = "jx2"; g.Refresh(); Assert.AreEqual(cd0, g.SkillAt("jx50").Cd, 1e-9);
        }

        [Test]
        public void ChuHienThi()
        {
            // dòng của món: dòng chính trước (trị bảng chia 10), mỗi mã dòng một lần; chữ JX2 thay /v1 bằng trị
            var it = ThuongHai.Make(Find("Nguyệt-Vọng Thư", 7), 1, new Rng(2), false);
            var ls = ThuongHai.LinesOf(it);
            Assert.IsTrue(ls[0].Main); Assert.AreEqual(50, ls[0].V, 1e-9); Assert.AreEqual(4, ls.FindAll(l => !l.Main).Count);
            StringAssert.Contains("50", ThuongHai.Fill(ls[0].Desc, "50")); StringAssert.DoesNotContain("/v1", ThuongHai.Fill(ls[0].Desc, "50"));
            // bộ: 25 bộ; dòng chung có trị; dòng riêng lưu phái chỉ hiện cho đúng nhánh, hai loại cùng chữ gộp làm một
            Assert.AreEqual(25, ThuongHai.SuitList().Count);
            var s7 = ThuongHai.SuitAt(1, 7); Assert.IsNotNull(s7);
            var tt = ThuongHai.SuitTexts(s7, "jx3");
            Assert.IsTrue(tt.Exists(t => t.HasV && !t.Route)); Assert.AreEqual(1, tt.FindAll(t => t.Route).Count); Assert.IsTrue(tt.Find(t => t.Route).Live);
            Assert.AreEqual(0, ThuongHai.SuitTexts(s7, null).FindAll(t => t.Route).Count);
            Assert.AreEqual(0, ThuongHai.SuitTexts(ThuongHai.SuitAt(1, 5), "jx3").FindAll(t => t.Route).Count, "bộ cấp 5 không có dòng lưu phái");
            // tranh: ô của món châu theo loại, cấp; tranh "lp:<ô>" của viên chưa giám định
            Assert.AreEqual(ThuongHai.Cell(ThuongHai.Of(it)), ThuongHai.CellOf(it));
            Assert.AreEqual(ThuongHai.CellUnid(3), ThuongHai.ArtCell(ThuongHai.Look(ThuongHai.Unid(3, true)).Art));
            Assert.AreEqual(-1, ThuongHai.ArtCell("jx2goods:1"));
            // món xếp chồng hiện trong Hành trang: viên chưa giám định (thường rồi khóa), Bột Trân Châu
            var mats = new JsMap<double>(); mats[ThuongHai.Unid(3, false)] = 2; mats[ThuongHai.Unid(3, true)] = 1; mats[ThuongHai.DUST] = 5;
            CollectionAssert.AreEqual(new[] { "thc_3", "thc_3_k", ThuongHai.DUST }, ThuongHai.BagOwned(mats));
        }

        [Test]
        public void DongMoThem()
        {
            LpPearl ByMain(int attr, int lv) { foreach (var p in ThuongHai.PEARLS) if (p.Main == attr && p.Lv == lv) return p; return null; }
            Item Wear(Game g, int attr)
            {
                var it = ThuongHai.Make(ByMain(attr, 7), g.C.NextId++, new Rng(1), false); it.Affix.RemoveAll(a => a.J != "m" + attr);
                g.C.PearlBag.Add(it); Assert.IsTrue(g.EquipPearl(it.Id, 1)); return it;
            }
            var g = Ready();
            // điểm công Thủy (dòng 43) cấp 7: +14 vào Stats.EleAtk hệ Thủy như Văn Sức
            VanSuc.EleKey("ea_thuy", out _, out int ew); Wear(g, 43);
            Assert.IsNotNull(g.Player.St.EleAtk); Assert.AreEqual(14, g.Player.St.EleAtk[ew], 1e-9); Assert.IsTrue(g.UnequipPearl(1));
            // hạ địch hồi sinh lực (dòng 25, trị /v3) cấp 7: 5000 / 10
            double kh = g.Player.St.KillHp; var k = Wear(g, 25);
            Assert.AreEqual(kh + 500, g.Player.St.KillHp, 1e-9); StringAssert.Contains("500", ThuongHai.Fill(ThuongHai.LinesOf(k)[0].Desc, "500"));
            Assert.IsTrue(g.UnequipPearl(1));
            // kích hoạt khi đánh trúng (dòng 18, state_physical_parmor_per_dec) cấp 7: 20% làm phần trăm điểm ngoại phòng địch giảm 9% trong 10
            // giây như dòng đồ cùng magic (kiểu pdefdown của Jx2Attrs.ProcKind, ApplyProc dựng Buff), không cộng vào chỉ số; trước 29/12/2026 giảm
            // tỉ lệ phòng (Buff.PdefR)
            var d = Wear(g, 18);
            Assert.AreEqual(ThuongHai.PROC_K + "pdefP", d.Affix[0].K, "châu mới lưu khóa phần trăm điểm phòng");
            Assert.IsFalse(ThuongHai.Affixes(g.C).Exists(a => a.K.StartsWith(ThuongHai.PROC_K)));
            var procs = new List<ProcLine>(); ThuongHai.Procs(g.C, procs);
            Assert.AreEqual(1, procs.Count); Assert.AreEqual("pdefdown", procs[0].Kind); Assert.IsNull(procs[0].Buff, "không còn Buff mẫu giảm tỉ lệ phòng");
            Assert.AreEqual(0.09, procs[0].V, 1e-9); Assert.AreEqual(0.2, procs[0].Chance, 1e-9); Assert.AreEqual(10, procs[0].Dur, 1e-9);
            StringAssert.Contains("xác suất 20%", ThuongHai.LinesOf(d)[0].Desc); Assert.IsTrue(g.UnequipPearl(1));
            // bỏ qua giảm thọ thương (dòng 58) cấp 7: 14% trừ vào xác suất giảm nửa sát thương của người bị đánh
            Wear(g, 58); Assert.AreEqual(0.14, g.Player.St.IgnHalf, 1e-9);
            // giám định ra được các viên này (dòng chính có tác dụng)
            foreach (var a in new[] { 43, 25, 18, 68 }) Assert.IsTrue(ThuongHai.MainLive(ByMain(a, 7)) || ByMain(a, 7) == null, "dòng " + a);
        }

        static readonly MethodInfo HIT = typeof(Game).GetMethod("Hit", BindingFlags.NonPublic | BindingFlags.Instance);
        static readonly MethodInfo APPLY = typeof(Game).GetMethod("ApplyProc", BindingFlags.NonPublic | BindingFlags.Instance);
        /// <summary>src đánh trúng dst một đòn thường rất nhẹ (hệ số 0,01, không chết)</summary>
        static void Hit(Game g, Actor src, Actor dst) => HIT.Invoke(g, new object[] { src, dst, 0.01, null });
        /// <summary>Món châu cấp lv có dòng chính attr, chỉ giữ dòng chính</summary>
        static Item MainOnly(LacKiem.Sim.Char c, int attr, int lv = 7)
        {
            var p = ThuongHai.PEARLS.First(x => x.Main == attr && x.Lv == lv);
            var it = ThuongHai.Make(p, c.NextId++, new Rng(1), false); it.Affix.RemoveAll(a => a.J != "m" + attr); return it;
        }
        /// <summary>Đặt thẳng món châu it vào ô slot (bỏ qua luật mỗi loại một viên để thử cộng dồn) rồi dựng lại chỉ số, dòng kích hoạt</summary>
        static void Put(Game g, Item it, int slot) { g.C.Pearls[slot.ToString()] = it; g.Refresh(); }
        /// <summary>src đánh dst tới khi dst mang tăng sức xấu id (tối đa 120 đòn); dst bỏ né để đòn nào cũng trúng</summary>
        static Buff HitTill(Game g, Actor src, Actor dst, string id)
        {
            dst.St.DodgeR = 0; Buff b = null;
            for (int i = 0; i < 120 && b == null && src.Hp > 0 && dst.Hp > 0; i++) { Hit(g, src, dst); b = dst.Buffs.Find(x => x.Id == id); }
            return b;
        }

        [Test]
        public void ChauGiamPhongCungDuongDo()
        {
            if (!Jx2Items.LoadDefault() || !Jx2Attrs.Loaded) Assert.Ignore("chưa có Jx2Data/items.tsv, attrs.tsv (chạy Tools/Jx2Gen/gen_items.py)");
            // Một bảng kiểu cho mọi nguồn: châu dòng 18, 60 và đồ dòng 382 cùng magic state_physical_parmor_per_dec ra cùng kiểu pdefdown
            Assert.AreEqual("pdefdown", Jx2Attrs.ProcKind("state_physical_parmor_per_dec")); Assert.AreEqual("mdefdown", Jx2Attrs.ProcKind("state_magic_parmor_per_dec"));
            Assert.AreEqual("pdefptdown", Jx2Attrs.ProcKind("state_physical_def_point_dec")); Assert.IsNull(Jx2Attrs.ProcKind("state_armor_dec")); Assert.IsNull(Jx2Attrs.ProcKind(null));
            var l382 = new List<ProcLine>(); Jx2Attrs.AddProcs(Jx2Attrs.Line(Jx2Attrs.Get("382"), 5, 0.5, 60), l382);
            Assert.AreEqual(1, l382.Count); Assert.AreEqual("pdefdown", l382[0].Kind);

            var g = Ready(); Put(g, MainOnly(g.C, 18), 1);
            var m = g.Mobs.First(x => x.Hp > 0 && x.Kind == "mob"); m.St.PdefP = 0.3; m.St.MdefP = 0.3;
            double pd = m.St.Pdef, md = m.St.Mdef; Assert.Greater(pd, 0); Assert.Greater(md, 0);
            var b = HitTill(g, g.Player, m, "gear:lp:pdefdown");
            Assert.IsNotNull(b, "châu dòng 18 không kích");
            Assert.AreEqual("Giảm ngoại phòng", b.Name); Assert.AreEqual(-0.09, b.PdefP ?? 0, 1e-9); Assert.AreEqual(10, b.Dur, 1e-9); Assert.AreEqual(g.Player.Id, b.Src);
            Assert.IsTrue(b.PdefR == null && b.MdefR == null && b.MdefP == null && b.Pdef == null && b.Mdef == null && b.DefP == null, "châu ngoại đụng tới tỉ lệ phòng hay nội phòng");
            // Điểm ngoại phòng giảm đúng 9%, nội phòng, tỉ lệ phòng không đổi
            m.Buffs.RemoveAll(x => x != b); var s = g.StNow(m);
            Assert.AreEqual(pd * (1 - 0.09), s.Pdef, 1e-9); Assert.AreEqual(md, s.Mdef, 1e-9);
            Assert.AreEqual(0.3, m.St.PdefP, 1e-12); Assert.IsFalse(m.Buffs.Exists(x => x.PdefR != null || x.MdefR != null));
            // Dòng đồ 382 cùng magic gắn vào cùng trường Buff.PdefP, cộng với phần của châu
            APPLY.Invoke(g, new object[] { l382[0], m, null, null });
            var bd = m.Buffs.Find(x => x.Id == "gear:382:0"); Assert.IsNotNull(bd); Assert.AreEqual("Giảm ngoại phòng", bd.Name); Assert.AreEqual(-l382[0].V, bd.PdefP ?? 0, 1e-12);
            Assert.AreEqual(pd * (1 - 0.09 - l382[0].V), g.StNow(m).Pdef, 1e-9);

            // Dòng 20 (nội) chỉ giảm nội phòng
            Put(g, MainOnly(g.C, 20), 1);
            m.Buffs.Clear(); var bm = HitTill(g, g.Player, m, "gear:lp:mdefdown");
            Assert.IsNotNull(bm, "châu dòng 20 không kích"); Assert.AreEqual("Giảm nội phòng", bm.Name); Assert.AreEqual(-0.09, bm.MdefP ?? 0, 1e-9);
            Assert.IsTrue(bm.PdefP == null && bm.PdefR == null && bm.MdefR == null && bm.Pdef == null);
            m.Buffs.RemoveAll(x => x != bm); s = g.StNow(m);
            Assert.AreEqual(pd, s.Pdef, 1e-9); Assert.AreEqual(md * (1 - 0.09), s.Mdef, 1e-9);

            // Nhiều viên cùng kiểu cộng dồn thành một hiệu ứng (dòng chính 18 cấp 7 + dòng phụ 60 khởi đầu 1%), xác suất, số giây lấy lớn nhất
            Put(g, MainOnly(g.C, 18), 1);
            var sub = MainOnly(g.C, 18); sub.Affix = ThuongHai.Sub(ThuongHai.Attr(60), 0); Put(g, sub, 2);
            var procs = new List<ProcLine>(); ThuongHai.Procs(g.C, procs);
            Assert.AreEqual(1, procs.Count); Assert.AreEqual("pdefdown", procs[0].Kind); Assert.AreEqual(0.10, procs[0].V, 1e-9); Assert.AreEqual(0.2, procs[0].Chance, 1e-9);
        }

        [Test]
        public void ChauKhoaCuVanDung()
        {
            // Châu lưu trước 29/12/2026 mang khóa lpp_pdefR, lpp_mdefR: kiểu lấy theo loại hiệu ứng của dòng (mã trong Affix.J) nên vẫn ra phần trăm
            // điểm phòng đúng loại, không cần đổi save
            var g = Ready();
            var a = MainOnly(g.C, 18); a.Affix[0].K = ThuongHai.PROC_K + "pdefR"; Put(g, a, 1);
            var b = MainOnly(g.C, 20); b.Affix[0].K = ThuongHai.PROC_K + "mdefR"; Put(g, b, 2);
            var procs = new List<ProcLine>(); ThuongHai.Procs(g.C, procs);
            CollectionAssert.AreEqual(new[] { "pdefdown", "mdefdown" }, procs.Select(x => x.Kind).ToArray());
            Assert.IsTrue(procs.All(x => x.Buff == null && Math.Abs(x.V - 0.09) < 1e-9 && Math.Abs(x.Chance - 0.2) < 1e-9 && Math.Abs(x.Dur - 10) < 1e-9));
            // Khóa cũ và khóa mới cùng loại gộp làm một hiệu ứng
            Put(g, MainOnly(g.C, 18), 3);
            procs.Clear(); ThuongHai.Procs(g.C, procs);
            Assert.AreEqual(2, procs.Count); Assert.AreEqual(0.18, procs.First(x => x.Kind == "pdefdown").V, 1e-9);
            // Giảm điểm phòng (dòng 17) cũng đi ApplyProc như dòng đồ (Buff.Pdef âm)
            g.C.Pearls.Clear();
            var p17 = MainOnly(g.C, 17); Put(g, p17, 1);
            procs.Clear(); ThuongHai.Procs(g.C, procs);
            Assert.AreEqual(1, procs.Count); Assert.AreEqual("pdefptdown", procs[0].Kind); Assert.AreEqual(p17.Affix[0].V, procs[0].V, 1e-9); Assert.Greater(procs[0].V, 1);
        }

        [Test]
        public void NguoiChoiAoDeoChauGiamPhongNguoiChoi()
        {
            if (!Jx2Items.LoadDefault() || !Jx2Attrs.Loaded) Assert.Ignore("chưa có Jx2Data/items.tsv, attrs.tsv (chạy Tools/Jx2Gen/gen_items.py)");
            // Đấu thủ lôi đài (người chơi ảo, bộ não PK) đeo châu dòng 18: đánh trúng người chơi thì người chơi nhận giảm phần trăm điểm ngoại phòng
            // như dòng đồ (Game.ActorProcHit, cùng CharProcs với người chơi)
            var c = Chars.SimChar("Đấu sĩ", BotConfig.DefaultBot(), "tho"); c.Lvl = 30; c.Fame = 300; c.Side = Points.SIDE_TONG;
            var g = new Game(c, 11); g.Refresh();
            Assert.IsTrue(g.StartDuel(1)); var foe = g.Mobs.Find(x => x.Id == g.Duel.MobId); Assert.IsNotNull(foe);
            var dc = g.Duel.Char; Assert.AreNotEqual("tanthu", dc.Sect);
            dc.Rebirth = Math.Max(1, dc.Rebirth); dc.Pearls ??= new JsMap<Item>(); dc.Pearls["1"] = MainOnly(dc, 18);
            Assert.GreaterOrEqual(g.ProcCount(foe), 1, "đấu thủ đeo châu có dòng kích hoạt");
            var b = HitTill(g, foe, g.Player, "gear:lp:pdefdown");
            Assert.IsNotNull(b, "đấu thủ đánh trúng người chơi mà châu nó đeo không kích");
            Assert.AreEqual("Giảm ngoại phòng", b.Name); Assert.AreEqual(-0.09, b.PdefP ?? 0, 1e-9); Assert.AreEqual(foe.Id, b.Src);
            Assert.IsNull(b.PdefR); Assert.IsNull(b.MdefP);
        }

        [Test]
        public void DongTheoEngine()
        {
            LpPearl ByMain(int attr, int lv) { foreach (var p in ThuongHai.PEARLS) if (p.Main == attr && p.Lv == lv) return p; return null; }
            var g = Ready();
            double Wear(int attr, Func<Stats, double> f)
            {
                double v0 = f(g.Player.St);
                var it = ThuongHai.Make(ByMain(attr, 7), g.C.NextId++, new Rng(1), false); it.Affix.RemoveAll(a => a.J != "m" + attr);
                g.C.PearlBag.Add(it); Assert.IsTrue(g.EquipPearl(it.Id, 1)); double dv = f(g.Player.St) - v0;
                Assert.IsTrue(g.UnequipPearl(1)); return dv;
            }
            // cấp 7, trị bảng chia 10: điểm bạo kích 10 vào xác suất bạo kích, phòng thủ bạo kích 30, bạo kích cộng thêm 70 (điểm phần trăm)
            Assert.AreEqual(0.10, Wear(30, s => s.Crit), 1e-9);
            Assert.AreEqual(0.30, Wear(28, s => s.CritDef), 1e-9);
            Assert.AreEqual(0.70, Wear(53, s => s.CritD), 1e-9);
            // Vô Cụ, Phá Địch 100 điểm; kéo dài hỗ trợ tấn công 35%
            Assert.AreEqual(100, Wear(35, s => s.VoCu), 1e-9); Assert.AreEqual(100, Wear(36, s => s.PhaDich), 1e-9);
            Assert.AreEqual(0.35, Wear(31, s => s.AtkBuffT), 1e-9);
            // dòng phụ: miễn dịch phá phòng 1%, giảm sát thương bạo kích 10, tấn công phạm vi 1% mỗi ô (mỗi lần tôi luyện trúng +1%)
            var ig = ThuongHai.Sub(ThuongHai.Attr(90), 0); Assert.AreEqual("ignIgnDef", ig[0].K); Assert.AreEqual(0.01, ig[0].V, 1e-9);
            var cr = ThuongHai.Sub(ThuongHai.Attr(102), 0); Assert.AreEqual("critDRes", cr[0].K); Assert.AreEqual(0.10, cr[0].V, 1e-9);
            var sp = ThuongHai.Sub(ThuongHai.Attr(64), 2); Assert.AreEqual("spatter", sp[0].K); Assert.AreEqual(0.03, sp[0].V, 1e-9);
            // kiểu hỗ trợ theo Style1: Thất Bảo Chiếu Pháp (jx34) hỗ trợ tấn công, Kim Cang Bất Hoại (jx50) hỗ trợ phòng thủ
            Assert.AreEqual(8, ThuongHai.AssistOf("jx34")); Assert.AreEqual(10, ThuongHai.AssistOf("jx50")); Assert.AreEqual(0, ThuongHai.AssistOf("jx1"));
            var st = new Stats { AtkBuffT = 0.35 };
            Assert.AreEqual(1.35, ThuongHai.BuffTimeK(Skills.SKILL["jx34"], st), 1e-9); Assert.AreEqual(1, ThuongHai.BuffTimeK(Skills.SKILL["jx50"], st), 1e-9);
            // đồ JX2 thường (chủ dự án mở 25/12/2026): thể lực +10 (dòng 1), thời gian thọ thương −10% (dòng 89), đánh ngã đối phương 2% (dòng 118), đúng trị bảng chia 10
            Assert.IsTrue(Jx2Attrs.Loaded);
            var ls1 = Jx2Attrs.Line(Jx2Attrs.Get("1"), 1, 1, 60); Assert.AreEqual("staminaPt", ls1[0].K); Assert.AreEqual(10, ls1[0].V, 1e-9);
            var ls89 = Jx2Attrs.Line(Jx2Attrs.Get("89"), 1, 1, 60); Assert.AreEqual("fastRec", ls89[0].K); Assert.AreEqual(0.10, ls89[0].V, 1e-9);
            var ls118 = Jx2Attrs.Line(Jx2Attrs.Get("118"), 1, 1, 60); Assert.AreEqual("retrRate", ls118[0].K); Assert.AreEqual(0.02, ls118[0].V, 1e-9);
            // Kim Xà dùng cùng khóa theo engine: thể lực tối đa, tấn công phạm vi
            var kst = System.Linq.Enumerable.First(KimXa.LINES, l => l.Magic == "state_stamina_max_point_add");
            Assert.IsTrue(KimXa.Live(kst)); Assert.AreEqual("staminaPt", KimXa.Effect(kst, 1).K);
            Assert.IsTrue(KimXa.Live(System.Linq.Enumerable.First(KimXa.LINES, l => l.Magic == "state_spatter")));
            // tấn công phạm vi chỉ với chiêu Type 0 (đòn thường biến thể của nhánh Đạo Thuật)
            Assert.IsTrue(ThuongHai.Spatters("jx175")); Assert.IsFalse(ThuongHai.Spatters("jx34"));
            // xuyên giáp khi đánh trúng (kích hoạt cả khi PK) có tác dụng; giảm thời gian trúng thương 30% (thọ thương, Game.Hurt); thể lực (Game.Stamina.cs)
            Assert.IsTrue(ThuongHai.MainLive(ByMain(57, 7)));
            Assert.AreEqual(0.30, Wear(42, s => s.FastRec), 1e-9); Assert.AreEqual(Jx2Combat.HURT_FRAMES, g.Player.St.Recover, 1e-9);
            // chiêu có cột Retrusive: Xả Thân Quyết (jx29), đòn thường Tân Thủ; Thất Bảo Chiếu Pháp (hỗ trợ) thì không
            Assert.IsTrue(Jx2Combat.Retrusive("jx29")); Assert.IsTrue(Jx2Combat.Retrusive("tt1")); Assert.IsFalse(Jx2Combat.Retrusive("jx34"));
            // lật bài miễn phí bản Thường (CustomAward JD_free1): viên cấp 1, 2, 3 ra 10%, 8%, 4%; còn lại là món khác
            var rr = new Rng(5); var cnt = new int[4]; for (int i = 0; i < 100000; i++) { ThuongHai.Card(ThuongHai.CARD_FREE, ThuongHai.CARD_FREE_GOODS, rr, out int cl, out _); cnt[cl]++; }
            Assert.AreEqual(78000, cnt[0], 600); Assert.AreEqual(10000, cnt[1], 400); Assert.AreEqual(8000, cnt[2], 400); Assert.AreEqual(4000, cnt[3], 300);
            // lá trả phí JD_IB1: châu cộng món khác đủ 100%
            double tot = 0; foreach (var x in ThuongHai.CARD_PAID) tot += x; foreach (var x in ThuongHai.CARD_PAID_GOODS) tot += x.Pct; Assert.AreEqual(100, tot, 1e-6);
            tot = 0; foreach (var x in ThuongHai.CARD_FREE) tot += x; foreach (var x in ThuongHai.CARD_FREE_GOODS) tot += x.Pct; Assert.AreEqual(100, tot, 1e-6);
            // món game đã có của hai bảng đều có thẻ món (Cổ Kim Thạch, Đồng Tế Chi Nguyện của boss thế giới)
            // Thiên Môn Hồng, Lam Dược là bình thuốc (MonPhoBan.POT_ID), không phải món hàng
            foreach (var x in ThuongHai.CARD_FREE_GOODS) if (x.Id != null) { if (MonPhoBan.PotSpec(x.Id) != null) Assert.IsNotNull(Economy.POTS[MonPhoBan.PotSpec(x.Id).Split(':')[0]], x.Name); else Assert.IsNotNull(ItemLooks.Goods(x.Id), x.Name); }
            foreach (var x in ThuongHai.CARD_PAID_GOODS) if (x.Id != null) Assert.IsNotNull(ItemLooks.Goods(x.Id), x.Name);
            // đồ thường: Điểm Bạo Kích cũng vào xác suất bạo kích như engine
            Assert.IsTrue(Jx2Attrs.MagicKey("state_critical_point_increase", out var ck, out _)); Assert.AreEqual("crit", ck);
            Assert.IsTrue(ThuongHai.MainLive(ByMain(16, 7)), "thể lực (dòng 16) có tác dụng");
        }

        [Test]
        public void LatBaiThienKieuLenh()
        {
            var g = Ready();
            // Theo server lật bài chỉ có khi qua ải Kiếm Đãng Yến Vân: ngoài Kiếm Đãng (kể cả Tàng Kiếm đã qua ải) thì từ chối, lý do rõ
            StringAssert.Contains("Kiếm Đãng", g.PearlCardPaidWhy());
            g.Dungeon = new DungeonState { Stage = 1, Done = true };
            StringAssert.Contains("Kiếm Đãng", g.PearlCardPaidWhy(), "Tàng Kiếm không còn lá trả phí");
            g.Dungeon = new DungeonState { Id = YenVan.ID, Stage = 1, Done = false, Yv = new YvState() };
            StringAssert.Contains("qua ải", g.PearlCardPaidWhy());
            g.Dungeon.Done = true;
            StringAssert.Contains("Thiên Kiêu Lệnh", g.PearlCardPaidWhy(), "chưa có lệnh");
            // 1 lệnh khóa dùng trước: lá này ra món khóa; mỗi ải tối đa 8 lá, mỗi lá 2 lệnh
            g.C.Mats[Shops.LOCK + ThuongHai.TKL] = 1; g.C.Mats[ThuongHai.TKL] = 20;
            Assert.IsTrue(g.PearlCardPaid()); Assert.AreEqual(0, g.C.Mats[Shops.LOCK + ThuongHai.TKL], 1e-9); Assert.AreEqual(19, g.C.Mats[ThuongHai.TKL], 1e-9);
            Assert.AreEqual(ThuongHai.PAID_MAX - 1, g.PaidLeft);
            for (int i = 1; i < ThuongHai.PAID_MAX; i++) Assert.IsTrue(g.PearlCardPaid());
            Assert.AreEqual(19 - 2 * (ThuongHai.PAID_MAX - 1), g.C.Mats[ThuongHai.TKL], 1e-9);
            StringAssert.Contains("lật hết", g.PearlCardPaidWhy());
            // ải sau lật lại được
            g.Dungeon.Stage = 2; Assert.AreEqual(ThuongHai.PAID_MAX, g.PaidLeft); Assert.IsNull(g.PearlCardPaidWhy());
            // Ngự Các bán 20 xu một lệnh (40 linh thạch)
            Assert.AreEqual(40, Shops.LsTOf(ThuongHai.TKL), 1e-9);
        }

        [Test]
        public void QuaiBaoKichPhaDichTheoServer()
        {
            // Nghiệt Hồn (npcs.txt dòng 355, InitScript myty_boss.lua): bạo kích 200, bạo thương 300, chống 6000/6000, Phá Địch 100, Vô Cụ 200
            var m = Jx2Npcs.MOBS.Find(x => x.Id == "jxm_355"); Assert.IsNotNull(m);
            Assert.AreEqual(200, m.CritPt, 1e-9); Assert.AreEqual(300, m.CritDmg, 1e-9); Assert.AreEqual(6000, m.AntiCrit, 1e-9);
            Assert.AreEqual(100, m.PhaDich, 1e-9); Assert.AreEqual(200, m.VoCu, 1e-9);
            // BOSS Bị động miễn dịch (chiêu 635 cấp 20): giảm thời gian trúng thương 100%, không thọ thương
            Assert.AreEqual(100, m.FastRec, 1e-9);
            // thời gian thọ thương gốc theo cột recover_time của mẫu (Phỉ cung thủ 17 khung)
            Assert.IsTrue(Jx2Npcs.MOBS.FindAll(x => x.Recover == 17).Count > 200);
            // quái luyện công thường không có (Binh sĩ Hồi Phong trại là quái của phó bản, có)
            Assert.IsTrue(Jx2Npcs.MOBS.FindAll(x => x.AntiCrit > 0 || x.VoCu > 0).Count <= 12);
        }

        [Test]
        public void TheLucJx2()
        {
            var g = Ready();
            // gốc 100; châu Thể lực + (dòng 16) cấp 7: +40
            Assert.AreEqual(Jx2Combat.STAMINA_BASE, g.StaminaMax, 1e-9); Assert.AreEqual(100, g.StaminaNow, 1e-9);
            var it = ThuongHai.Make(Array.Find(ThuongHai.PEARLS, p => p.Main == 16 && p.Lv == 7), g.C.NextId++, new Rng(1), false);
            it.Affix.RemoveAll(a => a.J != "m16"); g.C.PearlBag.Add(it); Assert.IsTrue(g.EquipPearl(it.Id, 1));
            Assert.AreEqual(140, g.StaminaMax, 1e-9);
            // kiểu Luyện công: khinh công không tốn; kiểu khác tốn 5, thiếu thì không thi triển được
            g.C.Stamina = 3; Assert.AreEqual("ok", g.CanLeap());
            g.C.Pk.Mode = "chien1"; Assert.AreEqual("stamina", g.CanLeap());
            g.C.Stamina = 50; Assert.AreEqual("ok", g.CanLeap());
            // hồi ngoài trận 1 điểm mỗi 2 giây
            g.CombatT = 99; for (int i = 0; i < 40; i++) g.Tick(0.05); g.Events.Clear();
            Assert.AreEqual(51, g.StaminaNow, 0.05);
            // Bánh Ngô: 2 điểm mỗi nửa giây trong 5 giây
            g.C.Mats["banh_ngo"] = 1; Assert.IsTrue(g.UseGoods("banh_ngo")); Assert.AreEqual(0, g.C.Mats["banh_ngo"], 1e-9);
            for (int i = 0; i < 120; i++) g.Tick(0.05); g.Events.Clear();
            Assert.AreEqual(51 + 20 + 3, g.StaminaNow, 0.3);
            // save bản 25 giữ thể lực; bản 24 chưa có thì đầy; trị dị dạng coi là đầy
            var c2 = SaveFile.Parse(SaveFile.Serialize(g.C), g.C.Epoch); Assert.AreEqual(g.C.Stamina.Value, c2.Stamina.Value, 1e-9);
            var j = (Newtonsoft.Json.Linq.JObject)Json.ParseTree(SaveFile.Serialize(g.C)); j["v"] = 24.0;
            Assert.IsNull(SaveFile.Parse(Json.Stringify(j), g.C.Epoch).Stamina);
            j["v"] = 25.0; j["stamina"] = "x"; Assert.IsNull(SaveFile.Parse(Json.Stringify(j), g.C.Epoch).Stamina);
        }

        [Test]
        public void AutoChau()
        {
            // sim (AutoQuest, AutoEquip): giám định rồi đeo châu vào ô trống qua lệnh công khai; auto trong game không đụng tới châu
            foreach (bool sim in new[] { true, false })
            {
                var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); c.Bot.AutoQuest = sim; c.Bot.AutoEquip = true;
                c.Sect = "vodang"; c.Branch = "daogia"; c.Lvl = 100; c.Mats[ThuongHai.Unid(5, false)] = 2;
                var g = new Game(c, 7); var bot = new LacKiem.Bot.Bot(g); bot.Start();
                for (int i = 0; i < 80; i++) { g.Tick(0.05); bot.Tick(0.05); g.Events.Clear(); }
                int worn = 0; foreach (var kv in c.Pearls) if (kv.Value != null) worn++;
                if (sim) { Assert.AreEqual(0, g.UnidCount(5, false), 1e-9, "sim giám định hết"); Assert.GreaterOrEqual(worn, 1, "sim đeo châu"); }
                else { Assert.AreEqual(2, g.UnidCount(5, false), 1e-9, "auto trong game giám định"); Assert.AreEqual(0, worn); }
            }
        }

        [Test]
        public void SaveBan24()
        {
            var g = Ready(); g.C.Mats[ThuongHai.Unid(6, true)] = 1; Assert.IsTrue(g.IdentifyPearl(6, true));
            var it = g.C.PearlBag[0]; Assert.IsTrue(it.Bind == true, "viên khóa ra châu khóa"); Assert.IsTrue(g.EquipPearl(it.Id, 3));
            var c2 = SaveFile.Parse(SaveFile.Serialize(g.C), g.C.Epoch); Assert.IsNotNull(c2);
            Assert.AreEqual(it.T, c2.Pearls["3"].T); Assert.AreEqual(it.Affix.Count, c2.Pearls["3"].Affix.Count); Assert.AreEqual(0, c2.PearlBag.Count);
            // save bản 23: chưa có ô châu, Tráp; migrate thêm rỗng, phần tử dị dạng bị bỏ
            var j = (Newtonsoft.Json.Linq.JObject)Json.ParseTree(SaveFile.Serialize(g.C));
            j["v"] = 23.0; j.Remove("pearls"); j["pearlBag"] = new Newtonsoft.Json.Linq.JArray { 5, "x" };
            var c3 = SaveFile.Parse(Json.Stringify(j), g.C.Epoch); Assert.IsNotNull(c3); Assert.AreEqual(Chars.SAVE_V, c3.V);
            Assert.IsNotNull(c3.Pearls); Assert.AreEqual(0, c3.PearlBag.Count);
        }
    }
}
