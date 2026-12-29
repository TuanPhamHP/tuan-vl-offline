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
    /// Chuỗi Phong Đô Quỷ Thành (Data/QuestsJx2PhongDo.cs, docs/thiet-ke/nhiem-vu-phong-do-cuoi-tuan.md phần A): dữ liệu theo server (danh vọng,
    /// kinh nghiệm, tiền từng lần thưởng), đi hết chuỗi bằng lệnh công khai, NPC dựng thêm đứng ô đi tới được, bước tới Phong Đô và hạ Ngô Việt Lão Tổ
    /// </summary>
    public class PhongDoTests
    {
        const double DT = 0.05;
        [SetUp] public void Jx2() => World.JX2_ONLY = true;
        [TearDown] public void Legacy() => World.JX2_ONLY = false;

        static readonly string[] IDS = Enumerable.Range(1, 10).Select(i => "pd" + i).ToArray();
        /// <summary>Danh vọng cả việc (ModifyReputation của server; pd6 gồm 10 ở bước nộp Xá Lợi, pd10 là 20 ở bước gặp Vương Cẩn)</summary>
        static readonly double[] FAME = { 5, 10, 15, 10, 10, 21, 12, 15, 18, 20 };
        /// <summary>Danh vọng lúc trả (QuestDef.FameFix)</summary>
        static readonly double[] FIX = { 5, 10, 15, 10, 10, 11, 12, 15, 18, 0 };
        /// <summary>Kinh nghiệm world_task_exp.ini [fengduguicheng] (pd6 gộp lần 6 và 7)</summary>
        static readonly double[] XP = { 5365, 8990, 16530, 43500, 35235, 34800 + 35525, 35525, 44805, 43500, 116000 };
        /// <summary>Tiền Earn của server, tính bằng đồng (pd6 gộp hai lần 800)</summary>
        static readonly double[] GOLD = { 500, 800, 1000, 800, 800, 1600, 1000, 1000, 1200, 1300 };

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
            var qs = QuestsJx2PhongDo.QUESTS;
            Assert.AreEqual(IDS.Length, qs.Count);
            Assert.AreEqual(QuestsJx2PhongDo.FAME_TOTAL, FAME.Sum(), "136 danh vọng"); Assert.AreEqual(QuestsJx2PhongDo.XP_TOTAL, XP.Sum(), "419.775 kinh nghiệm");
            Assert.AreEqual(QuestsJx2PhongDo.GOLD_TOTAL, GOLD.Sum(), "10.000 đồng");
            for (int i = 0; i < qs.Count; i++)
            {
                var q = qs[i]; string id = IDS[i];
                Assert.AreEqual(id, q.Id); Assert.AreSame(q, Quests.QUEST[id]); CollectionAssert.Contains(Quests.QUESTS, q);
                Assert.AreEqual(i == 0 ? null : IDS[i - 1], q.After, id + ": việc đứng trước");
                Assert.AreEqual("arc", q.Line); Assert.AreEqual(QuestsJx2PhongDo.ARC, q.Arc); Assert.AreEqual(QuestsJx2PhongDo.LVL, q.Lvl, id + ": cấp nhận 40 theo Nạn dân");
                Assert.AreEqual(FIX[i], q.FameFix, id + ": danh vọng lúc trả"); Assert.AreEqual(FIX[i], q.Fame, id + ": không bị lượt chia đổi số");
                Assert.AreEqual(FAME[i], q.Fame + q.Steps.Sum(s => s.Fame), id + ": danh vọng cả việc"); Assert.IsTrue(Points.FixedFame(q), id);
                Assert.AreEqual(XP[i], q.Xp, id + ": kinh nghiệm server"); Assert.AreEqual(GOLD[i], q.Gold, id + ": tiền server");
                Assert.IsTrue(World.QuestOpen(q), id + ": mở ở thế giới JX2");
                Assert.IsNotNull(World.Npc(q.Giver), id + " người giao"); Assert.IsNotNull(World.Npc(Quests.ToOf(q)), id + " người nhận trả");
                Assert.IsFalse(string.IsNullOrEmpty(q.Text) || string.IsNullOrEmpty(q.Done), id + ": có lời giao, lời trả");
                foreach (var s in q.Steps)
                {
                    if (s.Kind == "talk" || s.Kind == "give") { Assert.IsNotNull(World.Npc(s.Npc), id + " gặp " + s.Npc); }
                    if (s.Kind == "give") { CollectionAssert.Contains(Shops.NGU_CAC_QUEST, s.Item, id + ": bán ở Ngự Các khóa"); Assert.IsNotNull(ItemLooks.Goods(s.Item), s.Item); }
                    if (s.Kind == "talk" || s.Kind == "give") continue;
                    Assert.IsTrue(World.MAP.Has(s.Map) && World.Open(s.Map), id + " map " + s.Map);
                    var m = World.MAP[s.Map]; bool boss = s.Mob != null && World.MOBS[s.Mob]?.Boss == true;
                    if (s.Kind == "reach") Assert.IsTrue(m.Camps.Exists(x => x.Mob == s.Near), id + " vật đặt quanh bãi " + s.Near);
                    if (s.Kind == "kill" || s.Kind == "collect") Assert.IsTrue(boss ? m.Boss?.Mob == s.Mob : m.Camps.Exists(x => x.Mob == s.Mob), id + " bãi " + s.Mob + " ở " + s.Map);
                }
            }
            // Ngô Việt Lão Tổ (吴越老祖) là boss cấp 90 ở Thiên Sư động 2, dữ liệu quái đặt tên Tà Tiên Nhân
            var nv = World.MOBS[QuestsJx2PhongDo.NGO_VIET]; Assert.AreEqual("Tà Tiên Nhân", nv.Name); Assert.IsTrue(nv.Boss == true);
            Assert.AreEqual(QuestsJx2PhongDo.NGO_VIET, World.MAP["jx314"].Boss.Mob); Assert.AreEqual(90, World.MAP["jx314"].Boss.Lvl);
            Assert.AreEqual("Du Hồn", World.MOBS[QuestsJx2PhongDo.DU_HON].Name);
            // 23 việc JX2 đã có giữ số danh vọng chia như trước (cộng 450)
            var old = QuestsJx2.QUESTS.Where(q => !Points.FixedFame(q)).ToList();
            Assert.AreEqual(23, old.Count); Assert.AreEqual(450, old.Sum(q => q.Fame), "23 việc cũ");
            CollectionAssert.IsSubsetOf(qs, QuestsJx2.QUESTS, "nối vào QuestsJx2.QUESTS");
        }

        [Test]
        public void NpcDungODiToiDuoc()
        {
            var g = NewGame(60);
            Assert.AreEqual(5, QuestsJx2PhongDo.NPCS.Count);
            foreach (var n in QuestsJx2PhongDo.NPCS)
            {
                Assert.AreSame(n, World.Npc(n.Id), n.Id); Assert.IsTrue(QuestsJx2.IsNpc(n.Id), n.Id);
                StringAssert.StartsWith("jx2:", n.Look.Model);
                var jx = Jx2Maps.ALL[n.Map]; var blk = jx.Block();
                Assert.AreEqual(0, blk[(int)n.Y * jx.N + (int)n.X], n.Id + " đứng trên ô chặn");
                Assert.AreEqual(1, World.NpcsOf(n.Map).Count(o => (int)o.X == (int)n.X && (int)o.Y == (int)n.Y), n.Id + " chung ô");
                g.Enter(n.Map); g.Events.Clear();
                if (g.Map.Entry != null && !g.Town) Assert.That(PathFind.FindPath(g.Map, g.Map.Entry, new Pt(n.X, n.Y)).Count, Is.GreaterThan(0), n.Id + ": đi tới được từ cửa map");
                Stand(g, n.Id);
            }
            Assert.AreEqual("Nạn dân", World.Npc(QuestsJx2PhongDo.NAN_DAN).Name); Assert.AreEqual("Vương Cẩn", World.Npc(QuestsJx2PhongDo.VUONG_CAN).Name);
        }

        [Test]
        public void DiHetChuoiBangLenhCongKhai()
        {
            var g = NewGame(QuestsJx2PhongDo.LVL - 1); var c = g.C;
            Stand(g, QuestsJx2PhongDo.NAN_DAN); Assert.IsFalse(g.CanAccept("pd1"), "dưới cấp 40 chưa nhận");
            c.Lvl = 60; g.Refresh(); double fame0 = c.Fame;
            for (int i = 0; i < QuestsJx2PhongDo.QUESTS.Count; i++)
            {
                var q = QuestsJx2PhongDo.QUESTS[i]; string id = q.Id; double fs = c.Fame;
                Stand(g, q.Giver); Assert.IsTrue(g.CanAccept(id), id + " nhận được"); Assert.AreEqual("!", g.NpcMark(q.Giver), id + ": người giao có dấu !");
                Assert.IsTrue(g.AcceptQuest(id), id);
                for (int k = 0; k < q.Steps.Count; k++)
                {
                    var s = q.Steps[k]; Assert.AreSame(s, g.Qstep(id), id + " bước " + k); double f1 = c.Fame;
                    if (s.Kind == "give")
                    {
                        Stand(g, s.Npc); Assert.AreEqual("?", g.NpcMark(s.Npc)); StringAssert.Contains("Còn thiếu", g.Talk(s.Npc), "thiếu món thì nhắc");
                        c.LsK += s.Need; Assert.IsTrue(g.BuyGoods(Shops.NGU_CAC_KHOA, s.Item, s.Need), "mua " + s.Item + " ở Ngự Các khóa");
                        g.Talk(s.Npc); Assert.AreEqual(0, g.GoodsHave(s.Item, true) + g.GoodsHave(s.Item, false), s.Item + " đã nộp");
                    }
                    else if (s.Kind == "talk") { Stand(g, s.Npc); Assert.IsTrue(g.TalkWaiting(s.Npc)); g.Talk(s.Npc); }
                    // Bước thu vật, tới nơi, hạ boss có test riêng: coi như xong
                    else { c.Quests[id].Step = k + 1; c.Quests[id].N = 0; }
                    Assert.AreEqual(s.Fame, c.Fame - f1, id + " bước " + k + ": danh vọng ở bước");
                }
                Assert.IsTrue(g.QuestReady(id), id + " xong mọi bước");
                Stand(g, Quests.ToOf(q)); Assert.AreEqual("?", g.NpcMark(Quests.ToOf(q)));
                c.Xp = 0; double f0 = c.Fame, m0 = c.Money, l0 = c.Lvl;
                Assert.IsTrue(g.TurnIn(id), "trả " + id); Assert.IsTrue(g.IsDone(id));
                Assert.AreEqual(FIX[i], c.Fame - f0, id + ": danh vọng lúc trả"); Assert.AreEqual(l0, c.Lvl); Assert.AreEqual(XP[i], c.Xp, id + ": kinh nghiệm");
                Assert.AreEqual(m0 + GOLD[i], c.Money, id + ": tiền");
                Assert.AreEqual(FAME[i], c.Fame - fs, id + ": danh vọng cả việc"); Assert.AreEqual(g.QuestFame(q), c.Fame - fs, id + ": sổ nhiệm vụ hiện đúng danh vọng");
            }
            Assert.AreEqual(QuestsJx2PhongDo.FAME_TOTAL, c.Fame - fame0, "cả chuỗi 136");
            Assert.IsFalse(g.Available().Exists(q => QuestsJx2PhongDo.QUESTS.Contains(q)), "hết việc của chuỗi");
        }

        [Test]
        public void ToiPhongDoVaHaNgoViet()
        {
            var g = NewGame(95); var c = g.C;
            // Tới nơi: vào Phong Đô, đứng sát chỗ thám thính quanh bãi Tiểu Hồng đao quỷ (pd9)
            for (int i = 1; i <= 8; i++) c.Qdone.Add("pd" + i);
            Stand(g, QuestsJx2PhongDo.TAP_NGUYEN); Assert.IsTrue(g.AcceptQuest("pd9"));
            g.Enter("jx307"); g.Events.Clear(); var o = g.Qobjs.Find(x => x.Quest == "pd9"); Assert.IsNotNull(o, "có chỗ thám thính Quỷ Thành"); Assert.AreEqual("Quỷ Thành Phong Đô", o.Name);
            g.Player.X = g.Player.Px = o.X; g.Player.Y = g.Player.Py = o.Y; g.Player.Path.Clear(); Step(g, 30);
            Assert.IsTrue(g.QuestReady("pd9"), "đã dò xét Phong Đô");

            // Hạ Ngô Việt Lão Tổ (Tà Tiên Nhân) ở Thiên Sư động 2 cho pd10
            c.Quests.Delete("pd9"); c.Qdone.Add("pd9");
            Stand(g, QuestsJx2PhongDo.DUONG_NGUYET); Assert.IsTrue(g.AcceptQuest("pd10"));
            Stand(g, QuestsJx2PhongDo.VUONG_CAN); g.Talk(QuestsJx2PhongDo.VUONG_CAN); Assert.AreEqual(1, c.Quests["pd10"].Step, "đã gặp Vương Cẩn");
            g.Enter("jx314"); g.Events.Clear(); Step(g, 2);   // boss của map hiện ra ở nhịp đầu (Game.Tick)
            var mob = g.Mobs.FirstOrDefault(m => m.Def.Id == QuestsJx2PhongDo.NGO_VIET && m.Hp > 0); Assert.IsNotNull(mob, "Ngô Việt Lão Tổ ở Thiên Sư động 2");
            g.Player.X = g.Player.Px = mob.X + 1; g.Player.Y = g.Player.Py = mob.Y; g.Player.Path.Clear(); mob.Hp = 1; g.Attack(mob.Id);
            for (int i = 0; i < 400 && !g.QuestReady("pd10"); i++) Step(g);
            Assert.IsTrue(g.QuestReady("pd10"), "hạ Ngô Việt Lão Tổ là xong");
        }

        /// <summary>
        /// pd1 nhận và trả ở Nạn dân trong Thành Đô nên auto làm được (mua Bánh Ngô ở Ngự Các khóa); từ pd2 người giao đứng ngoài thành, auto đi theo
        /// khung gặp NPC ngoài thành (Bot.NgoaiThanh.cs) nên nhận tiếp pd2 ở Trương Đình (Giang Tân Thôn, bãi cấp 25 tới 34)
        /// </summary>
        [Test]
        public void AutoLamViecDau()
        {
            var g = NewGame(45); var c = g.C; c.Bot.SectJobs = false; c.Bot.DvJobs = false; c.Bot.DailyJobs = false; c.Bot.LetterJobs = false; c.LsK += 10;
            foreach (var q in QuestsJx2.QUESTS) if (!QuestsJx2PhongDo.QUESTS.Contains(q)) c.Qdone.Add(q.Id);
            var b = new LacKiem.Bot.Bot(g); b.Start();
            for (int i = 0; i < 20 * 60 * 5 && !g.IsDone("pd1"); i++) { g.Tick(DT); b.Tick(DT); foreach (var e in g.Events) b.OnEvent(e); g.Events.Clear(); if (!g.Dead) g.Player.Hp = g.Player.St.HpMax; }
            Assert.IsTrue(g.IsDone("pd1"), "auto trả pd1 (đang: " + b.Status + ")");
            for (int i = 0; i < 20 * 60 * 10 && !c.Quests.Has("pd2") && !g.IsDone("pd2"); i++) { g.Tick(DT); b.Tick(DT); foreach (var e in g.Events) b.OnEvent(e); g.Events.Clear(); if (!g.Dead) g.Player.Hp = g.Player.St.HpMax; }
            Assert.IsTrue(c.Quests.Has("pd2") || g.IsDone("pd2"), "auto nhận pd2 ở Trương Đình ngoài thành (đang: " + b.Status + ")");
        }
    }
}
