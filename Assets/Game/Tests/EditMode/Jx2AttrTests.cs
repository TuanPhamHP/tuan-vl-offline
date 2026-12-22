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
        [TearDown] public void Bo() { Jx2Items.Unload(); Jx2Attrs.Unload(); }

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
                        // Choáng, định thân, làm chậm lấy số từ bảng gốc (giây, phần), không theo đường cong
                        if (!a.K.StartsWith("proc_")) Assert.LessOrEqual(System.Math.Abs(a.V), Jx2Attrs.CURVE[a.K].Max(t.Lvl) * 1.0001, a.K + " vượt trần của game");
                        Assert.AreNotEqual("goldP", a.K, "Tiền rơi đã bỏ");
                        if (a.K == "allPot8") Assert.GreaterOrEqual(q, 3, "(Cao) Tất cả thuộc tính chỉ từ Cực phẩm");
                    }
                }
            }
            // Tiềm năng ghép JX2 và dòng riêng của game đều rơi được trên áo
            foreach (var k in new[] { "coluc", "thechat", "khihai", "ychi", "mayman", "hpP" }) Assert.IsTrue(seen.Contains(k), "không thấy dòng " + k);
            Assert.IsFalse(seen.Contains("leech"), "Hút máu chỉ trên vũ khí, trang sức");
            // Cùng seed thì cùng dòng (RNG riêng của món, không đụng RNG chiến đấu)
            var a1 = Jx2Attrs.Roll(t, t.Lvl, 4, new Rng(7)); var a2 = Jx2Attrs.Roll(t, t.Lvl, 4, new Rng(7));
            Assert.AreEqual(string.Join(",", a1.Select(x => x.K + x.V)), string.Join(",", a2.Select(x => x.K + x.V)));
        }

        [Test]
        public void ChiSoCongDongThuocTinh()
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); c.Lvl = 50;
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
            Assert.Greater(s5.Patk, s0.Patk, "Tất cả thuộc tính chưa cộng Cơ Lực");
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
    }
}
