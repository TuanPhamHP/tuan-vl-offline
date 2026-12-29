// Kênh chiến trường Nhạn Môn Quan (docs/thiet-ke/chien-truong-bot.md mục C4, Game.ChienTruong.Talk.cs): chỉ huy hô lệnh theo diễn biến
// thật, bot hai phe cà khịa khi có chuyện, thông báo của server; trần tần suất cho điện thoại, không có từ cấm, không làm lệch trận (RNG
// riêng, chỉ đọc state), tắt theo giang hồ.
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
    public class ChienTruongTalkTests
    {
        const double DT = 0.05;
        [SetUp] public void Jx2World() => World.JX2_ONLY = true;
        [TearDown] public void Legacy() => World.JX2_ONLY = false;

        /// <summary>Nhân vật cấp 45 Võ Đang Đạo Gia phe Tống, đứng ở Biện Kinh (như ChienTruongTests)</summary>
        static Game Ready()
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); c.Lvl = 45; c.Sect = "vodang"; c.Branch = "daogia"; c.Side = Points.SIDE_TONG;
            c.Skills = new JsMap<double> { [Skills.Basic("vodang", "daogia").Id] = 1 };
            var g = new Game(c, 11); g.Enter(World.HubOf(ChienTruong.MAP)); g.Refresh(); return g;
        }

        static bool Chan(string tone) => tone == ChienTruongTalk.CH_ALL || tone == ChienTruongTalk.CH_SIDE;

        /// <summary>Một trận đầy đủ có bật kênh (người chơi đứng ở hậu doanh), dùng chung cho các test soi câu</summary>
        sealed class FullRun { public List<BfTalkRow> Rows; public int Logs, BubbleTicks, Dropped; }
        static FullRun full;
        static FullRun Full()
        {
            if (full != null) return full;
            var g = Ready(); g.BfTalkOn = true; g.BfTalkTraceOn = true;
            Assert.IsTrue(g.EnterBattle());
            int logs = 0, bub = 0;
            for (int i = 0; i < (ChienTruong.READY + ChienTruong.FIGHT + 2) / DT && g.Bf != null; i++)
            {
                g.Tick(DT);
                foreach (var e in g.Events) if (e is LogEvent l && Chan(l.Tone)) logs++;
                g.Events.Clear();
                if (g.Bf != null && (g.Allies.Any(a => g.BfBubble(a) != null) || g.Mobs.Any(m => m.Kind == "bf" && g.BfBubble(m) != null))) bub++;
            }
            Assert.IsNull(g.Bf, "trận không kết thúc");
            return full = new FullRun { Rows = new List<BfTalkRow>(g.BfTalkTrace), Logs = logs, BubbleTicks = bub, Dropped = g.BfTalkDropped };
        }

        static readonly HashSet<string> EVENT_ORDERS = new HashSet<string> { "giu", "lay_lai", "day", "bi_de", "rut", "don", "cuoi_thang", "cuoi_thua", "cuoi_hoa", "danh_tuong", "giu_tuong", "phao" };

        [Test]
        public void HoKhiCoSuKien()
        {
            var f = Full(); var r = f.Rows;
            TestContext.WriteLine($"{r.Count} câu, bỏ {f.Dropped}; " + string.Join(", ", r.GroupBy(x => x.Kind + ":" + x.Key).OrderBy(x => x.Key).Select(x => x.Key + "=" + x.Count())));
            Assert.AreEqual(r.Count, f.Logs, "mỗi câu của kênh phải ra đúng một dòng nhật ký");
            // Thông báo và lời NPC chép từ server
            Assert.IsTrue(r.Any(x => x.Kind == "he" && x.Text == ChienTruongTalk.SYS_START), "thiếu câu khai chiến của server");
            Assert.IsTrue(r.Any(x => x.Kind == "npc" && x.Who == ChienTruongTalk.MARSHAL_TONG && x.Chan == ChienTruongTalk.CH_SIDE), "chủ soái phe Tống không nói lúc khai chiến");
            Assert.GreaterOrEqual(r.Count(x => x.Kind == "he" && x.Text.StartsWith("Điểm tích lũy công cộng", StringComparison.Ordinal)), (int)(ChienTruong.FIGHT / ChienTruongTalk.SCORE_EVERY), "thiếu thông báo điểm mỗi 3 phút");
            Assert.IsTrue(r.Any(x => x.Kind == "he" && x.Text == ChienTruongTalk.SYS_END), "thiếu câu hết trận");
            // Chỉ huy phe người chơi hô khai chiến trên kênh phe, rồi hô theo diễn biến
            Assert.IsTrue(r.Any(x => x.Kind == "lenh" && x.Key == "khai" && x.Cmd && x.Mine && x.Chan == ChienTruongTalk.CH_SIDE), "chỉ huy phe ta không hô khai chiến");
            var ev = r.Where(x => x.Kind == "lenh" && EVENT_ORDERS.Contains(x.Key)).Select(x => x.Key).Distinct().ToList();
            Assert.GreaterOrEqual(ev.Count, 2, "chỉ huy phe ta hô theo diễn biến quá ít: " + string.Join(", ", ev));
            Assert.IsTrue(r.Where(x => x.Kind == "lenh").All(x => x.Cmd && x.Mine && x.Chan == ChienTruongTalk.CH_SIDE), "lệnh chỉ huy phải là của chỉ huy phe ta, trên kênh phe");
            // Kênh phe của phe địch không lọt tới người chơi: chỉ huy địch chỉ hô to trên kênh chung
            Assert.IsFalse(r.Any(x => x.Bot && !x.Mine && x.Chan == ChienTruongTalk.CH_SIDE), "câu của phe địch lọt vào kênh phe");
            Assert.IsTrue(r.Where(x => x.Kind == "ho").All(x => x.Cmd && !x.Mine && x.Chan == ChienTruongTalk.CH_ALL), "hô to phải là chỉ huy phe địch trên kênh chung");
            // Cà khịa theo chuyện vừa xảy ra, hai phe cùng nói, có câu hết trận
            var kh = r.Where(x => x.Kind == "khia" && !x.Force).ToList();
            Assert.Greater(kh.Count, 0, "không có câu cà khịa nào");
            Assert.IsTrue(kh.Any(x => x.Mine) && kh.Any(x => !x.Mine), "chỉ một phe cà khịa");
            Assert.IsTrue(r.Any(x => x.Force && (x.Key == "ket_thang" || x.Key == "ket_hoa")), "hết trận không ai nói");
            Assert.Greater(f.BubbleTicks, 0, "câu nói không hiện bong bóng trên đầu người nói");
        }

        [Test]
        public void CoTranTanSuat()
        {
            var bot = Full().Rows.Where(x => x.Bot && !x.Force).ToList();
            Assert.Greater(bot.Count, 10);
            for (int i = 0; i < bot.Count; i++)
            {
                double t = bot[i].At; int n = bot.Count(x => x.At > t - 60 && x.At <= t);
                Assert.LessOrEqual(n, ChienTruongTalk.CAP_MIN, $"quá {ChienTruongTalk.CAP_MIN} câu trong 60 giây tới giây {t:0}");
                if (i > 0) Assert.GreaterOrEqual(t - bot[i - 1].At, ChienTruongTalk.GAP - 1e-6, $"hai câu cách nhau dưới {ChienTruongTalk.GAP} giây ở giây {t:0}");
                if (bot[i].Kind == "khia") Assert.LessOrEqual(bot.Count(x => x.Kind == "khia" && x.At > t - 60 && x.At <= t), ChienTruongTalk.KHIA_CAP, $"quá {ChienTruongTalk.KHIA_CAP} câu cà khịa trong 60 giây tới giây {t:0}");
            }
            // Lệnh của một chỉ huy: cùng loại cách nhau ít nhất ORDER_CD giây
            foreach (var grp in Full().Rows.Where(x => x.Kind == "lenh" || x.Kind == "ho").GroupBy(x => x.Kind + x.Key))
            {
                var ts = grp.Select(x => x.At).ToList();
                for (int i = 1; i < ts.Count; i++) Assert.GreaterOrEqual(ts[i] - ts[i - 1], ChienTruongTalk.ORDER_CD - 20, grp.Key + " lặp quá dày");
            }
        }

        [Test]
        public void KhongCoTuCam()
        {
            foreach (var x in Full().Rows) Assert.IsTrue(GiangHoTalk.Clean(x.Text), "câu chứa từ cấm: " + x.Text);
            // Mọi mẫu, mọi nhánh: chỉ dùng chỗ trống đã biết, sạch từ cấm, đủ ngắn cho điện thoại
            var pools = new List<(string name, string[] a)> { ("CALL", ChienTruongTalk.CALL) };
            foreach (var kv in ChienTruongTalk.ORDER) pools.Add(("ORDER." + kv.Key, kv.Value));
            foreach (var kv in ChienTruongTalk.SHOUT) pools.Add(("SHOUT." + kv.Key, kv.Value));
            foreach (var kv in ChienTruongTalk.KHIA) pools.Add(("KHIA." + kv.Key, kv.Value));
            var rng = new Rng(7);
            foreach (var (name, a) in pools)
                foreach (var tpl in a)
                    for (int k = 0; k < 12; k++)
                    {
                        var s = GiangHoTalk.Fill(GiangHoTalk.Expand(tpl, rng.Next), key => key == "ten" ? "Tiểu Bạch" : key == "n" ? "5" : key == "phe" ? "Tống" : key == "phe2" ? "Liêu" : null);
                        Assert.IsNotNull(s, $"{name}: mẫu có chỗ trống lạ: {tpl}");
                        Assert.IsTrue(GiangHoTalk.Clean(s), $"{name}: chứa từ cấm: {s}");
                        Assert.LessOrEqual(s.Length, 90, $"{name}: câu quá dài cho điện thoại: {s}");
                        foreach (var t in new[] { 1, 2, 3 }) Assert.IsTrue(GiangHoTalk.Clean(GiangHoTalk.Style(s, t, rng.Next)), $"{name}: kiểu gõ {t} ra từ cấm: {s}");
                    }
            // Đi kèm chửi thề viết tắt của giang hồ vẫn sạch
            foreach (var sw in GiangHoTalk.SWEAR_PRE) Assert.IsTrue(GiangHoTalk.Clean(sw + " thôn giữa"), sw);
        }

        /// <summary>Bật kênh (kể cả dồn câu gấp sáu lần) không làm lệch trận: cùng hạt giống thì cùng điểm, cùng chỗ đứng, cùng máu từng người</summary>
        [Test]
        public void KhongLechTran()
        {
            Game Run(bool talk)
            {
                var g = Ready(); if (talk) { g.BfTalkOn = true; g.BfTalkRate = 6; g.BfTalkTraceOn = true; }
                Assert.IsTrue(g.EnterBattle());
                for (int i = 0; i < (ChienTruong.READY + 300) / DT; i++) { g.Tick(DT); g.Events.Clear(); }
                return g;
            }
            var a = Run(false); var b = Run(true);
            Assert.AreEqual(0, a.BfTalkTrace.Count);
            Assert.AreEqual(a.Bf.PubMine, b.Bf.PubMine); Assert.AreEqual(a.Bf.PubTheirs, b.Bf.PubTheirs);
            Assert.AreEqual(a.Bf.Mine, b.Bf.Mine); Assert.AreEqual(a.Bf.Theirs, b.Bf.Theirs);
            Assert.Greater(a.Bf.Mine + a.Bf.Theirs, 0, "5 phút giao chiến mà chưa ai gục");
            Assert.AreEqual(a.Allies.Count, b.Allies.Count);
            for (int i = 0; i < a.Allies.Count; i++) { Assert.AreEqual(a.Allies[i].X, b.Allies[i].X); Assert.AreEqual(a.Allies[i].Y, b.Allies[i].Y); Assert.AreEqual(a.Allies[i].Hp, b.Allies[i].Hp); }
            var fa = a.Mobs.Where(m => m.Kind == "bf").ToList(); var fb = b.Mobs.Where(m => m.Kind == "bf").ToList();
            Assert.AreEqual(fa.Count, fb.Count);
            for (int i = 0; i < fa.Count; i++) { Assert.AreEqual(fa[i].X, fb[i].X); Assert.AreEqual(fa[i].Hp, fb[i].Hp); }
            // Dồn câu thì trần phải cắn: có câu bị bỏ, vẫn không quá trần
            var bot = b.BfTalkTrace.Where(x => x.Bot && !x.Force).ToList();
            TestContext.WriteLine($"dồn câu: {bot.Count} câu gửi, {b.BfTalkDropped} câu bỏ");
            Assert.Greater(b.BfTalkDropped, 0, "dồn câu mà trần không bỏ câu nào");
            foreach (var x in bot) Assert.LessOrEqual(bot.Count(y => y.At > x.At - 60 && y.At <= x.At), ChienTruongTalk.CAP_MIN);
        }

        [Test]
        public void TatKhiGiangHoTat()
        {
            var g = Ready(); g.BfTalkTraceOn = true;  // sim, test để giang hồ tắt: kênh tắt theo
            Assert.IsTrue(g.EnterBattle());
            int n = 0;
            for (int i = 0; i < (ChienTruong.READY + 40) / DT; i++) { g.Tick(DT); foreach (var e in g.Events) if (e is LogEvent l && Chan(l.Tone)) n++; g.Events.Clear(); }
            Assert.AreEqual(0, n); Assert.AreEqual(0, g.BfTalkTrace.Count);
            // Người chơi tắt chat (GhChatK = 0): bot im, thông báo của server vẫn có
            var h = Ready(); h.GhOn = true; h.GhChatK = 0; h.BfTalkTraceOn = true;
            Assert.IsTrue(h.EnterBattle());
            for (int i = 0; i < (ChienTruong.READY + 40) / DT; i++) { h.Tick(DT); h.Events.Clear(); }
            Assert.IsFalse(h.BfTalkTrace.Any(x => x.Bot), "tắt chat mà bot vẫn nói");
            Assert.IsTrue(h.BfTalkTrace.Any(x => x.Kind == "he"), "tắt chat thì thông báo của server vẫn phải có");
        }
    }
}
