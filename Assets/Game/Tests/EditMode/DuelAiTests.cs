// Bộ não đấu thủ lôi đài (Sim/Game.Duel.Brain.cs, docs/thiet-ke/loi-dai-ai.md): nối combo khi người chơi dính khống chế, đánh xa giữ tầm,
// cận chiến khinh công áp sát, bơm máu đúng lúc, giữ đúng hồi chiêu và nội lực, câu nói, hình như người chơi.
using System;
using System.Collections.Generic;
using System.Linq;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class DuelAiTests
    {
        static Game Ready(double seed = 11, string sect = "vodang", string branch = "daogia")
        {
            var c = Chars.SimChar("Đấu sĩ", BotConfig.DefaultBot(), "tho"); c.Lvl = 30; c.Fame = 300; c.Side = Points.SIDE_TONG;
            var g = new Game(c, seed); g.Refresh(); if (sect != null) Assert.IsTrue(g.TestBoost(sect, branch)); g.Refresh();
            g.C.Pots["hp"][3] = 10; g.C.Pots["mp"][3] = 10;
            return g;
        }
        static Actor Foe(Game g) => g.Mobs.Find(m => m.Id == g.Duel.MobId);
        /// <summary>Chạy hết đếm ngược, giữ người chơi đầy máu</summary>
        static void PastReady(Game g) { for (int i = 0; i < Arena.READY * 20 + 2; i++) { g.Tick(0.05); g.Events.Clear(); } }
        static bool Ctrl(Buff b) => b != null && (b.Stun == true || b.Root == true || b.Slow > 0);

        [Test]
        public void NoiComboKhiNguoiChoiDinhChoang()
        {
            // Người chơi dính choáng dài: đấu thủ phải dồn chiêu sát thương (có hồi chiêu), không phí chiêu khống chế chồng lên
            int dmgCasts = 0, ctrlCasts = 0;
            for (int seed = 1; seed <= 4; seed++)
            {
                var g = Ready(seed); Assert.IsTrue(g.StartDuel(2, "vodang", "daogia"), g.DuelWhy()); PastReady(g);
                var m = Foe(g); var p = g.Player; m.X = p.X + 3; m.Y = p.Y;
                string name = g.Duel.Name;
                for (int i = 0; i < 80 && g.Duel != null; i++)
                {
                    if (!p.Buffs.Exists(b => b.Id == "thu-choang")) p.Buffs.Add(new Buff { Id = "thu-choang", Name = "choáng", Stun = true, T = 3, Dur = 3, Good = false });
                    p.Hp = p.St.HpMax; g.Tick(0.05);
                    foreach (var e in g.Events) if (e is LogEvent l && l.Text.StartsWith(name + " tung "))
                    {
                        var sk = Skills.Of("vodang", "daogia").First(s => l.Text.Contains(s.Name));
                        if (Ctrl(sk.Debuff)) ctrlCasts++; else if (sk.Coef > 0) dmgCasts++;
                    }
                    g.Events.Clear();
                }
            }
            Assert.Greater(dmgCasts, ctrlCasts * 2, $"người chơi đang choáng mà đấu thủ tung {ctrlCasts} chiêu khống chế, {dmgCasts} chiêu sát thương");
            Assert.Greater(dmgCasts, 4, "không dồn sát thương khi người chơi dính choáng");
        }

        [Test]
        public void DanhXaGiuTamKhiBiApSat()
        {
            // Đấu thủ Võ Đang Đạo Gia (đánh xa) gặp người chơi chỉ đánh tay không cận chiến (Tân Thủ): người chơi cứ áp sát tới cạnh, đấu thủ
            // phải lùi, khinh công ra xa phần lớn thời gian (gặp người chơi đánh xa thì không cần lùi, xem FoeMove)
            double far = 0, n = 0;
            for (int seed = 1; seed <= 3; seed++)
            {
                var g = Ready(seed, null); Assert.IsTrue(g.StartDuel(1, "vodang", "daogia"), g.DuelWhy()); PastReady(g);
                var m = Foe(g); var p = g.Player;
                bool got = false;
                for (int i = 0; i < 400 && g.Duel != null; i++)
                {
                    // mỗi 2 giây người chơi bước tới sát đấu thủ; trong 2 giây đó (đấu thủ đang ra đòn thì phải dứt đòn đã) đấu thủ có giãn ra được không
                    if (i % 40 == 0) { if (i > 0) { n++; if (got) far++; } got = false; p.X = m.X + 0.8; p.Y = m.Y; p.Px = p.X; p.Py = p.Y; }
                    p.Hp = p.St.HpMax; g.Tick(0.05); g.Events.Clear();
                    double d = Math.Sqrt((m.X - p.X) * (m.X - p.X) + (m.Y - p.Y) * (m.Y - p.Y));
                    if (i % 40 > 10 && d >= 2.5) got = true;
                }
            }
            Assert.Greater(far / n, 0.5, $"đấu thủ đánh xa chỉ giãn ra được trong {far / n:P0} lần bị áp sát");
        }

        [Test]
        public void CanChienKhinhCongApSat()
        {
            // Đấu thủ cận chiến (Võ Đang Tục Gia) đứng xa người chơi 9 ô ở hạng cao: phải áp sát (khinh công hay lướt) trong vài giây
            int leaps = 0, rush = 0, near = 0;
            for (int seed = 1; seed <= 4; seed++)
            {
                var g = Ready(seed); Assert.IsTrue(g.StartDuel(2, "vodang", "jx15"), g.DuelWhy()); PastReady(g);
                var m = Foe(g); var p = g.Player; m.X = p.X + 9; m.Y = p.Y; m.Px = m.X; m.Py = m.Y; string name = g.Duel.Name;
                bool got = false;
                for (int i = 0; i < 60 && g.Duel != null; i++)
                {
                    p.Hp = p.St.HpMax; g.Tick(0.05);
                    foreach (var e in g.Events) if (e is LogEvent l && l.Text.StartsWith(name + " tung ") && Skills.Of("vodang", "jx15").Any(s => (s.Kind == "dash" || s.Rush) && l.Text.Contains(s.Name))) rush++;
                    g.Events.Clear();
                    if (Math.Sqrt((m.X - p.X) * (m.X - p.X) + (m.Y - p.Y) * (m.Y - p.Y)) < 3) got = true;
                }
                if (got) near++; leaps += g.Duel?.Leaps ?? 0;
            }
            Assert.GreaterOrEqual(near, 3, "đấu thủ cận chiến không áp sát được trong 3 giây");
            Assert.Greater(leaps + rush, 0, "đấu thủ cận chiến không khinh công hay lướt lần nào để áp sát");
        }

        [Test]
        public void BomMauDungLuc()
        {
            var g = Ready(); Assert.IsTrue(g.StartDuel(1, "vodang", "daogia")); PastReady(g);
            var m = Foe(g);
            // Máu đầy: không uống
            for (int i = 0; i < 40; i++) { g.Player.Hp = g.Player.St.HpMax; g.Tick(0.05); g.Events.Clear(); }
            Assert.AreEqual(0, g.Duel.FoePots, "máu đầy mà vẫn uống bình");
            // Máu còn 30%: uống ngay, và không quá Arena.POTS bình
            m.Hp = m.St.HpMax * 0.3; double hp0 = m.Hp;
            for (int i = 0; i < 4; i++) { g.Player.Hp = g.Player.St.HpMax; g.Tick(0.05); g.Events.Clear(); }
            Assert.AreEqual(1, g.Duel.FoePots, "máu 30% mà chưa uống");
            Assert.Greater(m.Hp, hp0, "uống bình mà máu không lên");
            for (int i = 0; i < 2000 && g.Duel != null; i++) { m.Hp = Math.Min(m.Hp, m.St.HpMax * 0.2); g.Player.Hp = g.Player.St.HpMax; g.Tick(0.05); g.Events.Clear(); }
            Assert.IsTrue(g.Duel == null || g.Duel.FoePots <= Arena.POTS, "uống quá số bình");
        }

        [Test]
        public void HoiChieuVaNoiLucNhuNguoiChoi()
        {
            // Mỗi chiêu không tung nhiều hơn số lần hồi chiêu cho phép trong 60 giây; nội lực không âm
            var g = Ready(5); Assert.IsTrue(g.StartDuel(2, "vodang", "daogia")); PastReady(g);
            var m = Foe(g); string name = g.Duel.Name; var cnt = new Dictionary<string, int>();
            for (int i = 0; i < 1200 && g.Duel != null; i++)
            {
                g.Player.Hp = g.Player.St.HpMax; g.Tick(0.05);
                foreach (var e in g.Events) if (e is LogEvent l && l.Text.StartsWith(name + " tung ")) { var k = l.Text.Substring(name.Length + 6).TrimEnd('.'); cnt[k] = (cnt.TryGetValue(k, out var v) ? v : 0) + 1; }
                g.Events.Clear(); Assert.GreaterOrEqual(m.Mp, 0);
            }
            foreach (var kv in cnt)
            {
                var sk = Skills.Of("vodang", "daogia").First(s => s.Name == kv.Key);
                double cd = sk.Cd * (1 - m.St.Cdr); Assert.LessOrEqual(kv.Value, Math.Floor(60 / cd) + 1, $"{kv.Key} tung {kv.Value} lần trong 60 giây (hồi {cd:0.0} giây)");
            }
            Assert.Greater(cnt.Count, 1, "đấu thủ chỉ dùng một chiêu");
        }

        [Test]
        public void CauNoiVaHinhNhuNguoiChoi()
        {
            var g = Ready(7); Assert.IsTrue(g.StartDuel(1, "ngami")); var d = g.Duel; var m = Foe(g);
            // Hình: nhân vật đúng phái, nhánh, có vũ khí; look của đấu thủ dựng từ nhân vật đó (có mảnh đồ JX2 như người chơi)
            Assert.IsTrue(d.Char != null && d.Char.Sect == "ngami" && d.Char.Branch == d.Branch && d.Char.Equip["weapon"] != null && d.Char.Gender == "nu");
            Assert.IsTrue(m.Look != null && m.Look.Gear != null && m.Look.Female == true, "đấu thủ chưa mang hình người chơi");
            Assert.IsTrue(ArenaAi.Branches("thieulam").All(b => b != "votong"));
            int fxWithSkill = 0; var lines = new List<string>();
            for (int i = 0; i < 1800 && g.Duel != null; i++)
            {
                g.Player.Hp = Math.Max(g.Player.Hp, g.Player.St.HpMax * 0.2); g.Tick(0.05);
                foreach (var e in g.Events) { if (e is FxEvent f && f.Src == m.Id && f.Skill != null) fxWithSkill++; if (e is LogEvent l && l.Tone == "ln" && l.Text.StartsWith(d.Name + ": ")) lines.Add(l.Text); }
                g.Events.Clear();
            }
            Assert.Greater(fxWithSkill, 0, "chiêu của đấu thủ không mang id chiêu để vẽ hiệu ứng JX2");
            Assert.IsTrue(d.Talks.Count > 0 && d.Talks[0].Sit == "vao", "đấu thủ không nói câu vào trận");
            Assert.AreEqual(d.Talks.Count, lines.Count, "câu nói phải hiện ở kênh Lân cận");
            foreach (var t in d.Talks) Assert.IsTrue(GiangHoTalk.Clean(t.Text), t.Text);
            for (int i = 1; i < d.Talks.Count; i++) Assert.AreNotEqual(d.Talks[i - 1].Text, d.Talks[i].Text, "nói lặp câu vừa nói");
            foreach (var sit in ArenaTalk.SAY.Keys) foreach (var s in ArenaTalk.SAY[sit]) Assert.IsTrue(GiangHoTalk.Clean(s.Replace("[", " ").Replace("]", " ").Replace("|", " ")), sit + ": " + s);
        }
    }
}
