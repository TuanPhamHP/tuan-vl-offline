// Chỉnh chiêu Thiếu Lâm theo chủ dự án 23/12/2026: Sư Tử Hống, Cà Sa Phục Ma, Vô Tướng Thần Công, Phá Ma Chú (Thiền Tông), Đạt Ma Võ Kinh
// (Tục Gia lên tầng). Dữ liệu ở Tools/Jx2Gen/ovr_thieulam_caibang.py, lõi ở Sim/Game.Combat.cs
using System;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class ChieuThieuLamTests
    {
        const double DT = 0.05;
        static Game Test(string sect, string branch)
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 5);
            g.StartTest(sect, branch); g.Events.Clear(); return g;
        }
        static double Dist(double ax, double ay, double bx, double by) => Math.Sqrt((ax - bx) * (ax - bx) + (ay - by) * (ay - by));
        /// <summary>Chỉ giữ một hình nhân, cách người chơi d ô theo hướng thông thoáng thêm extra ô phía sau (chỗ để bị đẩy lùi)</summary>
        static Actor Lone(Game g, double d, double extra = 1)
        {
            var p = g.Player; var t = g.Mobs.Find(m => m.Def.Id == "honhan"); g.Mobs.RemoveAll(m => m != t);
            // Luật trúng trượt mới (chủ dự án chốt 29/12/2026): người chơi cũng trượt theo né; thử cơ chế chiêu nên đặt né của hình nhân bằng 0
            t.St.DodgeR = 0;
            bool Free(double x, double y) { int n = (int)g.Map.N, i = (int)Math.Floor(x), j = (int)Math.Floor(y); return i >= 0 && j >= 0 && i < n && j < n && g.Map.Block[j * n + i] == 0; }
            for (int k = 0; k < 16; k++)
            {
                double a = k * Math.PI / 8; bool ok = true;
                for (double s = 0; s <= d + extra && ok; s += 0.25) ok = Free(p.X + Math.Cos(a) * s, p.Y + Math.Sin(a) * s);
                if (!ok) continue;
                t.X = p.X + Math.Cos(a) * d; t.Y = p.Y + Math.Sin(a) * d; t.Path.Clear(); p.Dir = a; return t;
            }
            Assert.Fail("không có hướng thông thoáng"); return null;
        }
        static void Run(Game g, double sec) { for (int i = 0; i < sec / DT; i++) { g.Tick(DT); g.Events.Clear(); } }

        [Test]
        public void SuTuHongTheoSoDoJx2()
        {
            // Thời gian ra chiêu đo trong server JX2 (11 khung), nhanh hơn mức giảm 30% chủ dự án đặt trước đó
            foreach (var lv in new double[] { 1, 5 }) Assert.AreEqual(11 / 18.0, Skills.At(Skills.SKILL["jx54"], lv).Cast, 0.01);
        }

        [Test]
        public void CaiBangBongCham20PhanTram()
        {
            // Cái Bang Ô Y (bổng): chiêu tấn công thi triển lâu gấp 1,25 (tốc 0,8 lần), đòn thường giữ nguyên (CAST_K trong gen_skills.py)
            // Số gốc là thời gian ra chiêu cấp 1 đo trong server JX2
            foreach (var (id, cast) in new[] { ("jx116", 12 / 18.0), ("jx123", 19 / 18.0), ("jx408", 1.0) })
                Assert.AreEqual(cast * 1.25, Skills.At(Skills.SKILL[id], 1).Cast, 0.01, id);
        }

        [Test]
        public void CaSaTheoSoDoJx2VaDayLuiHaiNhip()
        {
            Assert.AreEqual(15 / 18.0, Skills.At(Skills.SKILL["jx52"], 1).Cast, 0.01, "thời gian ra chiêu đo trong server JX2 (15 khung)");
            var g = Test("thieulam", "jx3"); var p = g.Player; var t = Lone(g, 3, 4);
            Assert.AreEqual("ok", g.Cast("jx52", t));
            int hits = 0; double d1 = -1;
            for (int i = 0; i < 200 && (p.State == "cast" || g.Projs.Count > 0); i++)
            {
                g.Tick(DT);
                foreach (var e in g.Events) if (e is DmgEvent dm && dm.Id == t.Id) { hits++; if (hits == 1) d1 = -2; }
                if (d1 == -2) { Run(g, 0.1); d1 = Dist(t.X, t.Y, p.X, p.Y); }
                g.Events.Clear();
            }
            Assert.AreEqual(2, hits, "hai nhịp, mỗi nhịp một lần trúng");
            Assert.AreEqual(4, d1, 0.4, "nhịp đầu đẩy lùi 1 ô");
            Assert.AreEqual(5.5, Dist(t.X, t.Y, p.X, p.Y), 0.4, "nhịp sau đẩy lùi thêm 1,5 ô");
        }

        [Test]
        public void VoTuongTrietTieuNgoaiCong()
        {
            var g = Test("thieulam", "jx3"); var p = g.Player; var m = Lone(g, 3);
            g.Use("jx53"); Run(g, 2.5);
            var b = p.Buffs.Find(x => x.Id == "jx53"); Assert.IsNotNull(b, "có khiên Vô Tướng"); Assert.Greater(b.PShield ?? 0, 2000);
            double hp = p.Hp, sh = b.PShield.Value;
            // Đòn ngoại công của quái (đạn có chủ là quái, công 300, chắc chắn trúng): trừ thẳng vào khiên, máu không mất
            m.St.Patk = 300; m.St.AccR = 1e9;
            g.Projs.Add(new Projectile { Id = 990001, X = p.X + 2, Y = p.Y, Vx = -7.5, Vy = 0, Left = 6, Owner = m.Id, Coef = 1, Hit = new System.Collections.Generic.List<double>(), Friendly = false, R = 0.4 });
            bool blocked = false; for (int i = 0; i < 20; i++) { g.Tick(DT); foreach (var e in g.Events) blocked |= e is ResistEvent r && r.Block; g.Events.Clear(); }
            Assert.IsTrue(blocked, "khiên triệt tiêu đòn"); Assert.AreEqual(hp, p.Hp, 1e-6, "đòn bị triệt tiêu hết");
            Assert.Less(b.PShield.Value, sh, "khiên giảm đúng bằng sát thương đỡ");
        }

        [Test]
        public void PhaMaChuPhaNguHanhPhongNgu()
        {
            var g = Test("thieulam", "jx3"); var t = Lone(g, 4);
            Buff db = null;
            for (int k = 0; k < 12 && db == null; k++) { Assert.AreEqual("ok", g.Cast("jx49", t)); Run(g, 2); db = t.Buffs.Find(x => x.Id == "jx49"); }
            Assert.IsNotNull(db, "75% dính pháp chú"); Assert.IsTrue(db.NoElem == true, "phòng ngự ngũ hành thành không thuộc tính"); Assert.AreEqual(60, db.Dur);
        }

        [Test]
        public void DatMaChoangThuc2NhuJx2()
        {
            // Thức 2 có sẵn 30% choáng 2 giây như JX2 (chủ dự án chốt lại 24/12/2026), chỉ ở nhịp cuối; tầng 2, 3 choáng 50%, 80%
            var sd = Skills.At(Skills.SKILL["jx31"], 7);
            Assert.IsTrue(sd.Debuff.Stun == true && sd.DebuffLast); Assert.AreEqual(0.3, sd.Debuff.Chance.Value, 1e-9); Assert.AreEqual(2, sd.Debuff.Dur, 1e-9);
            Assert.AreEqual(2, sd.Ups.Length);
            Assert.AreEqual(0.5, sd.Ups[0].Debuff.Chance.Value, 1e-9); Assert.AreEqual(0.8, sd.Ups[1].Debuff.Chance.Value, 1e-9);
            // Xác suất lên tầng theo cấp chiêu của JX2: cấp 1, 2 bằng 0, cấp 7 là 15% (tầng 2) và 5% (tầng 3)
            Assert.AreEqual(0, sd.Ups[0].At(2)); Assert.AreEqual(0.15, sd.Ups[0].At(7), 1e-9); Assert.AreEqual(0.05, sd.Ups[1].At(7), 1e-9);
            // Cấp 1, không có May Mắn: không lên tầng, choáng chỉ do 30% của thức 2
            var g = Test("thieulam", "jx2"); var p = g.Player; var t = Lone(g, 1.2); g.C.Skills["jx31"] = 1;
            int stun = 0, ups = 0;
            for (int k = 0; k < 20; k++)
            {
                p.St.Tier2 = 0; p.St.Tier3 = 0; Assert.AreEqual("ok", g.Cast("jx31", t));
                for (int i = 0; i < 60; i++) { g.Tick(DT); foreach (var e in g.Events) ups += e is SkillUpEvent ? 1 : 0; g.Events.Clear(); if (t.Buffs.Exists(x => x.Stun == true)) { stun++; t.Buffs.Clear(); } }
            }
            Assert.AreEqual(0, ups); Assert.Greater(stun, 0, "thức 2 có 30% choáng"); Assert.Less(stun, 20, "30%, không phải lần nào cũng choáng");
            stun = 0;
            // Lên tầng chắc chắn: có chữ tầng nổi lên và có choáng
            for (int k = 0; k < 10; k++)
            {
                p.St.Tier2 = 1; p.St.Tier3 = 0; Assert.AreEqual("ok", g.Cast("jx31", t));
                for (int i = 0; i < 60; i++) { g.Tick(DT); foreach (var e in g.Events) ups += e is SkillUpEvent ? 1 : 0; g.Events.Clear(); if (t.Buffs.Exists(x => x.Stun == true)) { stun++; t.Buffs.Clear(); } }
            }
            Assert.AreEqual(10, ups, "mỗi lần tung đều lên tầng 2"); Assert.Greater(stun, 0, "lên tầng thì có choáng");
        }
    

        [Test]
        public void VoNgaNoiLucGanhSatThuong()
        {
            double Taken(bool buff, out double mpUsed)
            {
                var g = Test("vodang", "daogia"); var p = g.Player; var m = Lone(g, 3); m.St.Patk = 6000; m.St.AccR = 1e9;
                if (buff) { g.Use("jx132"); Run(g, 2.5); Assert.IsNotNull(p.Buffs.Find(x => x.Id == "jx132" && x.MpGuard > 0), "có Vô Ngã"); }
                p.Hp = p.St.HpMax; p.Mp = p.St.MpMax; double hp = p.Hp, mp = p.Mp, minMp = mp;
                g.Projs.Add(new Projectile { Id = 990002, X = p.X + 2, Y = p.Y, Vx = -7.5, Vy = 0, Left = 6, Owner = m.Id, Coef = 1, Hit = new System.Collections.Generic.List<double>(), Friendly = false, R = 0.4 });
                for (int i = 0; i < 20; i++) { g.Tick(DT); g.Events.Clear(); minMp = Math.Min(minMp, p.Mp); }
                mpUsed = mp - minMp; return hp - p.Hp;
            }
            double raw = Taken(false, out _), guarded = Taken(true, out var mpUsed);
            Assert.Greater(raw, 0, "không có Vô Ngã thì mất máu");
            Assert.Less(guarded, raw * 0.9, "có Vô Ngã thì một phần sát thương chuyển sang nội lực");
            Assert.Greater(mpUsed, 0, "nội lực bị trừ khi gánh đòn");
        }

        /// <summary>Mọi chiêu có tăng sức hay hiệu ứng có số thì bảng Võ công phải ghi được thành chữ (Data/SkillText.cs)</summary>
        [Test]
        public void MoiHieuQuaDeuCoChu()
        {
            var skip = new System.Collections.Generic.HashSet<string> { "Id", "Name", "T", "Dur", "Good", "Color", "Src", "Tick", "Chance" };
            var missing = new System.Collections.Generic.List<string>();
            foreach (var s0 in Skills.SKILLS)
            {
                if (!Skills.IsNew(s0)) continue;
                var s = Skills.At(s0, s0.Max ?? 1);
                foreach (var (b, lines, kind) in new[] { (s.Buff, SkillText.BuffLines(s.Buff), "Buff"), (s.Debuff, SkillText.DebuffLines(s.Debuff), "Debuff") })
                {
                    if (b == null) continue;
                    foreach (var f in typeof(Buff).GetFields())
                    {
                        if (skip.Contains(f.Name)) continue; var v = f.GetValue(b);
                        bool set = v is double d ? d != 0 : v is bool bb ? bb : v != null && !(v is double?);
                        if (v is bool? || v is double?) set = v != null && !(v is double dd && dd == 0) && !(v is bool bf && !bf);
                        if (set && lines.Count == 0) missing.Add($"{s.Id} {s.Name}: {kind}.{f.Name}");
                    }
                }
            }
            Assert.IsEmpty(missing, string.Join("; ", missing));
        }
    }
}
