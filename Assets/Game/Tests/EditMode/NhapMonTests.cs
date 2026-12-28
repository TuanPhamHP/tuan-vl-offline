using System.Linq;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    /// <summary>
    /// Chuỗi nhập môn bảy phái (Data/QuestsJx2NhapMon.cs, docs/thiet-ke/nhiem-vu-tay-bac-phai.md mục 3): chỉ nhận khi đang ở đúng phái
    /// (QuestDef.Sect), 10 danh vọng cố định như server, NPC đứng ô đi tới được, đi hết từng chuỗi bằng lệnh công khai
    /// </summary>
    public class NhapMonTests
    {
        [SetUp] public void Jx2() => World.JX2_ONLY = true;
        [TearDown] public void Legacy() => World.JX2_ONLY = false;

        static Game NewGame(string sect)
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot());
            var g = new Game(c, 1); Assert.IsTrue(g.TestBoost(sect)); c.Lvl = 12; c.Xp = 0; g.Refresh(); return g;
        }
        static void Stand(Game g, string id)
        {
            var n = World.Npc(id); Assert.IsNotNull(n, id);
            if (g.Map.Def.Id != n.Map) g.Enter(n.Map, new Pt(n.X, n.Y));
            g.Player.X = g.Player.Px = n.X; g.Player.Y = g.Player.Py = n.Y + 1; g.Player.Path.Clear(); g.Events.Clear();
            Assert.IsTrue(g.NearNpc(id), "đứng cạnh " + id);
        }

        [Test]
        public void DuLieuTheoServer()
        {
            var qs = QuestsJx2NhapMon.QUESTS;
            Assert.AreEqual(7, qs.Count);
            CollectionAssert.AreEquivalent(new[] { "thieulam", "vodang", "ngami", "caibang", "duongmon", "ngudoc", "duonggia" }, qs.Select(q => q.Sect));
            foreach (var q in qs)
            {
                Assert.AreSame(q, Quests.QUEST[q.Id]); Assert.IsTrue(Skills.JOINABLE.Contains(q.Sect), q.Id);
                Assert.AreEqual(10, q.FameFix, q.Id + ": 10 danh vọng như ModifyReputation(10) của server"); Assert.AreEqual(10, q.Fame, q.Id);
                Assert.IsTrue(World.QuestOpen(q), q.Id); Assert.IsNotNull(World.Npc(q.Giver), q.Id + " người giao"); Assert.IsNotNull(World.Npc(Quests.ToOf(q)), q.Id + " người trả");
                foreach (var s in q.Steps)
                {
                    if (s.Kind == "talk" || s.Kind == "give") { Assert.IsNotNull(World.Npc(s.Npc), q.Id + " gặp " + s.Npc); if (s.Kind == "give") CollectionAssert.Contains(Shops.NGU_CAC_QUEST, s.Item); continue; }
                    var m = World.MAP[s.Map]; Assert.IsNotNull(m, q.Id + " map " + s.Map);
                    Assert.IsTrue(m.Camps.Exists(x => x.Mob == (s.Kind == "collect" ? s.Mob : s.Near)), q.Id + " bãi " + s.Mob + " ở " + s.Map);
                }
            }
            Assert.AreEqual(23, QuestsJx2.QUESTS.Count(q => !Points.FixedFame(q)), "23 việc JX2 cũ giữ số chia");
        }

        [Test]
        public void NpcDungODiToiDuoc()
        {
            var g = NewGame("thieulam");
            foreach (var n in QuestsJx2NhapMon.NPCS)
            {
                Assert.AreSame(n, World.Npc(n.Id), n.Id); Assert.IsTrue(QuestsJx2.IsNpc(n.Id), n.Id + ": không nhận thư sư môn");
                var jx = Jx2Maps.ALL[n.Map]; Assert.AreEqual(0, jx.Block()[(int)n.Y * jx.N + (int)n.X], n.Id + " đứng trên ô chặn");
                Assert.AreEqual(1, World.NpcsOf(n.Map).Count(o => (int)o.X == (int)n.X && (int)o.Y == (int)n.Y), n.Id + " chung ô");
                g.Enter(n.Map); g.Events.Clear();
                Assert.That(PathFind.FindPath(g.Map, g.Map.Entry, new Pt(n.X, n.Y)).Count, Is.GreaterThan(0), n.Id + ": đi tới được từ cửa map");
            }
        }

        [Test]
        public void ChiNhanKhiDungPhai()
        {
            var g = NewGame("vodang");
            Assert.IsFalse(g.CanAccept("nm_thieulam"), "phái khác không nhận"); Assert.IsTrue(g.CanAccept("nm_vodang"));
        }

        [Test]
        public void DiHetChuoiBangLenhCongKhai()
        {
            foreach (var q in QuestsJx2NhapMon.QUESTS)
            {
                var g = NewGame(q.Sect); var c = g.C; string id = q.Id;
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
                Assert.IsTrue(g.TurnIn(id), "trả " + id); Assert.AreEqual(10, c.Fame - f0, id + ": danh vọng");
            }
        }
    }
}
