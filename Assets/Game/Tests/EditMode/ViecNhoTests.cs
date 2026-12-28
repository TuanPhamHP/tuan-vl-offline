using System.Linq;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    /// <summary>
    /// Mười sáu việc thế giới nhỏ (Data/QuestsJx2ViecNho.cs, docs/thiet-ke/nhiem-vu-quan-hung-viec-nho.md mục 2): danh vọng đúng cột ReputeNum của
    /// settings/task/task_award.txt (cộng 155), NPC đứng ô đi tới được, đi hết 16 việc bằng lệnh công khai
    /// </summary>
    public class ViecNhoTests
    {
        [SetUp] public void Jx2() => World.JX2_ONLY = true;
        [TearDown] public void Legacy() => World.JX2_ONLY = false;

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

        /// <summary>Danh vọng từng việc theo cột ReputeNum của task_award.txt</summary>
        static readonly double[] FAME = { 20, 10, 15, 20, 5, 5, 5, 5, 5, 5, 10, 10, 10, 10, 10, 10 };

        [Test]
        public void DuLieuTheoServer()
        {
            var ids = QuestsJx2ViecNho.IDS;
            Assert.AreEqual(16, ids.Length); Assert.AreEqual(16, QuestsJx2ViecNho.QUESTS.Count);
            double sum = 0;
            for (int i = 0; i < ids.Length; i++)
            {
                var q = Quests.QUEST[ids[i]]; Assert.IsNotNull(q, ids[i]); Assert.AreSame(QuestsJx2ViecNho.QUESTS[i], q, ids[i] + ": đúng thứ tự");
                Assert.AreEqual(FAME[i], q.FameFix, q.Id + ": danh vọng như task_award.txt"); Assert.AreEqual(FAME[i], q.Fame, q.Id); sum += q.Fame;
                Assert.IsTrue(World.QuestOpen(q), q.Id + " mở ở thế giới JX2"); Assert.IsNotNull(World.Npc(q.Giver), q.Id + " người giao"); Assert.IsNotNull(World.Npc(Quests.ToOf(q)), q.Id + " người trả");
                if (q.After != null) Assert.That(q.Lvl, Is.GreaterThanOrEqualTo(Quests.QUEST[q.After].Lvl), q.Id + ": cấp không lùi");
                foreach (var s in q.Steps)
                {
                    if (s.Kind == "talk" || s.Kind == "give")
                    {
                        Assert.IsNotNull(World.Npc(s.Npc), q.Id + " gặp " + s.Npc);
                        if (s.Kind == "give") { CollectionAssert.Contains(Shops.NGU_CAC_QUEST, s.Item); Assert.IsNotNull(ItemLooks.Goods(s.Item), s.Item + " có tên, tranh"); }
                        continue;
                    }
                    var m = World.MAP[s.Map]; Assert.IsNotNull(m, q.Id + " map " + s.Map);
                    Assert.IsTrue(m.Camps.Exists(x => x.Mob == (s.Kind == "collect" ? s.Mob : s.Near)), q.Id + " bãi " + s.Mob + " ở " + s.Map);
                }
            }
            Assert.AreEqual(QuestsJx2ViecNho.FAME_SUM, sum, "cộng 155 danh vọng như cột ReputeNum");
            // Kinh nghiệm, tiền đúng bảng (việc có Xp của server giữ nguyên, không bị Quests đặt thưởng chung)
            Assert.AreEqual(200, Quests.QUEST["vn_comac1"].Xp); Assert.AreEqual(400, Quests.QUEST["vn_nuphuc"].Xp); Assert.AreEqual(850, Quests.QUEST["vn_bk3"].Xp);
            Assert.AreEqual(543, Quests.QUEST["vn_bk3"].Gold); Assert.AreEqual(1000, Quests.QUEST["vn_tt3"].Xp);
            Assert.AreEqual(23, QuestsJx2.QUESTS.Count(q => !Points.FixedFame(q)), "23 việc JX2 cũ giữ số chia");
        }

        [Test]
        public void NpcDungODiToiDuoc()
        {
            var g = NewGame(40);
            foreach (var n in QuestsJx2ViecNho.NPCS)
            {
                Assert.AreSame(n, World.Npc(n.Id), n.Id); Assert.IsTrue(QuestsJx2.IsNpc(n.Id), n.Id + ": không nhận thư sư môn");
                var jx = Jx2Maps.ALL[n.Map]; Assert.AreEqual(0, jx.Block()[(int)n.Y * jx.N + (int)n.X], n.Id + " đứng trên ô chặn");
                Assert.AreEqual(1, World.NpcsOf(n.Map).Count(o => (int)o.X == (int)n.X && (int)o.Y == (int)n.Y), n.Id + " chung ô");
                g.Enter(n.Map); g.Events.Clear();
                Assert.That(PathFind.FindPath(g.Map, g.Map.Entry, new Pt(n.X, n.Y)).Count, Is.GreaterThan(0), n.Id + ": đi tới được từ cửa map");
            }
        }

        [Test]
        public void ChuoiLucLamNoiNhau()
        {
            var g = NewGame(40);
            Assert.IsTrue(g.CanAccept("vn_bk1")); Assert.IsFalse(g.CanAccept("vn_tt1"), "Thời Thiên chỉ nhận khi đã có ba phong thư của thôn");
            Assert.IsFalse(g.CanAccept("vn_comac2"), "Cổ Mặc 2 sau Cổ Mặc 1");
            var lo = NewGame(9); Assert.IsFalse(lo.CanAccept("vn_tieusu"), "Tiêu sư cần cấp 10"); Assert.IsTrue(lo.CanAccept("vn_nuphuc"), "Nữ phục cấp 8");
        }

        [Test]
        public void DiHetBangLenhCongKhai()
        {
            var g = NewGame(40); var c = g.C; double fame0 = c.Fame;
            foreach (var id in QuestsJx2ViecNho.IDS)
            {
                var q = Quests.QUEST[id];
                Stand(g, q.Giver); Assert.IsTrue(g.CanAccept(id), id + " nhận được"); Assert.IsTrue(g.AcceptQuest(id), id);
                for (int k = 0; k < q.Steps.Count; k++)
                {
                    var s = q.Steps[k]; Assert.AreSame(s, g.Qstep(id), id + " bước " + k);
                    if (s.Kind == "give") { Stand(g, s.Npc); c.LsK += s.Need; Assert.IsTrue(g.BuyGoods(Shops.NGU_CAC_KHOA, s.Item, s.Need), id + " mua " + s.Item); g.Talk(s.Npc); }
                    else if (s.Kind == "talk") { Stand(g, s.Npc); Assert.IsTrue(g.TalkWaiting(s.Npc), id + " chờ gặp " + s.Npc); g.Talk(s.Npc); }
                    else { c.Quests[id].Step = k + 1; c.Quests[id].N = 0; }
                }
                Assert.IsTrue(g.QuestReady(id), id + " xong mọi bước");
                Stand(g, Quests.ToOf(q)); double f0 = c.Fame;
                Assert.IsTrue(g.TurnIn(id), "trả " + id); Assert.AreEqual(q.FameFix, c.Fame - f0, id + ": danh vọng");
            }
            Assert.AreEqual(QuestsJx2ViecNho.FAME_SUM, c.Fame - fame0, "đi hết 16 việc được 155 danh vọng");
        }
    }
}
