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
                        var sk = Skills.Of("vodang", "daogia").Concat(Skills.BookOf("vodang", "daogia")).First(s => l.Text.Contains(s.Name));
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
                var g = Ready(seed, null); g.C.Lvl = 60; g.Refresh(); Assert.IsTrue(g.StartDuel(1, "vodang", "daogia"), g.DuelWhy()); PastReady(g);
                var m = Foe(g); var p = g.Player;
                bool got = false;
                for (int i = 0; i < 400 && g.Duel != null; i++)
                {
                    // mỗi 2 giây người chơi bước tới sát đấu thủ; trong 2 giây đó (đấu thủ đang ra đòn thì phải dứt đòn đã) đấu thủ có giãn ra được không
                    if (i % 40 == 0) { if (i > 0) { n++; if (got) far++; } got = false; p.X = m.X + 0.8; p.Y = m.Y; p.Px = p.X; p.Py = p.Y; }
                    p.Hp = p.St.HpMax; g.Attack(m.Id); g.Tick(0.05); g.Events.Clear();
                    double d = Math.Sqrt((m.X - p.X) * (m.X - p.X) + (m.Y - p.Y) * (m.Y - p.Y));
                    if (i % 40 > 10 && d >= 2.5) got = true;
                }
            }
            Assert.Greater(far / n, 0.3, $"đấu thủ đánh xa chỉ giãn ra được trong {far / n:P0} lần bị áp sát");
        }

        [Test]
        public void CamTauKhucVaDoanThuyDoiKhuc()
        {
            // Bộ não chung (Game.Pk.Song.cs): Cầm ngồi tấu khúc như người chơi (đứng yên, vùng bám người đánh người chơi mỗi nhịp), người chơi
            // ra khỏi vùng khúc thì Đoạn Thủy Tâm Pháp dừng khúc
            int sang = 0, cut = 0; double hurt = 0;
            for (int seed = 1; seed <= 3; seed++)
            {
                var g = Ready(seed); Assert.IsTrue(g.StartDuel(2, "ngami", "jx9"), g.DuelWhy()); PastReady(g);
                var m = Foe(g); var p = g.Player; string name = g.Duel.Name; bool moved = false;
                for (int i = 0; i < 400 && g.Duel != null; i++)
                {
                    // Người chơi đứng yên sát đấu thủ (dính choáng) cho tới khi đấu thủ tấu, rồi chạy xa ngoài vùng khúc
                    if (!moved) { p.X = m.X + 1.5; p.Y = m.Y; if (!p.Buffs.Exists(b => b.Id == "thu-choang")) p.Buffs.Add(new Buff { Id = "thu-choang", Name = "choáng", Stun = true, T = 3, Dur = 3, Good = false }); }
                    double hp0 = p.Hp; p.Hp = Math.Max(p.Hp, p.St.HpMax * 0.5); hp0 = p.Hp;
                    g.Tick(0.05);
                    if (m.State == "song") { sang++; Assert.IsTrue(g.Zones.Exists(z => z.Owner == m.Id && !z.Friendly && z.Chase == m.Id), "khúc phải có vùng bám người"); }
                    if (!moved) hurt += Math.Max(0, hp0 - p.Hp);
                    if (m.State == "song" && sang > 30 && !moved) { moved = true; p.Buffs.RemoveAll(b => b.Id == "thu-choang"); p.X = m.X + 9; p.Y = m.Y; }
                    if (moved) { p.X = m.X + 9; p.Y = m.Y; }
                    foreach (var e in g.Events) if (e is LogEvent l && l.Text.StartsWith(name + " tung Đoạn Thủy")) cut++;
                    g.Events.Clear();
                }
            }
            Assert.Greater(sang, 30, "Cầm không ngồi tấu khúc nào");
            Assert.Greater(hurt, 0, "khúc của Cầm không đánh trúng người chơi đứng trong vùng");
            Assert.Greater(cut, 0, "người chơi ra khỏi vùng khúc mà Cầm không Đoạn Thủy dừng khúc");
        }

        [Test]
        public void ButQuanTuRoiNoiChuoiVaTanAnh()
        {
            // Kế đánh của Võ Đang Tục Gia (Data/PkPlan.cs): Quân Tử định dính thì nối lướt (Càn Khôn, Thế Vân) hay Thất Tinh; Bắc Đẩu Thất Tinh trận
            // bật là tăng sức giữ mãi, trừ nội lực; mất máu thì Tàn Ảnh tàng hình vô địch, hồi chiêu tính từ lần tàng hình như người chơi
            int follow = 0, quan = 0, inv = 0, drained = 0, hideCd = 0, hideNoCd = 0;
            var after = new[] { "Càn Khôn Quyết", "Thế Vân Tung", "Thất Tinh Quyết" };
            for (int seed = 1; seed <= 4; seed++)
            {
                var g = Ready(seed); Assert.IsTrue(g.StartDuel(2, "vodang", "jx15"), g.DuelWhy()); PastReady(g);
                var m = Foe(g); var p = g.Player; string name = g.Duel.Name; m.X = p.X + 4; m.Y = p.Y;
                var seq = new List<string>(); double mp0 = -1; bool wasHid = false;
                for (int i = 0; i < 600 && g.Duel != null; i++)
                {
                    p.Hp = Math.Max(p.Hp, p.St.HpMax * 0.5);
                    if (i == 300) m.Hp = m.St.HpMax * 0.8;
                    if (m.Buffs.Exists(b => b.Id == "jx155" && b.Drain > 0)) { if (mp0 < 0) mp0 = m.Mp; else if (m.Mp < mp0 - 1e-6) drained++; mp0 = m.Mp; }
                    if (m.Buffs.Exists(b => b.Inv == true)) inv++;
                    // Lúc vừa tàng hình (nhịp đầu có tàng hình), Tàn Ảnh phải đang hồi chiêu
                    bool hid = m.Buffs.Exists(b => b.Id == "jx156:an"); if (hid && !wasHid) { if (g.Duel.Cds["jx156"] > 0) hideCd++; else hideNoCd++; }
                    wasHid = hid;
                    g.Tick(0.05);
                    foreach (var e in g.Events) if (e is LogEvent l && l.Text.StartsWith(name + " tung ")) seq.Add(l.Text.Substring(name.Length + 6).TrimEnd('.'));
                    g.Events.Clear();
                }
                for (int i = 0; i < seq.Count; i++)
                {
                    if (seq[i] != "Quân Tử Công") continue; quan++;
                    for (int j = i + 1; j < Math.Min(seq.Count, i + 3); j++) if (after.Contains(seq[j])) { follow++; break; }
                }
            }
            Assert.Greater(quan, 0, "Bút không dùng Quân Tử Công");
            Assert.Greater(follow, 0, "Quân Tử dính mà Bút không nối lướt hay Thất Tinh");
            Assert.Greater(inv, 0, "Bút mất máu mà không Tàn Ảnh vô địch");
            Assert.Greater(hideCd, 0); Assert.AreEqual(0, hideNoCd, "Bút đang tàng hình mà Tàn Ảnh chưa vào hồi chiêu");
            Assert.Greater(drained, 0, "Bắc Đẩu Thất Tinh trận bật mà không trừ nội lực");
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
                var sk = g.Duel.Kit.First(s => s.Name == kv.Key);
                double cd = Math.Max(0.5, sk.Cd * (1 - m.St.Cdr)); Assert.LessOrEqual(kv.Value, Math.Floor(60 / cd) + 1, $"{kv.Key} tung {kv.Value} lần trong 60 giây (hồi {cd:0.0} giây)");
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
            CollectionAssert.Contains(ArenaAi.Branches("thieulam"), "votong", "Võ Tông lên đài từ vòng 3 (đấu thủ có tụ khí)");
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

        [Test]
        public void DungNhanVatNhuNguoiChoi()
        {
            // Đấu thủ là nhân vật đầy đủ (Chars.BuildFighter): tiềm năng đúng tổng điểm theo cấp, dồn tiềm năng chính trước; chiêu không quá cấp
            // mở; đồ bộ sư môn của nhánh theo cấp và hạng, cường hóa theo hạng; cấp 90 hạng cao có Kim Xà, Văn Sức
            if (!Jx2Items.LoadDefault()) Assert.Ignore("chưa có Jx2Data/items.tsv");
            foreach (var (lvl, tier) in new[] { (60.0, 0), (60.0, 1), (60.0, 2), (90.0, 2) })
            {
                var c = Chars.BuildFighter(new FighterSpec { Name = "Thử", Gender = "nam", Sect = "vodang", Branch = "daogia", Lvl = lvl, Tier = tier, Seed = 5 });
                double total = Chars.TotalPotential(lvl, 0), sum = 0; foreach (var k in Jx2Attrs.POT5) sum += c.Attr[k];
                Assert.AreEqual(total, sum, 1e-6, $"cấp {lvl}: tổng tiềm năng");
                Assert.AreEqual(Math.Min(Attrs.AllocCap(0), total), c.Attr["noinang"], 1e-6, $"cấp {lvl}: Nội công là tiềm năng chính, dồn trước");
                foreach (var kv in c.Skills)
                {
                    var sd = Skills.SKILL[kv.Key]; if (sd == null || sd.Book) continue;
                    double cap = Chars.SkillLvAt(sd, lvl) + (TranPhai.IsTranSkill(sd.Id) ? FighterBuild.TIERS[tier].Thanh : 0);
                    Assert.LessOrEqual(kv.Value, cap, $"cấp {lvl} hạng {tier}: {sd.Name} vượt cấp người chơi cùng cấp học được");
                }
                var w = c.Equip["armor"]; var tp = Jx2Items.Get(w?.T);
                Assert.IsTrue(tp != null && tp.Line == "sm", $"cấp {lvl} hạng {tier}: áo phải là đồ bộ sư môn");
                double want = lvl >= 80 ? (tier >= 2 ? 5 : tier == 1 ? 4 : 4) : tier == 0 ? 1 : 2;
                Assert.AreEqual(want, tp.LTier, $"cấp {lvl} hạng {tier}: bộ sư môn");
                Assert.AreEqual(FighterBuild.TIERS[tier].Plus, w.Plus, $"cấp {lvl} hạng {tier}: cường hóa");
                if (lvl >= 90) Assert.IsTrue(c.Equip["cape"] != null && c.Equip[VanSuc.MU] != null, "cấp 90 hạng cao có Kim Xà, Văn Sức");
                var st = Chars.CalcStats(c); Assert.Greater(st.HpMax, 0); Assert.Greater(st.Matk, 0);
            }
        }

        [Test]
        public void VoTongTuKhiNoiChuoi()
        {
            // Đấu thủ Võ Tông vào trận với ô tụ khí, tung chuỗi La Hán hay Ca Diệp rồi tầng 2 (Vi Đà, Văn Thù) trong cửa sổ nối
            var g = Ready(9); Assert.IsTrue(g.StartDuel(1, "thieulam", "votong"), g.DuelWhy()); PastReady(g);
            var m = Foe(g); var p = g.Player; m.X = p.X + 2; m.Y = p.Y; string name = g.Duel.Name; int tier2 = 0, tier1 = 0;
            for (int i = 0; i < 600 && g.Duel != null; i++)
            {
                p.Hp = p.St.HpMax; g.Tick(0.05);
                foreach (var e in g.Events) if (e is LogEvent l && l.Text.StartsWith(name + " tung "))
                {
                    if (l.Text.Contains(Skills.SKILL["jx38"].Name) || l.Text.Contains(Skills.SKILL["jx39"].Name)) tier2++;
                    if (l.Text.Contains(Skills.SKILL["jx35"].Name) || l.Text.Contains(Skills.SKILL["jx36"].Name)) tier1++;
                }
                g.Events.Clear();
            }
            Assert.Greater(tier1, 0, "Võ Tông không mở chuỗi tầng 1"); Assert.Greater(tier2, 0, "Võ Tông không nối được tầng 2");
        }

        [Test]
        public void DuongMonDatBayVaThuNguDoc()
        {
            // Đường Môn Ám Khí đặt bẫy (vùng Trap của đấu thủ), người chơi dẫm lên thì kích; Ngũ Độc Tà Hiệp gọi cổ trùng, hạ cổ trùng không được kinh nghiệm
            var g = Ready(4); Assert.IsTrue(g.StartDuel(2, "duongmon", "jx6"), g.DuelWhy()); PastReady(g);
            var m = Foe(g); var p = g.Player; Zone trap = null;
            for (int i = 0; i < 800 && g.Duel != null && trap == null; i++)
            {
                if (i % 40 == 0) { p.X = m.X + 4; p.Y = m.Y; p.Px = p.X; p.Py = p.Y; }
                p.Hp = p.St.HpMax; g.Tick(0.05); g.Events.Clear(); trap = g.Zones.Find(z => z.Trap && z.Owner == m.Id);
            }
            Assert.IsNotNull(trap, "Đường Môn không đặt bẫy");
            for (int i = 0; i < 20 && trap.T > 0.4 == false; i++) { g.Tick(0.05); g.Events.Clear(); }
            double hp0 = p.Hp; p.X = trap.X; p.Y = trap.Y; p.Px = p.X; p.Py = p.Y; bool hit = false;
            for (int i = 0; i < 10 && !hit; i++) { g.Tick(0.05); foreach (var e in g.Events) if (e is DmgEvent de && de.ToPlayer) hit = true; g.Events.Clear(); if (!g.Zones.Contains(trap)) hit = true; }
            Assert.IsTrue(hit, "người chơi dẫm bẫy của đấu thủ mà bẫy không kích");

            var g2 = Ready(6); Assert.IsTrue(g2.StartDuel(1, "ngudoc", "jx20"), g2.DuelWhy()); PastReady(g2);
            Actor pet = null; double xp0 = g2.C.Xp;
            for (int i = 0; i < 800 && g2.Duel != null && pet == null; i++) { g2.Player.Hp = g2.Player.St.HpMax; g2.Tick(0.05); g2.Events.Clear(); pet = g2.Mobs.Find(g2.IsPkPet); }
            Assert.IsNotNull(pet, "Tà Hiệp không gọi thú");
            pet.Hp = 1; for (int i = 0; i < 200 && pet.Hp > 0; i++) { g2.Player.Hp = g2.Player.St.HpMax; g2.Attack(pet.Id); g2.Tick(0.05); g2.Events.Clear(); }
            g2.Tick(0.05); Assert.AreEqual(xp0, g2.C.Xp, "hạ cổ trùng của đấu thủ mà vẫn được kinh nghiệm");
            Assert.IsFalse(g2.Mobs.Exists(x => x.Id == pet.Id && x.Hp > 0), "cổ trùng gục phải rời sân");
        }
    }
}
