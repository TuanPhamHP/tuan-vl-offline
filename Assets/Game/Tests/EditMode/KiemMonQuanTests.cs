using System;
using System.Linq;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    /// <summary>
    /// Chuỗi Kiếm Môn quan của Công Tôn Thư (Data/QuestsJx2KiemMon.cs, docs/thiet-ke/nhiem-vu-jx2.md mục 8): dữ liệu theo server (kinh nghiệm,
    /// danh vọng từng lần trả), đi hết chuỗi bằng lệnh công khai, NPC đứng ô đi tới được, bước hạ quái và thủ lĩnh, auto chờ đủ sức rồi nhận chuỗi
    /// </summary>
    public class KiemMonQuanTests
    {
        const double DT = 0.05;
        [SetUp] public void Jx2() => World.JX2_ONLY = true;
        [TearDown] public void Legacy() => World.JX2_ONLY = false;

        /// <summary>Danh vọng server từng lần trả (Reputation_Award_List × 4 của task_award.lua), theo thứ tự km1 … km22</summary>
        static readonly double[] FAME = { 12, 20, 4, 28, 4, 4, 28, 4, 4, 4, 4, 4, 4, 4, 4, 20, 4, 8, 8, 60, 8, 32 };
        /// <summary>Kinh nghiệm server từng lần trả: Exp_Award_List × 2 cộng world_task_exp.ini [bianjing_kouzhun_xiangyang]</summary>
        static readonly double[] XP = { 23138, 25299, 30859, 43033, 26029, 26029, 42170, 26029, 26029, 26029, 26029, 36002, 36002, 36002, 36002, 43592, 30614, 40221, 40221, 103559, 46973, 73928 };

        static Game NewGame(double lvl)
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot());
            var g = new Game(c, 1); Assert.IsTrue(g.TestBoost("vodang")); c.Lvl = lvl; c.Xp = 0; g.Refresh(); return g;
        }
        static void Stand(Game g, string id)
        {
            var n = World.Npc(id); Assert.IsNotNull(n, id);
            if (g.Map.Def.Id != n.Map) g.Enter(n.Map, new Pt(n.X, n.Y));
            g.Player.X = g.Player.Px = n.X; g.Player.Y = g.Player.Py = n.Y + 1; g.Player.Path.Clear(); g.Events.Clear();
            Assert.IsTrue(g.NearNpc(id), "đứng cạnh " + id);
        }
        static void Step(Game g, int n = 1) { for (int i = 0; i < n; i++) { g.Tick(DT); g.Events.Clear(); if (!g.Dead) g.Player.Hp = g.Player.St.HpMax; } }

        [Test]
        public void DuLieuTheoServer()
        {
            var qs = QuestsJx2KiemMon.QUESTS;
            Assert.AreEqual(22, qs.Count); Assert.AreEqual(272, FAME.Sum(), "cả chuỗi 272 danh vọng"); Assert.AreEqual(843789, XP.Sum());
            string prev = QuestsJx2KiemMon.AFTER; double lv = Quests.QUEST[prev].Lvl;
            for (int i = 0; i < qs.Count; i++)
            {
                var q = qs[i]; string id = "km" + (i + 1);
                Assert.AreEqual(id, q.Id); Assert.AreSame(q, Quests.QUEST[id]); CollectionAssert.Contains(Quests.QUESTS, q);
                Assert.AreEqual(prev, q.After, id + ": nối sau việc trước"); prev = id;
                Assert.AreEqual("arc", q.Line); Assert.AreEqual(QuestsJx2KiemMon.ARC, q.Arc);
                Assert.That(q.Lvl, Is.GreaterThanOrEqualTo(lv), id + ": cấp không lùi"); lv = q.Lvl;
                Assert.AreEqual(FAME[i], q.FameFix, id + ": danh vọng server"); Assert.AreEqual(FAME[i], q.Fame, id + ": không bị lượt chia đổi số");
                Assert.IsTrue(Points.FixedFame(q), id + ": danh vọng cố định");
                Assert.AreEqual(XP[i], q.Xp, id + ": kinh nghiệm server"); Assert.AreEqual(0, q.Gold, id + ": server không cho tiền");
                Assert.IsTrue(World.QuestOpen(q), id + ": mở ở thế giới JX2");
                Assert.IsNotNull(World.Npc(q.Giver), id + " người giao"); Assert.IsNotNull(World.Npc(Quests.ToOf(q)), id + " người nhận trả");
                foreach (var s in q.Steps)
                {
                    if (s.Kind == "talk" || s.Kind == "give") { Assert.IsNotNull(World.Npc(s.Npc), id + " gặp " + s.Npc); }
                    if (s.Kind == "give")
                    {
                        CollectionAssert.Contains(Shops.NGU_CAC_QUEST, s.Item, id + ": món kỹ năng sống bán ở Ngự Các khóa");
                        Assert.IsNotNull(ItemLooks.Goods(s.Item), s.Item); StringAssert.StartsWith("jx2goods:62", ItemLooks.Goods(s.Item).Art);
                    }
                    if (s.Kind == "talk" || s.Kind == "give") continue;
                    Assert.IsTrue(World.MAP.Has(s.Map) && World.Open(s.Map), id + " map " + s.Map);
                    var m = World.MAP[s.Map];
                    if (s.Kind == "kill" || s.Kind == "collect") Assert.IsTrue(m.Camps.Exists(x => x.Mob == s.Mob), id + " bãi " + s.Mob + " ở " + s.Map);
                    if (s.Kind == "elite") Assert.IsNotNull(World.MOBS[s.Mob], id + " khuôn thủ lĩnh");
                    if (s.Kind == "interact") Assert.IsTrue(m.Camps.Exists(x => x.Mob == s.Near), id + " chỗ đặt vật quanh bãi " + s.Near);
                }
            }
            // 23 việc JX2 đã có giữ số danh vọng chia như trước (cộng 450)
            var old = QuestsJx2.QUESTS.Where(q => !Points.FixedFame(q)).ToList();
            Assert.AreEqual(23, old.Count); Assert.AreEqual(450, old.Sum(q => q.Fame), "23 việc cũ");
            CollectionAssert.IsSubsetOf(qs, QuestsJx2.QUESTS, "nối vào cuối QuestsJx2.QUESTS");
            // Thủ lĩnh cuối ở Long Hổ động 1: khuôn không có bãi trên map nên hiện theo cấp nhân vật (bãi Lưu Khấu cấp 59)
            var last = Quests.QUEST[QuestsJx2KiemMon.LAST].Steps[0]; Assert.AreEqual("jx322", last.Map);
            Assert.IsFalse(World.MAP["jx322"].Camps.Exists(x => x.Mob == last.Mob));
        }

        [Test]
        public void NpcDungODiToiDuoc()
        {
            var g = NewGame(60);
            foreach (var n in QuestsJx2KiemMon.NPCS)
            {
                Assert.AreSame(n, World.Npc(n.Id), n.Id); Assert.IsTrue(QuestsJx2.IsNpc(n.Id), n.Id + ": không nhận thư sư môn");
                StringAssert.StartsWith("jx2:", n.Look.Model);
                var jx = Jx2Maps.ALL[n.Map]; var blk = jx.Block();
                Assert.AreEqual(0, blk[(int)n.Y * jx.N + (int)n.X], n.Id + " đứng trên ô chặn");
                Assert.AreEqual(1, World.NpcsOf(n.Map).Count(o => (int)o.X == (int)n.X && (int)o.Y == (int)n.Y), n.Id + " chung ô");
                g.Enter(n.Map); g.Events.Clear();
                Assert.That(PathFind.FindPath(g.Map, g.Map.Entry, new Pt(n.X, n.Y)).Count, Is.GreaterThan(0), n.Id + ": đi tới được từ cửa map");
                Stand(g, n.Id);
            }
            Assert.AreEqual(Jx2Npcs.KM_CONGTONTHU, World.Npc(QuestsJx2KiemMon.CTT).Look.Model); StringAssert.Contains("passby_010_010_010c", Jx2Npcs.KM_CONGTONTHU);
            // Tổng binh Tương Dương (襄阳郡守) là NPC có sẵn của bảng tìm đường
            Assert.AreEqual("Tổng binh", World.Npc("jx350_26").Name);
        }

        [Test]
        public void DiHetChuoiBangLenhCongKhai()
        {
            // Cấp 45, 0 kinh nghiệm: cả chuỗi (843.789) chưa đủ lên cấp, nên đếm được kinh nghiệm từng lần trả
            var g = NewGame(45); var c = g.C; c.Qdone.Add(QuestsJx2KiemMon.AFTER); g.Refresh();
            Assert.That(World.XpNeed(45), Is.GreaterThan(XP.Sum()));
            double fame0 = c.Fame;
            for (int i = 0; i < QuestsJx2KiemMon.QUESTS.Count; i++)
            {
                var q = QuestsJx2KiemMon.QUESTS[i]; string id = q.Id;
                Stand(g, q.Giver); Assert.IsTrue(g.CanAccept(id), id + " nhận được"); Assert.AreEqual("!", g.NpcMark(q.Giver), id + ": người giao có dấu !");
                Assert.IsTrue(g.AcceptQuest(id), id);
                for (int k = 0; k < q.Steps.Count; k++)
                {
                    var s = q.Steps[k]; Assert.AreSame(s, g.Qstep(id), id + " bước " + k);
                    if (s.Kind == "give")
                    {
                        Stand(g, s.Npc); Assert.AreEqual("?", g.NpcMark(s.Npc)); StringAssert.Contains("Còn thiếu", g.Talk(s.Npc), "thiếu món thì nhắc");
                        c.LsK += s.Need; Assert.IsTrue(g.BuyGoods(Shops.NGU_CAC_KHOA, s.Item, s.Need), "mua " + s.Item + " ở Ngự Các khóa");
                        g.Talk(s.Npc); Assert.AreEqual(0, g.GoodsHave(s.Item, true) + g.GoodsHave(s.Item, false), s.Item + " đã nộp");
                    }
                    else if (s.Kind == "talk") { Stand(g, s.Npc); Assert.IsTrue(g.TalkWaiting(s.Npc)); g.Talk(s.Npc); }
                    // Bước đánh quái, thu vật, điều tra, thủ lĩnh có test riêng: coi như xong
                    else { c.Quests[id].Step = k + 1; c.Quests[id].N = 0; }
                }
                Assert.IsTrue(g.QuestReady(id), id + " xong mọi bước");
                Stand(g, Quests.ToOf(q)); Assert.AreEqual("?", g.NpcMark(Quests.ToOf(q)));
                double f0 = c.Fame, x0 = c.Xp, m0 = c.Money, l0 = c.Lvl;
                Assert.IsTrue(g.TurnIn(id), "trả " + id); Assert.IsTrue(g.IsDone(id));
                Assert.AreEqual(FAME[i], c.Fame - f0, id + ": danh vọng"); Assert.AreEqual(l0, c.Lvl); Assert.AreEqual(XP[i], c.Xp - x0, id + ": kinh nghiệm");
                Assert.AreEqual(m0, c.Money, id + ": không có tiền");
            }
            Assert.AreEqual(272, c.Fame - fame0, "cả chuỗi");
            Assert.IsFalse(g.Available().Exists(q => q.Arc == QuestsJx2KiemMon.ARC), "hết việc của chuỗi");
        }

        [Test]
        public void HaQuaiDieuTraVaThuLinh()
        {
            var g = NewGame(60); var c = g.C;
            // Hạ quái: Tống đao binh ở Kiếm Môn quan đếm cho bước đầu của km2
            foreach (var id in new[] { "k9", "km1" }) c.Qdone.Add(id);
            Stand(g, QuestsJx2KiemMon.TBK); Assert.IsTrue(g.AcceptQuest("km2"));
            var mob = g.Mobs.Where(m => m.Def.Id == "jxm_116" && m.Hp > 0).OrderBy(m => Math.Abs(m.X - g.Player.X) + Math.Abs(m.Y - g.Player.Y)).FirstOrDefault();
            Assert.IsNotNull(mob, "có Tống đao binh ở Kiếm Môn quan");
            g.Player.X = g.Player.Px = mob.X + 1; g.Player.Y = g.Player.Py = mob.Y; g.Player.Path.Clear(); mob.Hp = 1; g.Attack(mob.Id);
            for (int i = 0; i < 400 && c.Quests["km2"].N < 1; i++) Step(g);
            Assert.AreEqual(1, c.Quests["km2"].N, "hạ một Tống đao binh");

            // Điều tra: năm Rương độc dược ở Kiếm Các Thục đạo (km11)
            c.Quests.Delete("km2"); foreach (var id in new[] { "km2", "km3", "km4", "km5", "km6", "km7", "km8", "km9", "km10" }) c.Qdone.Add(id);
            Stand(g, QuestsJx2KiemMon.CTT); Assert.IsTrue(g.AcceptQuest("km11"));
            g.Enter("jx309"); g.Events.Clear(); Assert.AreEqual(5, g.Qobjs.Count(x => x.Quest == "km11"));
            for (int k = 0; k < 5; k++)
            {
                var o = g.Qobjs.Find(x => x.Quest == "km11"); Assert.IsNotNull(o, "còn rương");
                g.Player.X = g.Player.Px = o.X; g.Player.Y = g.Player.Py = o.Y; g.Player.Path.Clear(); Step(g, 30);
            }
            Assert.IsTrue(g.QuestReady("km11"), "phá đủ 5 rương");

            // Thủ lĩnh ở Long Hổ động 1: hiện ở cửa động theo cấp nhân vật (không theo bãi Lưu Khấu cấp 59), hạ là xong bước
            c.Quests.Delete("km11"); for (int i = 11; i <= 21; i++) c.Qdone.Add("km" + i);
            Stand(g, QuestsJx2KiemMon.LPST); Assert.IsTrue(g.AcceptQuest("km22"));
            g.Enter("jx322"); g.Events.Clear(); var ob = g.Qobjs.Find(x => x.Quest == "km22"); Assert.IsNotNull(ob, "chỗ thủ lĩnh");
            Assert.That(Math.Sqrt((ob.X - g.Map.Entry.X) * (ob.X - g.Map.Entry.X) + (ob.Y - g.Map.Entry.Y) * (ob.Y - g.Map.Entry.Y)), Is.LessThan(8), "ở cửa động");
            g.Player.X = g.Player.Px = ob.X + 1; g.Player.Y = g.Player.Py = ob.Y; g.Player.Path.Clear(); Step(g, 2);
            var chief = g.Mobs.Find(m => m.Id == ob.Mob && m.Hp > 0); Assert.IsNotNull(chief, "thủ lĩnh hiện ra");
            Assert.AreEqual("Đầu lĩnh Sơn tặc", chief.Name); Assert.AreEqual(c.Lvl + 2, chief.Lvl, "theo cấp nhân vật");
            chief.Hp = 1; g.Attack(chief.Id); for (int i = 0; i < 400 && !g.QuestReady("km22"); i++) Step(g);
            Assert.IsTrue(g.QuestReady("km22"), "hạ Đầu lĩnh Sơn tặc là xong");
        }

        /// <summary>
        /// Auto gặp NPC đứng ngoài thành (Bot/Bot.NgoaiThanh.cs, nhiem-vu-jx2.md mục 12): km1 trả ở Thác Bạt Kỳ (Kiếm Môn quan), đường từ cửa map đi
        /// ngang tầm bãi Đao Khách cấp 39, nên cấp 30 auto để sau (không nhận, không bỏ việc); cấp 50 thì nhận rồi thần hành tới đưa thư
        /// </summary>
        [Test]
        public void AutoChoDuSucRoiNhanChuoi()
        {
            var g = NewGame(30); var c = g.C; c.Bot.SectJobs = false; c.Bot.DvJobs = false; c.Bot.DailyJobs = false;
            foreach (var q in QuestsJx2.QUESTS) if (!q.Id.StartsWith("km", StringComparison.Ordinal)) c.Qdone.Add(q.Id);
            Stand(g, Quests.QUEST[QuestsJx2KiemMon.FIRST].Giver); Assert.IsTrue(g.CanAccept(QuestsJx2KiemMon.FIRST));
            var b = new LacKiem.Bot.Bot(g); b.Start();
            void Run(int ticks, Func<bool> done) { for (int i = 0; i < ticks && !done(); i++) { g.Tick(DT); b.Tick(DT); foreach (var e in g.Events) b.OnEvent(e); g.Events.Clear(); if (!g.Dead) g.Player.Hp = g.Player.St.HpMax; } }
            Run(20 * 60 * 3, () => c.Quests.Has(QuestsJx2KiemMon.FIRST));
            Assert.IsFalse(c.Quests.Has(QuestsJx2KiemMon.FIRST) || g.IsDone(QuestsJx2KiemMon.FIRST), "cấp 30 chưa nhận km1 (đang: " + b.Status + ")");
            Assert.IsFalse(b.Skipped.Contains(QuestsJx2KiemMon.FIRST), "chưa đủ sức thì để sau, không bỏ việc");
            c.Lvl = 50; g.Refresh();
            Run(20 * 60 * 30, () => g.IsDone(QuestsJx2KiemMon.FIRST));
            Assert.IsTrue(g.IsDone(QuestsJx2KiemMon.FIRST), "cấp 50 auto nhận km1 rồi đưa thư tới Thác Bạt Kỳ (đang: " + b.Status + "; bỏ: " + string.Join(" ", b.Skipped) + ")");
        }
    }
}
