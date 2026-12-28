using System.Linq;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    /// <summary>
    /// Chuỗi Tây Bắc đoạn 01 tới 08 (Data/QuestsJx2TayBac.cs, docs/thiet-ke/nhiem-vu-tay-bac-phai.md): dữ liệu theo server (kinh nghiệm, danh vọng
    /// từng lần trả, cấp nhận 70), NPC dựng thêm đứng ô đi tới được, đi hết chuỗi bằng lệnh công khai
    /// </summary>
    public class TayBacTests
    {
        [SetUp] public void Jx2() => World.JX2_ONLY = true;
        [TearDown] public void Legacy() => World.JX2_ONLY = false;

        /// <summary>Danh vọng server từng lần trả: Reputation_Award_List["Award_XB_01" … "Award_XB_08"].Easy × 4 của task_award.lua</summary>
        static readonly double[] FAME = { 10, 20, 24, 30, 10, 100, 24, 10, 10, 10, 100, 40, 40, 10, 100, 10, 10 };
        /// <summary>Kinh nghiệm server từng lần trả: Exp_Award_List × 2 cộng world_task_exp.ini [xibei]</summary>
        static readonly double[] XP = { 866000, 2548000, 1757000, 3798000, 779600, 3688000, 797000, 722000, 2738000, 722000, 3516000, 3879680, 2408000, 785840, 2971680, 785840, 1470880 };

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

        [Test]
        public void DuLieuTheoServer()
        {
            var qs = QuestsJx2TayBac.QUESTS;
            Assert.AreEqual(17, qs.Count); Assert.AreEqual(558, FAME.Sum(), "đoạn 01 tới 08: 558 danh vọng"); Assert.AreEqual(34233520, XP.Sum());
            string prev = null;
            for (int i = 0; i < qs.Count; i++)
            {
                var q = qs[i]; string id = "xb" + (i + 1);
                Assert.AreEqual(id, q.Id); Assert.AreSame(q, Quests.QUEST[id]); CollectionAssert.Contains(Quests.QUESTS, q);
                Assert.AreEqual(prev, q.After, id + ": nối sau việc trước"); prev = id;
                Assert.AreEqual("arc", q.Line); Assert.AreEqual(QuestsJx2TayBac.ARC, q.Arc); Assert.AreEqual(70, q.Lvl, id + ": cấp nhận 70 như Khấu Chuẩn của server");
                Assert.AreEqual(FAME[i], q.FameFix, id + ": danh vọng server"); Assert.AreEqual(FAME[i], q.Fame, id + ": không bị lượt chia đổi số");
                Assert.IsTrue(Points.FixedFame(q), id + ": danh vọng cố định");
                Assert.AreEqual(XP[i], q.Xp, id + ": kinh nghiệm server"); Assert.AreEqual(0, q.Gold, id + ": server không cho tiền");
                Assert.IsTrue(World.QuestOpen(q), id + ": mở ở thế giới JX2");
                Assert.IsNotNull(World.Npc(q.Giver), id + " người giao"); Assert.IsNotNull(World.Npc(Quests.ToOf(q)), id + " người nhận trả");
                foreach (var s in q.Steps)
                {
                    if (s.Kind == "talk") { Assert.IsNotNull(World.Npc(s.Npc), id + " gặp " + s.Npc); continue; }
                    Assert.IsTrue(World.MAP.Has(s.Map) && World.Open(s.Map), id + " map " + s.Map);
                    var m = World.MAP[s.Map];
                    if (s.Kind == "collect") Assert.IsTrue(m.Camps.Exists(x => x.Mob == s.Mob), id + " bãi " + s.Mob + " ở " + s.Map);
                    if (s.Kind == "elite") { Assert.IsNotNull(World.MOBS[s.Mob], id + " khuôn thủ lĩnh"); Assert.IsTrue(m.Camps.Exists(x => x.Mob == s.Near), id + " bãi của thủ lĩnh"); }
                    if (s.Kind == "interact") Assert.IsTrue(m.Camps.Exists(x => x.Mob == s.Near), id + " chỗ đặt vật quanh bãi " + s.Near);
                }
            }
            // 23 việc JX2 đã có giữ số danh vọng chia như trước (cộng 450)
            var old = QuestsJx2.QUESTS.Where(q => !Points.FixedFame(q)).ToList();
            Assert.AreEqual(23, old.Count); Assert.AreEqual(450, old.Sum(q => q.Fame), "23 việc cũ");
            CollectionAssert.IsSubsetOf(qs, QuestsJx2.QUESTS, "nối vào cuối QuestsJx2.QUESTS");
        }

        [Test]
        public void NpcDungODiToiDuoc()
        {
            var g = NewGame(70);
            foreach (var n in QuestsJx2TayBac.NPCS)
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
        }

        [Test]
        public void DiHetChuoiBangLenhCongKhai()
        {
            var g = NewGame(69); var c = g.C; g.Refresh();
            Stand(g, "jx200_36"); Assert.IsFalse(g.CanAccept(QuestsJx2TayBac.FIRST), "dưới cấp 70 Khấu Chuẩn chưa giao");
            c.Lvl = 90; c.Xp = 0; g.Refresh();
            // Cả bảy đoạn (32.762.640) hơn nhiều cấp 90 của game, nên trước mỗi lần trả đặt kinh nghiệm về 0: một lần trả lớn nhất vẫn chưa đủ lên cấp
            Assert.That(World.XpNeed(90), Is.GreaterThan(XP.Max()));
            double fame0 = c.Fame;
            for (int i = 0; i < QuestsJx2TayBac.QUESTS.Count; i++)
            {
                var q = QuestsJx2TayBac.QUESTS[i]; string id = q.Id;
                Stand(g, q.Giver); Assert.IsTrue(g.CanAccept(id), id + " nhận được"); Assert.AreEqual("!", g.NpcMark(q.Giver), id + ": người giao có dấu !");
                Assert.IsTrue(g.AcceptQuest(id), id);
                for (int k = 0; k < q.Steps.Count; k++)
                {
                    var s = q.Steps[k]; Assert.AreSame(s, g.Qstep(id), id + " bước " + k);
                    if (s.Kind == "talk") { Stand(g, s.Npc); Assert.IsTrue(g.TalkWaiting(s.Npc)); g.Talk(s.Npc); }
                    // Bước thu vật, thủ lĩnh dùng luật chung đã có test riêng (KiemMonQuanTests): coi như xong
                    else { c.Quests[id].Step = k + 1; c.Quests[id].N = 0; }
                }
                Assert.IsTrue(g.QuestReady(id), id + " xong mọi bước");
                Stand(g, Quests.ToOf(q)); Assert.AreEqual("?", g.NpcMark(Quests.ToOf(q))); c.Xp = 0;
                double f0 = c.Fame, x0 = c.Xp, m0 = c.Money, l0 = c.Lvl;
                Assert.IsTrue(g.TurnIn(id), "trả " + id); Assert.IsTrue(g.IsDone(id));
                Assert.AreEqual(FAME[i], c.Fame - f0, id + ": danh vọng"); Assert.AreEqual(l0, c.Lvl); Assert.AreEqual(XP[i], c.Xp - x0, id + ": kinh nghiệm");
                Assert.AreEqual(m0, c.Money, id + ": không có tiền");
            }
            Assert.AreEqual(558, c.Fame - fame0, "cả tám đoạn");
            Assert.IsFalse(g.Available().Exists(q => q.Arc == QuestsJx2TayBac.ARC), "hết việc của đoạn");
        }
    }
}
