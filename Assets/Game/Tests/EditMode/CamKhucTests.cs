// Cầm khúc ngồi tấu của Nga My Tục Gia (SkillDef.Sit, Core/Sim/Game.Song.cs, chủ dự án 23/12/2026): tung khúc thì ngồi xuống SIT_IN giây
// rồi ngồi tấu đủ Ticks × Every giây, đứng yên, mỗi nhịp đánh kẻ địch quanh thân; bước đi, Đoạn Thủy, chiêu khác, ra lệnh đánh, choáng, hết
// nội lực thì khúc dừng ngay. Vũ đạo Thúy Yên Vũ Tiên (Dance, không Sit) vẫn đi lại tự do khi múa.
using System;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class CamKhucTests
    {
        const double DT = 0.05;
        static void Run(Game g, double sec) { for (int i = 0; i < sec / DT; i++) { g.Tick(DT); g.Events.Clear(); } }
        static Game Test(string sect, string branch)
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 5);
            g.StartTest(sect, branch); g.Events.Clear(); return g;
        }
        /// <summary>Giữ một hình nhân cách người chơi d ô theo hướng thông thoáng, bỏ các hình nhân khác</summary>
        static Actor Lone(Game g, double d)
        {
            var p = g.Player; var t = g.Mobs.Find(m => m.Def.Id == "honhan"); g.Mobs.RemoveAll(m => m != t);
            bool Free(double x, double y) { int n = (int)g.Map.N, i = (int)Math.Floor(x), j = (int)Math.Floor(y); return i >= 0 && j >= 0 && i < n && j < n && g.Map.Block[j * n + i] == 0; }
            for (int k = 0; k < 16; k++)
            {
                double a = k * Math.PI / 8; bool ok = true;
                for (double s = 0; s <= d + 3 && ok; s += 0.25) ok = Free(p.X + Math.Cos(a) * s, p.Y + Math.Sin(a) * s);
                if (!ok) continue;
                t.X = p.X + Math.Cos(a) * d; t.Y = p.Y + Math.Sin(a) * d; t.Path.Clear(); p.Dir = a; return t;
            }
            Assert.Fail("không có hướng thông thoáng"); return null;
        }
        static int SitZones(Game g) => g.Zones.FindAll(z => z.Skill != null && z.Skill.Sit).Count;

        [Test]
        public void KhucNgoiTauDungThoiGianVaDuNhip()
        {
            var g = Test("ngami", "jx9"); var p = g.Player; var t = Lone(g, 1.5);
            foreach (var id in new[] { "jx91", "jx93", "jx95", "jx97", "jx100", "jx101", "jx102" }) { Assert.IsTrue(Skills.SKILL[id].Sit, id + " phải là cầm khúc ngồi tấu"); Assert.IsTrue(Skills.SKILL[id].Dance, id); }
            Assert.IsFalse(Skills.SKILL["jx1167"].Sit, "vũ đạo Vũ Tiên không ngồi");
            var sd = Skills.At(Skills.SKILL["jx93"], g.SkillLv("jx93"));
            int ticks = (int)sd.Ticks.Value; double ev = sd.Every.Value;
            double x0 = p.X, y0 = p.Y;
            g.Use("jx93");
            Assert.AreEqual("jx93", g.Playing, "vừa tung là đang tấu (ngồi xuống)"); Assert.IsTrue(g.SongSitting);
            Assert.AreEqual(Skills.SIT_IN, p.CastDur, 1e-9, "ngồi xuống SIT_IN giây, không theo tốc đánh");
            int n = 0, hits = 0, sitTicks = 0, firstHit = -1; bool moved = false, stateOk = true;
            for (; n < 2000 && g.Playing != null; n++)
            {
                g.Tick(DT);
                if (g.Playing != null) { if (g.SongSitting) sitTicks++; else if (p.State != "song") stateOk = false; }
                foreach (var e in g.Events) if (e is ZoneHitEvent zh && zh.Id == t.Id) { hits++; if (firstHit < 0) firstHit = n; }
                g.Events.Clear();
                moved |= Math.Abs(p.X - x0) > 1e-9 || Math.Abs(p.Y - y0) > 1e-9;
            }
            Assert.IsNull(g.Playing, "khúc phải tự hết");
            Assert.IsTrue(stateOk, "trong lúc tấu người chơi ở trạng thái song");
            Assert.IsFalse(moved, "ngồi tấu thì đứng yên");
            Assert.AreEqual(ticks, hits, "đủ Ticks nhịp, mỗi nhịp đánh hình nhân một lần");
            Assert.AreEqual((int)Math.Round(Skills.SIT_IN / DT) - 1, sitTicks, 1, "ngồi xuống SIT_IN giây rồi mới tấu");
            Assert.AreEqual((int)Math.Round(Skills.SIT_IN / DT) - 1, firstHit, 1, "nhịp đầu ngay khi ngồi xong");
            Assert.AreEqual((Skills.SIT_IN + ticks * ev) / DT, n, 2, "cả khúc dài SIT_IN + Ticks × Every giây");
            Assert.AreEqual(0, SitZones(g), "khúc hết thì vùng tan");
            Assert.AreEqual("idle", p.State);
        }

        [Test]
        public void DaTauThiGiuChanToiHetKhuc()
        {
            // Luật JX2 (chủ dự án duyệt 24/12/2026): đã tấu thì bị giữ tới hết khúc; bước đi giữa khúc không dừng khúc, khúc xong mới đi
            var g = Test("ngami", "jx9"); var p = g.Player; var t = Lone(g, 1.5);
            g.Use("jx93"); Run(g, 2);
            Assert.AreEqual("song", p.State); Assert.AreEqual(1, SitZones(g));
            double x0 = p.X, y0 = p.Y;
            Assert.IsTrue(g.MoveTo(p.X - (t.X - p.X), p.Y - (t.Y - p.Y)));
            g.Tick(DT); g.Events.Clear();
            Assert.AreEqual("jx93", g.Playing, "bước đi giữa khúc: vẫn tấu"); Assert.AreEqual(x0, p.X, 1e-9); Assert.AreEqual(y0, p.Y, 1e-9);
            for (int i = 0; i < 4000 && g.Playing != null; i++) { g.Tick(DT); g.Events.Clear(); }
            Assert.IsNull(g.Playing, "khúc tự hết"); g.Tick(DT); g.Events.Clear();
            Assert.Greater(Math.Abs(p.X - x0) + Math.Abs(p.Y - y0), 0, "khúc xong thì đi tiếp lệnh đi");
            // Đi phím lúc đang ngồi xuống: vẫn tấu
            g = Test("ngami", "jx9"); p = g.Player; t = Lone(g, 1.5);
            g.Use("jx93"); g.Tick(DT); g.Events.Clear(); Assert.IsTrue(g.SongSitting);
            g.Nudge(1, 0); g.Tick(DT); g.Events.Clear(); Assert.AreEqual("jx93", g.Playing, "đi phím lúc ngồi xuống vẫn tấu");
            // Đoạn Thủy Tâm Pháp: dừng ngay, không đợi hết khúc
            g = Test("ngami", "jx9"); p = g.Player; t = Lone(g, 1.5);
            g.Use("jx93"); Run(g, 3); Assert.AreEqual("jx93", g.Playing);
            g.Use("jx94");
            Assert.IsNull(g.Playing, "Đoạn Thủy ngắt khúc ngay"); Assert.AreEqual("cast", p.State, "Đoạn Thủy ra đòn ngay, không xếp hàng"); Assert.IsNull(g.Queued);
            Run(g, 1); Assert.AreEqual(0, SitZones(g));
            // Tung khúc khác hay ra lệnh đánh giữa khúc: khúc cũ vẫn tấu, khúc mới xếp hàng chờ
            g = Test("ngami", "jx9"); p = g.Player; t = Lone(g, 1.5);
            g.Use("jx93"); Run(g, 3);
            g.Use("jx91"); g.Attack(t.Id); Run(g, 1);
            Assert.AreEqual("jx93", g.Playing, "khúc mới, lệnh đánh không ngắt khúc đang tấu"); Assert.AreEqual("jx91", g.Queued);
            Assert.AreEqual("busy", g.Cast("jx91"), "đang tấu thì chiêu khác bận");
        }

        [Test]
        public void DangDanhMaTungKhucThiNgoiTau()
        {
            // Đang có lệnh đánh lặp (auto, người chơi bấm quái) rồi tung khúc: khúc bỏ lệnh đánh, ngồi tấu đủ khúc
            var g = Test("ngami", "jx9"); var p = g.Player; var t = Lone(g, 1.5);
            g.Attack(t.Id); Run(g, 1); Assert.IsNotNull(g.Order);
            // Đang dở nhát đánh thường thì khúc xếp hàng, dứt nhát là ngồi xuống
            g.Use("jx93"); for (int i = 0; i < 40 && g.Playing == null; i++) { g.Tick(DT); g.Events.Clear(); }
            Assert.AreEqual("jx93", g.Playing);
            Run(g, 0.5); Assert.AreEqual("jx93", g.Playing, "lệnh đánh cũ không được ngắt khúc vừa tung"); Assert.IsNull(g.Order);
            Run(g, 2); Assert.AreEqual("song", p.State);
            // Lệnh đánh bằng chính khúc (chiêu quanh thân đi vào bán kính rồi tung)
            g = Test("ngami", "jx9"); p = g.Player; t = Lone(g, 1.5);
            g.Attack(t.Id, "jx93"); Run(g, 2);
            Assert.AreEqual("jx93", g.Playing); Assert.AreEqual("song", p.State);
        }

        [Test]
        public void ChoangHetNoiLucThiDungKhuc()
        {
            var g = Test("ngami", "jx9"); var p = g.Player; Lone(g, 1.5);
            g.Use("jx93"); Run(g, 2); Assert.AreEqual("jx93", g.Playing);
            p.Buffs.Add(new Buff { Id = "thu_choang", Name = "Choáng", Good = false, Stun = true, T = 1, Dur = 1 });
            g.Tick(DT); g.Events.Clear();
            Assert.IsNull(g.Playing, "bị choáng thì khúc dừng"); Assert.AreEqual(0, SitZones(g));
            // Ngoài Thử võ công: hết nội lực thì khúc dừng
            g = Test("ngami", "jx9"); p = g.Player; Lone(g, 1.5);
            g.Use("jx93"); Run(g, 1); Assert.AreEqual("song", p.State);
            g.Testing = null; p.Mp = 0; p.St.MpRegen = 0;
            Run(g, 2); Assert.IsNull(g.Playing, "hết nội lực phải dừng khúc"); Assert.AreEqual("idle", p.State);
        }

        [Test]
        public void HieuUngXauGieoTheoTungNhip()
        {
            // Mê Tâm Phiêu Hương Khúc: mỗi nhịp có xác suất choáng; khúc kéo dài thì gieo theo từng nhịp, không dính cả khúc hay trượt cả khúc
            var g = Test("ngami", "jx9"); var t = Lone(g, 1.2);
            var sd = Skills.At(Skills.SKILL["jx101"], g.SkillLv("jx101"));
            Assert.IsTrue(sd.Debuff?.Stun == true && sd.Debuff.Chance > 0 && sd.Debuff.Chance < 1);
            bool mixed = false; int procs = 0, total = 0;
            for (int k = 0; k < 6 && !mixed; k++)
            {
                g.Use("jx101"); Buff last = null; int got = 0, hits = 0;
                for (int i = 0; i < 2000 && g.Playing != null; i++)
                {
                    g.Tick(DT);
                    foreach (var e in g.Events) if (e is DmgEvent d && d.Id == t.Id && d.Dot != true) hits++;
                    g.Events.Clear();
                    var b = t.Buffs.Find(x => x.Id == "jx101");
                    if (b != null && b != last) got++;
                    last = b;
                }
                procs += got; total += hits;
                if (got > 0 && got < hits) mixed = true;
                Run(g, 2.5); // hết choáng, hết hồi chiêu (Thử võ công không hồi chiêu)
            }
            Assert.IsTrue(mixed, $"hiệu ứng xấu phải gieo từng nhịp ({procs} lần dính trên {total} nhịp trúng)");
        }

        [Test]
        public void VuTienVanDiLaiKhiMua()
        {
            var g = Test("thuyyen", "jx29"); var p = g.Player; var t = Lone(g, 1.5);
            g.Use("jx1167"); for (int i = 0; i < 200 && p.State == "cast"; i++) { g.Tick(DT); g.Events.Clear(); }
            Assert.AreEqual("jx1167", g.Dancing); Assert.IsNull(g.Playing, "vũ đạo không phải cầm khúc ngồi tấu");
            double x0 = p.X, y0 = p.Y;
            Assert.IsTrue(g.MoveTo(p.X - (t.X - p.X) * 2, p.Y - (t.Y - p.Y) * 2));
            Run(g, 1);
            Assert.Greater(Math.Sqrt((p.X - x0) * (p.X - x0) + (p.Y - y0) * (p.Y - y0)), 0.5, "múa vẫn đi lại được");
            Assert.AreEqual("jx1167", g.Dancing, "đi lại không dừng điệu múa");
            // Vùng múa vẫn đánh theo nhịp (TickZones) và báo chỗ trúng cho hình
            int zh = 0; t.X = p.X + 0.5; t.Y = p.Y; g.Stop();
            for (int i = 0; i < 40; i++) { g.Tick(DT); foreach (var e in g.Events) if (e is ZoneHitEvent z && z.Id == t.Id) zh++; g.Events.Clear(); }
            Assert.Greater(zh, 0, "vùng múa đánh hình nhân");
        }

        [Test]
        public void VuDaoDungKhiHetThoiGianJx2()
        {
            // Chủ dự án 23/12/2026: dùng một chiêu múa thì múa mãi là lỗi; mỗi điệu dài đúng thời gian ra chiêu JX2 (Mị Hoa 5 giây, Linh Miêu
            // Vận 10 giây) rồi dừng
            foreach (var (id, dur) in new[] { ("jx1169", 5.0), ("jx1167", 10.0) })
            {
                var sd = Skills.At(Skills.SKILL[id], 1);
                Assert.AreEqual(dur, (sd.Ticks ?? 0) * (sd.Every ?? 0), 0.01, id + ": thời gian điệu múa");
                var g = Test("thuyyen", "jx29"); var p = g.Player; Lone(g, 1.5);
                g.Use(id); for (int i = 0; i < 200 && p.State == "cast"; i++) { g.Tick(DT); g.Events.Clear(); }
                Assert.AreEqual(id, g.Dancing);
                Run(g, dur + 1);
                Assert.IsNull(g.Dancing, id + ": hết thời gian mà vẫn múa");
            }
        }

        [Test]
        public void AutoNgoiTauKhiCoQuaiVaDungKhiVang()
        {
            var g = Test("ngami", "jx9"); var p = g.Player; var t = Lone(g, 1.2);
            var b = new LacKiem.Bot.Bot(g); b.Start();
            void Go(double sec) { for (int i = 0; i < sec / DT; i++) { g.Tick(DT); b.Tick(DT); foreach (var e in g.Events) b.OnEvent(e); g.Events.Clear(); } }
            g.Use("jx93"); Go(4);
            Assert.AreEqual("jx93", g.Playing, "còn quái trong vòng khúc thì auto ngồi tấu tiếp");
            // Hình nhân ra xa ngoài vòng khúc (và ngoài tầm auto tìm quái): khoảng SONG_IDLE giây sau thì auto dừng khúc
            g.Mobs.Clear();
            Go(BotConfig.SONG_IDLE - 0.5); Assert.AreEqual("jx93", g.Playing, "chưa đủ SONG_IDLE giây vắng quái");
            Go(1.0); Assert.AreNotEqual("jx93", g.Playing, "vắng quái quá SONG_IDLE giây thì auto dừng khúc");
        }
    }
}
