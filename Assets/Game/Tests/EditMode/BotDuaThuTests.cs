// Auto đưa thư hằng ngày cho Dã Tẩu (Bot/Bot.DuaThu.cs, công tắc BotCfg.LetterJobs; Data/DuaThu.cs, Sim/Game.DuaThu.cs;
// docs/thiet-ke/nhiem-vu-jx2.md mục 3)
using System;
using System.Collections.Generic;
using System.Linq;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Save;
using LacKiem.Sim;
using Newtonsoft.Json.Linq;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class BotDuaThuTests
    {
        const double DT = 0.05;
        bool jx2Was;
        // NUnit dùng một đối tượng cho cả lớp test: đặt lại bộ đếm, nhật ký trước mỗi test
        [SetUp] public void Jx2() { jx2Was = World.JX2_ONLY; World.JX2_ONLY = true; cross = stuck = npcEv = 0; logs.Clear(); }
        [TearDown] public void Restore() => World.JX2_ONLY = jx2Was;

        /// <summary>
        /// Nhân vật cấp 20, open là đã trả tt7 (mở đưa thư). sim: auto làm việc như sim (AutoQuest), mọi việc JX2 coi như đã xong, tắt cốt
        /// truyện, sư môn, danh vọng, hằng ngày để chỉ còn đưa thư, truy nã, luyện công; không sim thì auto chỉ đánh và nhặt như trong game
        /// </summary>
        static Game NewGame(bool sim, bool open = true, int seed = 3)
        {
            var bot = BotConfig.DefaultBot();
            var c = sim ? Chars.SimChar("Thử", bot) : Chars.NewChar("Thử", new NewLook { Species = "cao" }, bot, Economy.SIM_EPOCH);
            var g = new Game(c, seed); c.Lvl = 20; g.Refresh();
            Assert.IsTrue(c.Bot.LetterJobs, "nhân vật mới phải bật đưa thư");
            if (sim) { c.Bot.SideQuests = false; c.Bot.SectJobs = false; c.Bot.DvJobs = false; c.Bot.DailyJobs = false; foreach (var q in QuestsJx2.QUESTS) c.Qdone.Add(q.Id); }
            else c.Qdone.Add(DuaThu.AFTER);
            if (!open) c.Qdone.RemoveAll(id => id == DuaThu.AFTER);
            Assert.AreEqual(open, g.DuaThuOpen());
            return g;
        }
        static void Stand(Game g, string id)
        {
            var n = World.Npc(id); Assert.IsNotNull(n, id);
            if (g.Map.Def.Id != n.Map) g.Enter(n.Map, new Pt(n.X, n.Y));
            g.Player.X = g.Player.Px = n.X; g.Player.Y = g.Player.Py = n.Y + 1; g.Player.Path.Clear(); g.Events.Clear();
            Assert.IsTrue(g.NearNpc(id), "đứng cạnh " + id);
        }

        /// <summary>Nhật ký gần nhất của lần chạy (in ra khi test hỏng)</summary>
        readonly List<string> logs = new List<string>();
        string Tail => string.Join("\n", logs.Skip(Math.Max(0, logs.Count - 40)));
        /// <summary>Số lá đã nhận mà người nhận ở thành khác thành của Dã Tẩu, số lần "Bị kẹt", số lần game mở bảng nói chuyện (NpcEvent)</summary>
        int cross, stuck, npcEv;

        /// <summary>Chạy game và auto tới khi done đúng hay hết giờ (giờ game); hồi đầy sinh lực mỗi nhịp, test soi đường đi, nói chuyện</summary>
        void Run(Game g, LacKiem.Bot.Bot b, double hours, Func<bool> done)
        {
            string held = g.DuaThuTo();
            for (long i = 0; i < (long)(hours * 72000) && !done(); i++)
            {
                g.Tick(DT); b.Tick(DT); if (!g.Dead) g.Player.Hp = g.Player.St.HpMax;
                if (i % 600 == 0) logs.Add(Js.Fixed(g.C.Clock / 60, 1) + "m [" + b.Status + " ở " + g.Map.Def.Name + "]");
                foreach (var e in g.Events)
                {
                    b.OnEvent(e); if (e is NpcEvent) npcEv++;
                    if (!(e is LogEvent l)) continue;
                    if (l.Text.StartsWith("Bị kẹt", StringComparison.Ordinal)) stuck++;
                    logs.Add(Js.Fixed(g.C.Clock / 60, 1) + "m " + l.Text); if (logs.Count > 400) logs.RemoveRange(0, 200);
                }
                g.Events.Clear();
                // Vừa nhận lá mới (đứng ở thành của Dã Tẩu): người nhận ở thành khác thì đếm
                var to = g.DuaThuTo(); if (to != null && to != held && World.Npc(to).Map != g.Map.Def.Id) cross++;
                held = to;
            }
        }

        /// <summary>Auto làm việc (sim): rảnh tay thì nhận, giao đủ 20 lá trong ngày, có lá gửi sang thành khác, không kẹt; qua ngày thì làm tiếp</summary>
        [Test]
        public void SimDuaDuThuMoiNgay()
        {
            var g = NewGame(true); var c = g.C; var b = new LacKiem.Bot.Bot(g); b.Start();
            double t0 = c.Clock;
            Run(g, b, 2, () => g.DuaThuDone() >= DuaThu.PER_DAY);
            Assert.AreEqual(DuaThu.PER_DAY, g.DuaThuDone(), "auto chưa đưa đủ thư (đang: " + b.Status + ")\n" + Tail);
            Assert.IsNull(g.DuaThuTo(), "đưa đủ rồi mà còn cầm thư");
            Assert.AreEqual(1, g.GoodsHave(DuaThu.CHEST, true), "lá thứ 20 được Rương đưa thư");
            Assert.Greater(cross, 0, "phải có lá gửi người ở thành khác\n" + Tail);
            Assert.AreEqual(0, stuck, "auto bị kẹt\n" + Tail);
            double min = (c.Clock - t0) / 60; TestContext.WriteLine("20 lá mất " + Js.Fixed(min, 1) + " phút game, " + cross + " lá sang thành khác");
            Assert.Less(min, 60, "đưa 20 lá quá lâu\n" + Tail);
            // Đủ lá thì thôi, không đứng chờ ở Dã Tẩu: chạy thêm một lúc không nhận lá nào
            Run(g, b, 0.1, () => false);
            Assert.AreEqual(DuaThu.PER_DAY, g.DuaThuDone()); Assert.IsNull(g.DuaThuTo(), "đủ lá trong ngày mà vẫn nhận thư");
            // Qua ngày (GMT+7) thì đưa tiếp
            c.Epoch += 86400e3; Assert.AreEqual(0, g.DuaThuDone());
            Run(g, b, 2, () => g.DuaThuDone() >= DuaThu.PER_DAY);
            Assert.AreEqual(DuaThu.PER_DAY, g.DuaThuDone(), "qua ngày mà auto chưa đưa đủ thư (đang: " + b.Status + ")\n" + Tail);
        }

        /// <summary>
        /// Chế độ chỉ đánh và nhặt (game): đang đánh ở bãi thì rời đi đưa đủ 20 lá rồi quay lại đúng map đó; đi tới NPC không qua GoNpc nên
        /// game không mở bảng nói chuyện
        /// </summary>
        [Test]
        public void GameRoiBaiDuaThuRoiQuayLai()
        {
            var g = NewGame(false); var c = g.C; Assert.IsFalse(c.Bot.AutoQuest);
            // Bãi vừa sức nhân vật cấp 20: mọi bãi của map từ cấp 10 tới 22
            var wild = World.MAPS.Find(m => m.Town != true && m.Camps != null && m.Camps.Count > 0 && g.CanTravel(m.Id) && m.Camps.All(x => x.Lvl >= 10 && x.Lvl <= 22));
            Assert.IsNotNull(wild, "không có map ngoài vừa sức cấp 20");
            g.Enter(wild.Id); g.Events.Clear(); var b = new LacKiem.Bot.Bot(g); b.Start();
            Run(g, b, 2, () => g.DuaThuDone() >= DuaThu.PER_DAY && g.Map.Def.Id == wild.Id && g.Channel == null);
            Assert.AreEqual(DuaThu.PER_DAY, g.DuaThuDone(), "auto chưa đưa đủ thư (đang: " + b.Status + ")\n" + Tail);
            Assert.AreEqual(wild.Id, g.Map.Def.Id, "đưa xong phải quay lại bãi cũ\n" + Tail);
            Assert.Greater(cross, 0, "phải có lá gửi người ở thành khác\n" + Tail);
            Assert.AreEqual(0, stuck, "auto bị kẹt\n" + Tail);
            Assert.AreEqual(0, npcEv, "auto đưa thư không được mở bảng nói chuyện\n" + Tail);
            // Về bãi rồi thì đánh quái như cũ, không đi đưa thư nữa
            Run(g, b, 0.1, () => false);
            Assert.AreEqual(wild.Id, g.Map.Def.Id, "đủ lá rồi mà auto vẫn rời bãi\n" + Tail); Assert.IsNull(g.DuaThuTo());
        }

        /// <summary>Đang cầm thư gửi người ở thành khác: auto thần hành sang thành đó giao trước, cả trong game lẫn sim</summary>
        [Test]
        public void CamThuSangThanhKhacVanGiao([Values(false, true)] bool sim)
        {
            var g = NewGame(sim, seed: 11); string da = DuaThu.GIVERS[0];
            // Nhận tay tới khi gặp lá gửi sang thành khác (lá cùng thành thì giao tay luôn)
            for (int k = 0; k < 40; k++)
            {
                Stand(g, da); Assert.IsTrue(g.DuaThuTake(da), "nhận thư lần " + (k + 1));
                var to0 = g.DuaThuTo(); if (World.Npc(to0).Map != World.Npc(da).Map) break;
                Stand(g, to0); Assert.IsNotEmpty(g.Talk(to0));
            }
            string to = g.DuaThuTo(); var tn = World.Npc(to); Assert.AreNotEqual(World.Npc(da).Map, tn.Map, "chưa gặp lá gửi sang thành khác");
            double n0 = g.DuaThuDone(); Stand(g, da);
            var b = new LacKiem.Bot.Bot(g); b.Start();
            bool seen = false;
            Run(g, b, 0.5, () => { if (b.Status.StartsWith("Đưa thư: gửi " + tn.Name, StringComparison.Ordinal)) seen = true; return g.DuaThuDone() > n0; });
            Assert.AreEqual(n0 + 1, g.DuaThuDone(), "auto chưa giao lá đang cầm (đang: " + b.Status + ")\n" + Tail);
            Assert.IsTrue(seen, "nhãn đích phải là \"Đưa thư: gửi " + tn.Name + " (n/20)\"\n" + Tail);
        }

        /// <summary>Mỗi lá giao xong được 1 Túi Quà Võ Lâm (chủ dự án chốt 30/12/2026)</summary>
        [Test]
        public void MoiLaMotTuiQua()
        {
            var g = NewGame(false); string da = DuaThu.GIVERS[0];
            for (int k = 1; k <= 3; k++)
            {
                Stand(g, da); Assert.IsTrue(g.DuaThuTake(da), "nhận thư lần " + k);
                double tq0 = g.TqHave(); var to = g.DuaThuTo(); Stand(g, to); Assert.IsNotEmpty(g.Talk(to));
                Assert.AreEqual(tq0 + 1, g.TqHave(), "lá thứ " + k);
            }
        }

        /// <summary>Tắt công tắc, hay chưa mở việc đưa thư (chưa trả tt7): auto không nhận thư, cả trong game lẫn sim</summary>
        [Test]
        public void TatCongTacHayChuaMoThiKhongLam([Values(false, true)] bool sim, [Values(false, true)] bool open)
        {
            var g = NewGame(sim, open); g.C.Bot.LetterJobs = !open; // mở mà tắt công tắc, hay bật công tắc mà chưa mở
            Stand(g, DuaThu.GIVERS[0]); var b = new LacKiem.Bot.Bot(g); b.Start();
            Run(g, b, 0.25, () => g.DuaThuTo() != null || g.DuaThuDone() > 0);
            Assert.IsNull(g.DuaThuTo(), "auto không được nhận thư\n" + Tail); Assert.AreEqual(0, g.DuaThuDone());
        }

        /// <summary>Save cũ chưa có trường letterJobs: mặc định bật, không cần tăng SAVE_V</summary>
        [Test]
        public void SaveCuMacDinhBat()
        {
            var c = Chars.NewChar("Thử", new NewLook { Species = "cao" }, BotConfig.DefaultBot(), Economy.SIM_EPOCH);
            var js = SaveFile.Serialize(c); StringAssert.Contains("\"letterJobs\":true", js);
            var old = JObject.Parse(js); ((JObject)old["bot"]).Remove("letterJobs");
            var c2 = SaveFile.Parse(old.ToString(Newtonsoft.Json.Formatting.None), Economy.SIM_EPOCH); Assert.IsNotNull(c2);
            Assert.IsTrue(c2.Bot.LetterJobs, "save cũ thiếu công tắc thì mặc định bật");
            c.Bot.LetterJobs = false; var c3 = SaveFile.Parse(SaveFile.Serialize(c), Economy.SIM_EPOCH); Assert.IsFalse(c3.Bot.LetterJobs, "tắt rồi thì giữ tắt");
        }
    }
}
