// Dòng thuộc tính đồ JX2 đợt 7a (trang duyệt "Duyệt thuộc tính đồ JX2" 22/12/2026): dòng cố định theo mẫu, dòng ngẫu nhiên theo phẩm
// chất, năm thuộc tính gốc vào tiềm năng, quy đổi trị số theo đường cong của game. Bảng không lên git: máy chưa sinh bảng thì bỏ qua.
using System.Collections.Generic;
using System.Linq;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Save;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class Jx2AttrTests
    {
        [SetUp]
        public void Nap()
        {
            if (!Jx2Items.LoadDefault() || !Jx2Attrs.Loaded) Assert.Ignore("chưa có Jx2Data/items.tsv, attrs.tsv (chạy Tools/Jx2Gen/gen_items.py)");
        }
        // Giữ bảng đã nạp cho các test sau (NapDuLieuJx2): nạp lại cả bảng mẫu và dòng thuộc tính
        [TearDown] public void Bo() => Jx2Items.LoadDefault();

        [Test]
        public void DongCoDinhTheoMau()
        {
            // Kim Cang Dương Quán: Nội lực +điểm cấp 5, hồi sinh lực mỗi 10 giây cấp 2, Sinh lực % cấp 2
            var t = Jx2Items.Get("103_251"); Assert.IsNotNull(t);
            var f = Jx2Attrs.FixedOf(t);
            Assert.AreEqual(3, f.Count);
            CollectionAssert.AreEqual(new[] { "mp", "hpRegP", "hpP" }, f.Select(x => x.Live.FirstOrDefault()?.K).ToArray());
            CollectionAssert.AreEqual(new[] { 5, 2, 2 }, f.Select(x => x.Lv).ToArray());
            Assert.AreEqual(3, Jx2Attrs.FixedLive(t).Length);
            // Dòng cấp 5 trên mão cấp 50 (trần cấp 6) nhỏ hơn trần của game, dòng nào cũng dương
            Assert.Less(f[0].Live[0].V, Jx2Attrs.CURVE["mp"].Max(t.Lvl)); Assert.IsTrue(f.All(x => x.Live[0].V > 0));
            // Dòng nhiều hiệu ứng: "Ngoại phòng -x%; Ngoại công +y%" ra hai khóa, ngoại phòng âm
            var two = Jx2Attrs.Line(Jx2Attrs.Get("18"), 3, 0.5, 40);
            CollectionAssert.AreEqual(new[] { "pdefP", "patkP" }, two.Select(a => a.K).ToArray());
            Assert.IsTrue(two[0].V < 0 && two[1].V > 0);
            StringAssert.StartsWith("Ngoại phòng -", Jx2Attrs.Lines(two)[0]); Assert.AreEqual(1, Jx2Attrs.Lines(two).Count);
            // Phần lớn mẫu có dòng cố định; dòng chưa có tác dụng vẫn đọc được chữ
            Assert.Greater(Jx2Items.ALL.Count(x => Jx2Attrs.FixedOf(x).Count > 0), 4500);
            foreach (var x in Jx2Items.ALL.Take(600)) foreach (var l in Jx2Attrs.FixedOf(x))
                {
                    string txt = Jx2Attrs.FixedText(l);
                    Assert.IsFalse(string.IsNullOrEmpty(txt) || txt.Contains("/1") || txt.Contains("/2") || txt.Contains("/3"), x.Id + ": " + txt);
                }
        }

        [Test]
        public void AoSuMon4DuongGiaCung()
        {
            // Hổ Dực Mãnh Sỹ Chiến khải (áo sư môn 4 Dương Gia cung, hai dáng): dòng 490 "Nội công +50" (điểm nội phòng) đổi thành Dẻo Dai +40
            // (dòng 263 cấp 7, FIXED_FIX của gen_items.py; chủ dự án chốt 30/12/2026)
            foreach (var id in new[] { "100_1831", "100_1833" })
            {
                var live = Jx2Attrs.FixedLive(Jx2Items.Get(id));
                Assert.AreEqual(40, live.Where(a => a.K == "thechat").Sum(a => a.V), id + ": Dẻo Dai +40");
                Assert.IsFalse(live.Any(a => a.K == "mdef"), id + ": không còn điểm nội phòng +50");
                Assert.AreEqual("Dẻo Dai +40", Jx2Attrs.FixedText(Jx2Attrs.FixedOf(Jx2Items.Get(id))[2]), id);
            }
        }

        [Test]
        public void DongNgauNhienTheoPhamChat()
        {
            var t = Jx2Items.ALL.First(x => x.Slot == "armor" && x.Lvl >= 40);
            var seen = new HashSet<string>();
            for (int s = 0; s < 400; s++)
            {
                foreach (var q in new[] { 0.0, 1, 2, 3, 4 })
                {
                    var l = Jx2Attrs.Roll(t, t.Lvl, q, new Rng(s * 31 + q));
                    Assert.AreEqual((int)q, Jx2Attrs.Lines(l).Count, "số dòng bằng bậc phẩm chất");
                    var main = l.Where(a => a.I == null).Select(a => a.K).ToList();
                    Assert.AreEqual(main.Count, main.Distinct().Count(), "hai dòng trùng loại");
                    foreach (var a in l)
                    {
                        seen.Add(a.K);
                        Assert.IsTrue(a.V != 0 && a.L >= 1 && a.L <= Jx2Attrs.CapLevel(t.Lvl), a.K + " cấp " + a.L);
                        // Từ 28/12/2026 trị đúng bảng server chia 10 (dòng kích hoạt khi đánh trúng giữ cách quy riêng); dòng riêng của game còn giữ
                        // (Hút máu, Tốc chạy) theo trần của game
                        if (a.J == null) Assert.LessOrEqual(System.Math.Abs(a.V), Jx2Attrs.CURVE[a.K].Max(t.Lvl) * 1.0001, a.K + " vượt trần của game");
                        else if (!a.K.StartsWith("proc_"))
                        {
                            var r = Jx2Attrs.Get(a.J); int ix = (int)(a.I ?? 0); Assert.IsTrue(Jx2Attrs.MagicKey(r.Magics[ix], out _, out double mk));
                            double top = Jx2Attrs.RawMax(r, Jx2Attrs.CapLevel(t.Lvl), ix) / Jx2Attrs.RAW_DIV / (Jx2Attrs.CURVE[a.K].Pct ? 100 : 1) * System.Math.Abs(mk);
                            Assert.LessOrEqual(System.Math.Abs(a.V), System.Math.Max(1, top) * 1.0001, a.K + " vượt trị bảng ở cấp trần");
                            Assert.IsTrue(r.Match, a.J + " phải có trong item_attr_match");
                        }
                        Assert.AreNotEqual("goldP", a.K, "Tiền rơi đã bỏ");
                        Assert.IsFalse(a.K == "khihai" || a.K == "ychi" || a.K == "mayman" || a.K == "allPot8", a.K + ": server không có dòng này (bỏ 28/12/2026)");
                    }
                }
            }
            // Bể dòng của áo theo item_attr_match: có Sinh lực điểm, Sinh lực phần trăm, và tiềm năng nhỏ của dòng 94 tới 98 (20;30, gieo được trên
            // mọi món); dòng tiềm năng lớn (245…, 13014…) chỉ có ở dạng cố định
            foreach (var k in new[] { "hp", "hpP", "thechat" }) Assert.IsTrue(seen.Contains(k), "không thấy dòng " + k);
            Assert.IsFalse(seen.Contains("leech"), "Hút máu chỉ trên vũ khí, trang sức");
            // Cùng seed thì cùng dòng (RNG riêng của món, không đụng RNG chiến đấu)
            var a1 = Jx2Attrs.Roll(t, t.Lvl, 4, new Rng(7)); var a2 = Jx2Attrs.Roll(t, t.Lvl, 4, new Rng(7));
            Assert.AreEqual(string.Join(",", a1.Select(x => x.K + x.V)), string.Join(",", a2.Select(x => x.K + x.V)));
        }

        [Test]
        public void ChiSoCongDongThuocTinh()
        {
            // Kim Cang Dương Quán là đồ nam của Thiếu Lâm hệ jx2: nhân vật phải đúng giới tính, hệ phái thì món mới có hiệu lực (Chars.InactiveWhy)
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); c.Lvl = 50; c.Sect = "thieulam"; c.Branch = "jx2";
            var s0 = Chars.CalcStats(c);
            // Mão có Sinh lực % cố định: mặc vào thì sinh lực tăng hơn phần sinh lực gốc của món
            var it = Items.FromTpl(Jx2Items.Get("103_251"), 1, c.Sect); it.Hp = 0; it.Def = 0;
            c.Equip["helm"] = it;
            var s1 = Chars.CalcStats(c);
            Assert.Greater(s1.HpMax, s0.HpMax, "dòng cố định Sinh lực % chưa cộng");
            Assert.Greater(s1.MpMax, s0.MpMax, "dòng cố định Nội lực chưa cộng");
            // Tất cả thuộc tính cộng 5 tiềm năng ghép JX2; bản Cao cộng cả 8
            c.Equip["helm"] = null;
            var w = new Item { Id = 2, Slot = "ring", Lvl = 50, Q = 3, Affix = new List<Affix> { new Affix { K = "allPot5", V = 10, L = 3 } }, Dur = 100, DurMax = 100 };
            c.Equip["ring"] = w; var s5 = Chars.CalcStats(c);
            w.Affix[0].K = "allPot8"; var s8 = Chars.CalcStats(c);
            Assert.Greater(s5.Patk, s0.Patk, "Tất cả thuộc tính chưa cộng Sức Mạnh");
            Assert.Greater(s8.MpMax, s5.MpMax, "(Cao) Tất cả thuộc tính chưa cộng Khí Hải");
            // Dòng JX2 ghi vào save và nạp lại còn nguyên mã dòng, cấp
            var a = Jx2Attrs.Roll(Jx2Items.Get("103_251"), 50, 2, new Rng(3)); w.Affix = a;
            var r = SaveFile.Parse(SaveFile.Serialize(c), 1765900000000);
            Assert.AreEqual(string.Join(",", a.Select(x => x.J + ":" + x.L + ":" + x.V)), string.Join(",", r.Equip["ring"].Affix.Select(x => x.J + ":" + x.L + ":" + x.V)));
        }

        [Test]
        public void ChiSoDot7b()
        {
            // Bảy dòng mới vào Stats, có trần
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); c.Lvl = 50;
            c.Equip["ring"] = new Item
            {
                Id = 3, Slot = "ring", Lvl = 50, Q = 4, Dur = 100, DurMax = 100, Affix = new List<Affix> {
                    new Affix { K = "thorns", V = 0.1 }, new Affix { K = "pen", V = 0.9 }, new Affix { K = "halfDmg", V = 0.2 }, new Affix { K = "manaCost", V = 0.15 },
                    new Affix { K = "manaLeech", V = 0.02 }, new Affix { K = "killHp", V = 40 }, new Affix { K = "killMp", V = 12 } },
            };
            var st = Chars.CalcStats(c);
            Assert.AreEqual(0.1, st.Thorns, 1e-9); Assert.AreEqual(0.6, st.Pen, 1e-9, "bỏ qua phòng ngự có trần 60%");
            Assert.AreEqual(0.2, st.HalfDmg, 1e-9); Assert.AreEqual(0.15, st.ManaCost, 1e-9); Assert.AreEqual(0.02, st.ManaLeech, 1e-9);
            Assert.AreEqual(40, st.KillHp); Assert.AreEqual(12, st.KillMp);
            // Dòng JX2 tương ứng có tác dụng (không còn hiện mờ); giết địch hồi là dòng phát sinh khi hạ địch
            Assert.AreEqual("thorns", Jx2Attrs.KeyOf(Jx2Attrs.Get("2")));
            Assert.AreEqual("killHp", Jx2Attrs.KeyOf(Jx2Attrs.Get("21")));
        }

        [Test]
        public void LopPhongCuaDongDo()
        {
            // Ba lớp phòng của engine (docs/thiet-ke/co-che-lech-29-12.md mục 5). Tỉ lệ phòng cộng thêm của dòng bộ 493–495 (state_*_parmor_poi_add),
            // trước chưa có tác dụng: trị bảng chia 10 (cấp 2 của 493: 20 + 10 = 30 → 3%)
            var a493 = Jx2Attrs.Line(Jx2Attrs.Get("493"), 2, 0.5, 60, 1, true);
            Assert.AreEqual(1, a493.Count); Assert.AreEqual("pdefP", a493[0].K); Assert.AreEqual(0.03, a493[0].V, 1e-9);
            Assert.AreEqual("mdefP", Jx2Attrs.Line(Jx2Attrs.Get("494"), 2, 0.5, 60, 1, true)[0].K);
            CollectionAssert.AreEqual(new[] { "pdefP", "mdefP" }, Jx2Attrs.Line(Jx2Attrs.Get("495"), 1, 0.5, 60, 1, true).Select(a => a.K).ToArray());
            // Phần trăm phòng thủ trang bị (87, 88: state_*_parmor_per_add) thôi vào tỉ lệ phòng: khóa riêng ngoại, nội, trị bảng chia 10 (cấp 3 lăn
            // tối đa: 20 + 2 × 20 = 60 → 6%)
            var a87 = Jx2Attrs.Line(Jx2Attrs.Get("87"), 3, 1, 60, 1, true);
            Assert.AreEqual("pdefEq", a87[0].K); Assert.AreEqual(0.06, a87[0].V, 1e-9);
            Assert.AreEqual("mdefEq", Jx2Attrs.Line(Jx2Attrs.Get("88"), 3, 1, 60, 1, true)[0].K);
            // Miễn dịch phá phòng trên đồ, Uẩn Linh chuyển sinh (13243, 14228) dùng chung MAGIC với châu
            var a13243 = Jx2Attrs.Line(Jx2Attrs.Get("13243"), 4, 0.5, 1, 1, true);
            Assert.AreEqual("ignIgnDef", a13243[0].K); Assert.AreEqual(0.16, a13243[0].V, 1e-9);
            Assert.AreEqual("ignIgnDef", Jx2Attrs.KeyOf(Jx2Attrs.Get("14228")));

            // Vào chỉ số: nhân vật mặc giáp JX2 có trị phòng, nhẫn mang từng dòng
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); c.Lvl = 60;
            var t = Jx2Items.ALL.OrderByDescending(x => x.PDef + x.MDef).First(x => x.Slot == "armor" && x.Set == 0 && x.Lvl <= 60 && string.IsNullOrEmpty(x.Branch) && (x.Sex == 2) == (c.Gender == "nu") && x.PDef > 0 && x.MDef > 0);
            var arm = Items.FromTpl(t, 801, c.Sect); arm.Affix = new List<Affix>(); c.Equip["armor"] = arm; Assert.IsTrue(Chars.IsActive(c, arm));
            Stats With(List<Affix> l) { c.Equip["ring"] = new Item { Id = 802, Slot = "ring", Lvl = 1, Q = 1, Dur = 100, DurMax = 100, Affix = l }; return Chars.CalcStats(c); }
            var s0 = With(new List<Affix>());
            double ep = c.Equip.Where(kv => Chars.IsActive(c, kv.Value) && Items.HasJx2Base(kv.Value)).Sum(kv => Items.Jx2Of(kv.Value).PDef);
            Assert.Greater(ep, 0);
            // Phòng thủ trang bị +50% (trị lớn cho rõ sau khi làm tròn): điểm ngoại phòng của giáp tăng 50%, bằng cộng ep × 50% điểm phòng; nội
            // phòng, tỉ lệ phòng không đổi
            var s1 = With(new List<Affix> { new Affix { K = "pdefEq", V = 0.5 } }); var s2 = With(new List<Affix> { new Affix { K = "pdef", V = ep * 0.5 } });
            Assert.Greater(s1.Pdef, s0.Pdef); Assert.AreEqual(s2.Pdef, s1.Pdef, 1, "phần trăm phòng thủ trang bị là ep × v điểm phòng");
            Assert.AreEqual(s0.Mdef, s1.Mdef, 1e-9); Assert.AreEqual(s0.PdefP, s1.PdefP, 1e-12); Assert.AreEqual(s0.MdefP, s1.MdefP, 1e-12);
            var s88 = With(new List<Affix> { new Affix { K = "mdefEq", V = 0.5 } });
            Assert.AreEqual(s0.Pdef, s88.Pdef, 1e-9); Assert.Greater(s88.Mdef, s0.Mdef); Assert.AreEqual(s0.MdefP, s88.MdefP, 1e-12);
            // Tỉ lệ phòng +3% (493) vào Stats.PdefP, điểm phòng không đổi
            var s3 = With(a493);
            Assert.AreEqual(s0.PdefP + 0.03, s3.PdefP, 1e-9); Assert.AreEqual(s0.MdefP, s3.MdefP, 1e-12); Assert.AreEqual(s0.Pdef, s3.Pdef, 1e-9);
            // Miễn dịch phá phòng 16% vào Stats.IgnIgnDef
            Assert.AreEqual(s0.IgnIgnDef + 0.16, With(a13243).IgnIgnDef, 1e-9);
        }

        [Test]
        public void DongKichHoatKhiDanhTrung()
        {
            // Bảng gốc: Gây choáng (72) xác suất 2%, cấp 5 là 27 khung = 1,5 giây; Độc sát (69) luôn kích
            var stun = Jx2Attrs.Line(Jx2Attrs.Get("72"), 5, 0.5, 60);
            Assert.AreEqual("proc_stun", stun[0].K); Assert.AreEqual(1.5, stun[0].V, 1e-9);
            var l = new List<ProcLine>(); Jx2Attrs.AddProcs(stun, l);
            Assert.AreEqual(0.02, l[0].Chance, 1e-9); Assert.AreEqual("stun", l[0].Kind);
            StringAssert.Contains("1,5 giây", Jx2Attrs.Lines(stun)[0]); StringAssert.Contains("xác suất 2%", Jx2Attrs.Lines(stun)[0]);
            // Đồ có dòng độc sát: đánh trúng hình nhân thì hình nhân dính độc của dòng đồ
            var g = Thu(); var p = g.Player;
            g.C.Equip["ring"] = new Item { Id = 9, Slot = "ring", Lvl = 60, Q = 1, Dur = 100, DurMax = 100, Affix = Jx2Attrs.Line(Jx2Attrs.Get("69"), 3, 0.5, 60) };
            g.Refresh();
            var hit = DanhHinhNhan(g);
            Assert.IsNotNull(hit, "không trúng hình nhân nào");
            var poison = hit.Buffs.Find(b => b.Id == "gear:69:0");
            Assert.IsNotNull(poison, "dòng độc sát chưa kích"); Assert.Greater(poison.Dps ?? 0, 0);
        }

        [Test]
        public void ChieuKhaiBaoKichHoat()
        {
            // Chiêu đang học có Procs: đánh trúng thì gắn Buff mẫu lên bản thân (bên kỹ năng chỉ khai báo dữ liệu)
            var sk = Skills.SKILL["jx126"]; var keep = sk.Procs;
            try
            {
                sk.Procs = new[] { new ProcLine { Id = "thu", Chance = 1, Dur = 3, Self = true, Buff = new Buff { Name = "Thử", Good = true, Haste = 0.1 } } };
                var g = Thu(); g.Refresh();
                Assert.IsNotNull(DanhHinhNhan(g), "không trúng hình nhân nào");
                var b = g.Player.Buffs.Find(x => x.Id == "proc:thu");
                Assert.IsNotNull(b, "chiêu khai báo Procs chưa kích"); Assert.AreEqual(0.1, b.Haste ?? 0, 1e-9);
            }
            finally { sk.Procs = keep; }
        }

        /// <summary>Võ Đang Đạo Gia ở chế độ thử võ công (7 hình nhân quanh người)</summary>
        static Game Thu()
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 5);
            g.StartTest("vodang", "daogia"); g.Events.Clear(); return g;
        }
        /// <summary>Bắn Võ Đang Kiếm Pháp vào hình nhân gần nhất, chờ trúng; trả hình nhân đã trúng (null là không trúng)</summary>
        static Actor DanhHinhNhan(Game g)
        {
            var p = g.Player; var m = g.Mobs.OrderBy(x => (x.X - p.X) * (x.X - p.X) + (x.Y - p.Y) * (x.Y - p.Y)).First();
            double hp0 = m.Hp;
            Assert.AreEqual("ok", g.CastAt("jx126", m.X, m.Y));
            for (int i = 0; i < 200; i++) { g.Tick(0.05); g.Events.Clear(); var hit = g.Mobs.Find(x => x.Hp < x.St.HpMax || x.Buffs.Count > 0); if (hit != null) return hit; }
            return null;
        }

        [Test]
        public void ThuongBoDo()
        {
            // Luật bật dòng theo tỉ lệ (phương án chủ dự án chọn): từ 2 ô, số dòng × số ô đang mặc / số ô của bộ; đủ bộ bật hết
            var d4 = new SuitDef { Slots = 4 }; for (int i = 0; i < 3; i++) d4.Lines.Add((null, 1));
            CollectionAssert.AreEqual(new[] { 0, 0, 1, 2, 3 }, Enumerable.Range(0, 5).Select(n => Jx2Attrs.SuitOn(d4, n)).ToArray());
            var d3 = new SuitDef { Slots = 3 }; for (int i = 0; i < 5; i++) d3.Lines.Add((null, 1));
            CollectionAssert.AreEqual(new[] { 0, 0, 3, 5 }, Enumerable.Range(0, 4).Select(n => Jx2Attrs.SuitOn(d3, n)).ToArray());
            var d6 = new SuitDef { Slots = 6 }; for (int i = 0; i < 5; i++) d6.Lines.Add((null, 1));
            CollectionAssert.AreEqual(new[] { 0, 0, 1, 2, 3, 4, 5 }, Enumerable.Range(0, 7).Select(n => Jx2Attrs.SuitOn(d6, n)).ToArray());
            Assert.AreEqual(2, Jx2Attrs.SuitNeed(d4, 1)); Assert.AreEqual(4, Jx2Attrs.SuitNeed(d4, 3)); Assert.AreEqual(3, Jx2Attrs.SuitNeed(d3, 5));
            // Bộ Chấp bát của Cái Bang: 4 ô, 3 dòng (Nội lực tiêu hao giảm, Hiệu quả thương dược, Điểm phòng ngự ngoại công)
            var cb = Jx2Attrs.SuitOf(Jx2Items.Get("100_1101")); Assert.IsNotNull(cb, "chưa nạp bảng bộ đồ");
            Assert.AreEqual(4, cb.Slots); Assert.AreEqual(3, cb.Lines.Count);
            Assert.AreEqual("manaCost", Jx2Attrs.SuitLive(cb, 0)[0].K);
            // Bộ Chấp bát là đồ nam của Cái Bang hệ jx11: nhân vật đúng giới tính, hệ phái (Chars.InactiveWhy)
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); c.Lvl = 20; c.Sect = "caibang"; c.Branch = "jx11";
            c.Equip["armor"] = Items.FromTpl(Jx2Items.Get("100_1101"), 1, c.Sect);
            Assert.AreEqual(0, Chars.CalcStats(c).ManaCost, 1e-12, "một món chưa bật dòng bộ");
            c.Equip["helm"] = Items.FromTpl(Jx2Items.Get("103_1101"), 2, c.Sect);
            Assert.Greater(Chars.CalcStats(c).ManaCost, 0, "hai món phải bật dòng thưởng đầu");
            // Món hỏng không tính vào số món của bộ
            c.Equip["helm"].Dur = 0;
            Assert.AreEqual(0, Chars.CalcStats(c).ManaCost, 1e-12, "món hỏng vẫn tính vào bộ");
        }

        [Test]
        public void AutoTrongGameKhongDungDo()
        {
            // Auto trong game (AutoQuest tắt) chỉ đánh và nhặt: túi có món mạnh hơn cũng không tự mặc (sim bật AutoQuest thì vẫn thay đồ)
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); c.Bot.AutoQuest = false; c.Bot.AutoEquip = true; c.Lvl = 20;
            var g = new Game(c, 7); var it = Items.FromTpl(Jx2Items.Get("100_1101"), 99, c.Sect); it.Def = 9999; c.Bag.Add(it);
            var bot = new LacKiem.Bot.Bot(g); bot.Start();
            for (int i = 0; i < 60; i++) { g.Tick(0.05); bot.Tick(0.05); g.Events.Clear(); }
            Assert.IsNull(c.Equip["armor"], "auto trong game tự mặc đồ");
            Assert.AreEqual(1, c.Bag.Count, "auto trong game phân giải hay bán đồ");
        }

        [Test]
        public void GiamTieuHaoNoiLuc()
        {
            // Cùng một chiêu, nhân vật giảm tiêu hao 50% chỉ tốn nửa nội lực
            double spent(double k)
            {
                var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 5);
                g.StartTest("vodang", "daogia"); g.Events.Clear();
                var p = g.Player; p.St.ManaCost = k; p.Mp = p.St.MpMax;
                double mp0 = p.Mp;
                Assert.AreEqual("ok", g.CastAt("jx126", p.X + 2, p.Y));
                return mp0 - p.Mp;
            }
            double full = spent(0), half = spent(0.5);
            Assert.Greater(full, 0); Assert.AreEqual(full / 2, half, 1e-6);
        }

        [Test]
        public void KhoangGieoCuaDongNgauNhien()
        {
            // Thẻ đồ ghi khoảng gieo cạnh dòng ngẫu nhiên, "May Mắn +7 | (1 - 12)" (chủ dự án 25/12/2026): trị số đã gieo luôn nằm trong khoảng,
            // mỗi dòng chữ một khoảng, và gieo đủ nhiều thì chạm cả hai đầu
            var hit = new Dictionary<string, (double Lo, double Hi, bool Min, bool Max)>();
            foreach (var t in new[] { Jx2Items.ALL.First(x => x.Slot == "weapon" && x.Lvl >= 10 && x.Lvl < 20), Jx2Items.ALL.First(x => x.Slot == "armor" && x.Lvl >= 40) })
                for (int s = 0; s < 3000; s++)
                {
                    var it = new Item { Id = 100 + s, Slot = t.Slot, T = t.Id, Lvl = t.Lvl, Q = 4, Affix = Jx2Attrs.Roll(t, t.Lvl, 4, new Rng(s * 17 + 3)) };
                    var rg = Jx2Attrs.RangeTexts(it); var ls = Jx2Attrs.Lines(it.Affix); Assert.AreEqual(ls.Count, rg.Count, "mỗi dòng chữ một khoảng");
                    // Dòng nhiều hiệu ứng: số khoảng không vượt số con số trên chữ ("Nội, ngoại công 2,7%" hai hiệu ứng, một con số)
                    for (int i = 0; i < ls.Count; i++)
                        if (rg[i] != null) Assert.LessOrEqual(rg[i].Split(',').Count(p => p.Contains(" - ")), System.Text.RegularExpressions.Regex.Matches(ls[i], @"\d+").Count, ls[i] + " | " + rg[i]);
                    foreach (var a in it.Affix)
                    {
                        if (!Jx2Attrs.RangeOf(a, t, it.Lvl, out double lo, out double hi)) continue;
                        double v = System.Math.Abs(a.V); Assert.That(v, Is.InRange(lo - 1e-9, hi + 1e-9), a.K + " ngoài khoảng " + lo + " - " + hi);
                        string key = t.Id + a.K + (a.J ?? "") + (a.I ?? 0);
                        hit.TryGetValue(key, out var h); hit[key] = (lo, hi, h.Min || System.Math.Abs(v - lo) < 1e-9, h.Max || System.Math.Abs(v - hi) < 1e-9);
                    }
                }
            Assert.Greater(hit.Count, 10);
            Assert.Greater(hit.Values.Count(h => h.Min && h.Max), hit.Count / 2, "phần lớn dòng chạm cả hai đầu khoảng");
            // Dòng riêng Hút máu trên vũ khí cấp 10–19: đầu trên là trần của game ở cấp đó, chữ khoảng phần trăm "(a% - b%)"; May Mắn đã bỏ nên
            // không còn khoảng
            var w = Jx2Items.ALL.First(x => x.Slot == "weapon" && x.Lvl >= 10 && x.Lvl < 20);
            Assert.IsFalse(Jx2Attrs.RangeOf(new Affix { K = "mayman", V = 3, L = 1 }, w, w.Lvl, out _, out _), "May Mắn không còn gieo");
            var mm = new Affix { K = "leech", V = 0.01, L = 1 };
            Assert.IsTrue(Jx2Attrs.RangeOf(mm, w, w.Lvl, out double mlo, out double mhi));
            Assert.AreEqual(System.Math.Round(Jx2Attrs.CURVE["leech"].Max(w.Lvl), 4), mhi, 1e-9); Assert.Greater(mlo, 0);
            var one = new Item { Id = 1, Slot = w.Slot, T = w.Id, Lvl = w.Lvl, Q = 1, Affix = new List<Affix> { mm } };
            StringAssert.StartsWith("(", Jx2Attrs.RangeTexts(one)[0]); StringAssert.Contains("%", Jx2Attrs.RangeTexts(one)[0]);
            // Dòng phần trăm ghi phần trăm một chữ số lẻ như trị số của dòng
            var pr = Jx2Attrs.Roll(w, w.Lvl, 4, new Rng(11)).Concat(Enumerable.Range(0, 200).SelectMany(k => Jx2Attrs.Roll(w, w.Lvl, 4, new Rng(k))))
                .First(a => a.J != null && Jx2Attrs.CURVE[a.K].Pct && Jx2Attrs.RangeOf(a, w, w.Lvl, out _, out _));
            var pit = new Item { Id = 2, Slot = w.Slot, T = w.Id, Lvl = w.Lvl, Q = 1, Affix = new List<Affix> { pr } };
            StringAssert.IsMatch(@"^\(\d+,\d% - \d+,\d%(, .*)?\)$", Jx2Attrs.RangeTexts(pit)[0]);
            // Đồ cũ (dòng không có cấp dòng) không ghi khoảng
            var old = new Item { Id = 3, Slot = w.Slot, T = w.Id, Lvl = w.Lvl, Q = 1, Affix = new List<Affix> { new Affix { K = "mayman", V = 3 } } };
            Assert.IsNull(Jx2Attrs.RangeTexts(old)[0]);
        }
    }
}
