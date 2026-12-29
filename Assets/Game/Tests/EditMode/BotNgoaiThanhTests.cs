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
    /// <summary>Auto gặp NPC đứng ngoài thành của các chuỗi JX2 (Bot/Bot.NgoaiThanh.cs, docs/thiet-ke/nhiem-vu-jx2.md mục 12)</summary>
    public class BotNgoaiThanhTests
    {
        const double DT = 0.05;
        bool jx2Was;
        [SetUp] public void Jx2() { jx2Was = World.JX2_ONLY; World.JX2_ONLY = true; }
        [TearDown] public void Restore() => World.JX2_ONLY = jx2Was;
        static readonly string[] PTY = { "b3", "p1", "p2", "p3", "p4", "p5", "p6", "p7", "p8", "p9", "p10", "p11", "p12", "p13", "p14", "p15" };

        /// <summary>Nhân vật auto làm nhiệm vụ, mọi việc JX2 ngoài các việc keep coi như đã xong; tắt sư môn, danh vọng ba phe, hằng ngày, đưa thư</summary>
        static Game Ready(int seed, ICollection<string> keep)
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, seed);
            c.Bot.SectJobs = false; c.Bot.DvJobs = false; c.Bot.DailyJobs = false; c.Bot.LetterJobs = false; c.Bot.SideQuests = true;
            foreach (var q in QuestsJx2.QUESTS) if (!keep.Contains(q.Id)) c.Qdone.Add(q.Id);
            return g;
        }
        /// <summary>Nhật ký gần nhất của lần chạy (in ra khi test hỏng)</summary>
        readonly List<string> logs = new List<string>(), skips = new List<string>();
        string Tail => string.Join("\n", logs.Skip(Math.Max(0, logs.Count - 40)));
        /// <summary>
        /// Danh vọng auto nhận từ truy nã quái trong lần chạy (chủ dự án chốt 29/12/2026: mỗi lệnh Economy.BOUNTY_FAME, lệnh lớn BOUNTY_BIG_FAME).
        /// Auto nhận truy nã quái lúc chưa có việc để làm, nên phần này không thuộc danh vọng của chuỗi
        /// </summary>
        double bountyFame;
        /// <summary>
        /// Chạy auto tới khi done đúng hay hết giờ; trả số lần "Bị kẹt". heal: hồi đầy sinh lực mỗi nhịp như các test auto khác (nhân vật nút thử
        /// không có đồ của sim, đánh bãi Kiếm Các Thục đạo hay chết; test này soi đường đi, nói chuyện, không soi sức đánh)
        /// </summary>
        int Run(Game g, LacKiem.Bot.Bot b, double hours, Func<bool> done, bool heal = false)
        {
            int stuck = 0;
            for (long i = 0; i < (long)(hours * 72000) && !done(); i++)
            {
                double nth = g.BountyNth(), done0 = g.C.Bounty.Done;
                g.Tick(DT); b.Tick(DT); if (heal && !g.Dead) g.Player.Hp = g.Player.St.HpMax;
                if (g.C.Bounty.Done > done0) bountyFame += Game.BountyBig(nth) ? Economy.BOUNTY_BIG_FAME : Economy.BOUNTY_FAME;
                if (i % 600 == 0) logs.Add(Js.Fixed(g.C.Clock / 60, 1) + "m [" + b.Status + " ở " + g.Map.Def.Name + "]");
                foreach (var e in g.Events)
                {
                    b.OnEvent(e); if (!(e is LogEvent l)) continue;
                    if (l.Text.StartsWith("Bị kẹt", StringComparison.Ordinal)) stuck++;
                    logs.Add(Js.Fixed(g.C.Clock / 60, 1) + "m " + l.Text); if (logs.Count > 400) logs.RemoveRange(0, 200);
                    if (l.Text.Contains("bỏ qua")) skips.Add(string.Join("\n", logs.Skip(Math.Max(0, logs.Count - 30))));
                }
                g.Events.Clear();
            }
            return stuck;
        }

        /// <summary>
        /// Cấp 60 (nút thử): mọi đường tới NPC ngoài thành đều vừa sức, auto đi hết chuỗi ids bằng lệnh công khai (thần hành tới map của NPC, đi
        /// bộ tới, nói chuyện, nộp, chọn, đánh, trả); mọi việc JX2 khác coi như đã xong. Trả giờ game đã chạy
        /// </summary>
        double DoChain(IList<string> ids, double fame)
        {
            // Dương Gia đánh nhanh nhất trong sim (như test tự làm việc sư môn): bước thu vật 20% ở Kiếm Các Thục đạo, Yến Tử động không quá giờ
            // kiên nhẫn của auto (SIDE_PATIENCE); Võ Đang nút thử đánh chậm, bị bỏ việc giữa chừng
            logs.Clear(); skips.Clear(); bountyFame = 0;
            var g = Ready(7, ids); var c = g.C; Assert.IsTrue(g.TestBoost("duonggia"));
            // Món kỹ năng sống (Thiêu tửu, Bánh Ngô, Hoàng Liên…) mua ở Ngự Các khóa bằng linh thạch khóa (sim có sẵn từ thưởng các việc trước)
            c.LsK = 300;
            var b = new LacKiem.Bot.Bot(g); b.Start(); double fame0 = c.Fame, t0 = c.Clock; string last = ids[ids.Count - 1];
            int stuck = Run(g, b, 10, () => c.Qdone.Contains(last), true);
            string now = "đang: " + b.Status + "; việc: " + string.Join(" ", c.Quests.Keys().Select(k => k + "@" + c.Quests[k].Step)) + "; bỏ: " + string.Join(" ", b.Skipped) + "\n" + string.Join("\n", skips) + "\n" + Tail;
            foreach (var id in ids) Assert.That(c.Qdone.Contains(id), id + " chưa xong (" + now + ")");
            Assert.That(ids.All(id => !b.Skipped.Contains(id)), "auto không được bỏ việc nào của chuỗi (" + now + ")");
            Assert.LessOrEqual(stuck, 1, "auto bị kẹt khi đi tới NPC ngoài thành");
            // fame âm: chuỗi có bước chọn, danh vọng theo nhánh đã chọn (Game.QuestFame)
            Assert.AreEqual(fame >= 0 ? fame : ids.Sum(id => g.QuestFame(Quests.QUEST[id])), c.Fame - fame0 - bountyFame, 1e-9, "đủ danh vọng của chuỗi");
            double h = (c.Clock - t0) / 3600; TestContext.WriteLine("chuỗi xong sau " + Js.Fixed(h, 2) + " giờ"); return h;
        }

        [Test]
        public void AutoLamHetChuoiPhamTrongYem()
        {
            // Từ thư b3 ở Triệu Diên Niên (Biện Kinh) tới p15: Nam Thành Đô, Đường Môn, Cái Bang, Thiếu Lâm, Lương Sơn Bạc, Kiếm Các Thục đạo
            DoChain(PTY, QuestsJx2PhamTrongYem.FAME_TOTAL);
        }

        [Test]
        public void AutoLamHetChuoiKiemMon()
        {
            // km1 ở Hạ Hầu Cầm (Dương Châu) tới km22: Thác Bạt Kỳ ở Kiếm Môn quan, Độc Si ở Đường Môn, Lạc Phách Sơn tặc ở Phục Ngưu sơn, Tử Hạc
            // Chân Nhân ở Võ Đang; thủ lĩnh cuối hiện ở cửa Long Hổ động 1 (map không có bãi của khuôn)
            DoChain(QuestsJx2KiemMon.QUESTS.Select(q => q.Id).ToList(), QuestsJx2KiemMon.QUESTS.Sum(q => q.Fame + q.Steps.Sum(s => s.Fame)));
        }

        [Test]
        public void AutoLamHetChuoiTrinhQuanChi()
        {
            // tqc1 tới tqc8 ở Trịnh Quán Chi, Cao Thăng Tuyền (Đại Lý): Bạch Doanh Doanh ở Ngũ Độc Giáo, Tộc trưởng Miêu Lĩnh ở Miêu Lĩnh (ngoài thành),
            // bước chọn chân núi hay trên núi ở Vũ Lăng sơn (auto chọn lựa chọn đầu khi chưa có phe)
            var ids = QuestsJx2TrinhQuanChi.QUESTS.Select(q => q.Id).ToList();
            DoChain(ids, -1);
        }

        [Test]
        public void AutoChoDuSucMoiDiNgangBaiCao()
        {
            // p6 (cấp 22) phải tới Trần Phi Dương ở Kiếm Các Thục đạo, đường từ điểm vào đi ngang bãi Kiếm Cuồng cấp 38: cấp 22 thì auto để sau
            // (không nhận, không bỏ), luyện công như thường; đủ sức (cấp 40) thì nhận và đi tới
            var keep = new[] { "p6" }; var g = Ready(7, keep); var c = g.C; Assert.IsTrue(g.TestBoost("vodang"));
            c.Lvl = 22; c.Xp = 0; g.Refresh();
            var b = new LacKiem.Bot.Bot(g); b.Start();
            Run(g, b, 0.3, () => c.Quests.Has("p6"));
            Assert.IsFalse(c.Quests.Has("p6"), "cấp 22 chưa đi ngang bãi cấp 38 tới Trần Phi Dương (đang: " + b.Status + ")");
            Assert.IsFalse(b.Skipped.Contains("p6"), "chưa đủ sức thì để sau, không bỏ việc");
            c.Lvl = 40; g.Refresh();
            Run(g, b, 1.5, () => c.Qdone.Contains("p6") || (c.Quests.Has("p6") && c.Quests["p6"].Step >= 1));
            Assert.That(c.Qdone.Contains("p6") || (c.Quests.Has("p6") && c.Quests["p6"].Step >= 1), "cấp 40 phải nhận p6 rồi gặp Trần Phi Dương (đang: " + b.Status + "; bỏ: " + string.Join(" ", b.Skipped) + ")\n" + Tail);
        }
    }
}
