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
    /// <summary>Chuỗi Phạm Trọng Yêm của thế giới JX2 (Data/QuestsJx2PhamTrongYem.cs, docs/thiet-ke/nhiem-vu-jx2.md mục 6)</summary>
    public class PhamTrongYemTests
    {
        const double DT = 0.05;
        bool jx2Was;
        [SetUp] public void Jx2() { jx2Was = World.JX2_ONLY; World.JX2_ONLY = true; }
        [TearDown] public void Restore() => World.JX2_ONLY = jx2Was;
        static readonly string[] IDS = { "b3", "p1", "p2", "p3", "p4", "p5", "p6", "p7", "p8", "p9", "p10", "p11", "p12", "p13", "p14", "p15" };
        /// <summary>Bốn việc đầu sau thư là đoạn Thành Đô của server (lizhi_成都): 7 lần thưởng, cộng 88</summary>
        const int CD_LAST = 3;

        static double FameOf(QuestDef q) => q.Fame + q.Steps.Sum(s => s.Fame);

        [Test]
        public void DuLieuChuoi()
        {
            string prev = "tt7"; double all = 0, cd = 0; int awards = 0;
            for (int i = 0; i < IDS.Length; i++)
            {
                var q = Quests.QUEST[IDS[i]]; Assert.IsNotNull(q, IDS[i]); string w = q.Id + ": ";
                Assert.AreEqual(prev, q.After, w + "nối sau việc trước"); prev = q.Id;
                Assert.AreEqual(QuestsJx2.ARC1, q.Arc); Assert.That(World.QuestOpen(q), w + "làm được ở thế giới JX2");
                Assert.That(QuestsJx2.QUESTS.Contains(q), w + "trong danh sách việc JX2 (thưởng theo luật chung)");
                Assert.That(Points.FixedFame(q), w + "danh vọng cố định, không vào lượt chia");
                Assert.AreEqual(q.FameFix ?? -1, q.Fame, w + "danh vọng lúc trả là số server");
                Assert.That(q.Lvl, Is.GreaterThanOrEqualTo(Quests.QUEST[q.After].Lvl), w + "cấp không lùi");
                Assert.IsNotNull(World.Npc(q.Giver), w + "người giao"); Assert.IsNotNull(World.Npc(Quests.ToOf(q)), w + "người nhận trả");
                foreach (var s in q.Steps)
                {
                    if (s.Kind == "talk" || s.Kind == "give") { Assert.IsNotNull(World.Npc(s.Npc), w + s.Npc); continue; }
                    var m = World.MAP[s.Map]; Assert.IsNotNull(m, w + s.Map);
                    string camp = s.Kind == "interact" ? s.Near : s.Mob;
                    Assert.That(m.Camps.Exists(cp => cp.Mob == camp), w + "có bãi " + camp + " ở " + s.Map);
                }
                foreach (var s in q.Steps) if (s.Kind == "give") Assert.That(Shops.NGU_CAC_QUEST, Does.Contain(s.Item), w + s.Item + " bán ở Ngự Các khóa");
                awards += (q.FameFix.HasValue ? 1 : 0) + q.Steps.Count(s => s.Fame > 0);
                all += FameOf(q); if (i <= CD_LAST) cd += FameOf(q);
            }
            // Server: GivePlayerAward 31 lần (7 ở Thành Đô, 24 ở Giang Tân Thôn), Reputation_Award_List × 4
            Assert.AreEqual(31, awards, "số lần thưởng");
            Assert.AreEqual(88, cd, "đoạn Thành Đô (lizhi_成都)");
            Assert.AreEqual(QuestsJx2PhamTrongYem.FAME_TOTAL, all); Assert.AreEqual(516, all);
            Assert.That(Quests.ToOf(Quests.QUEST["b3"]), Is.EqualTo(QuestsJx2PhamTrongYem.PHAM), "thư thứ ba trả ở Phạm Trọng Yêm");
            Assert.AreEqual(0.25, Quests.QUEST["b3"].Xp / World.XpNeed(10), 1e-3, "thư: 25% một cấp như b1, b2");
        }

        [Test]
        public void DanhVongViecCuKhongDoi()
        {
            // Chia lại danh vọng cho đúng các việc không cố định (bản sao): ra đúng số đang có, nên việc mới không làm đổi số của việc cũ
            var src = Quests.QUESTS.Where(q => !Points.FixedFame(q)).ToList();
            var cl = src.Select(q => new QuestDef { Id = q.Id, Lvl = q.Lvl, Steps = new List<QuestStep>() }).ToList();
            Points.SplitQuestFame(cl);
            for (int i = 0; i < src.Count; i++) Assert.AreEqual(src[i].Fame, cl[i].Fame, src[i].Id);
            foreach (var id in IDS) Assert.That(src.All(q => q.Id != id), id + " không vào lượt chia");
        }

        [Test]
        public void NpcDungDungChoDiToiDuoc()
        {
            var seen = new HashSet<(string, int, int)>();
            foreach (var n in World.NPCS) if (!QuestsJx2PhamTrongYem.NPCS.Contains(n)) seen.Add((n.Map, (int)n.X, (int)n.Y));
            foreach (var n in QuestsJx2PhamTrongYem.NPCS)
            {
                Assert.AreSame(n, World.Npc(n.Id), n.Id + " có trong World.NPCS"); Assert.That(QuestsJx2.IsNpc(n.Id), n.Id + " không nhận thư sư môn");
                Assert.That(IsJx2(n.Look?.Model), n.Id + ": model JX2");
                Assert.That(seen.Add((n.Map, (int)n.X, (int)n.Y)), n.Id + ": trùng ô với NPC khác");
                var m = Game.GetMap(n.Map);
                var path = PathFind.FindPath(m, m.Entry, new Pt(n.X, n.Y));
                Assert.Greater(path.Count, 0, n.Id + " đi tới được từ điểm vào " + n.Map);
                var last = path[path.Count - 1]; Assert.Less(Math.Abs(last.X - n.X) + Math.Abs(last.Y - n.Y), 1.5, n.Id + " tới sát chỗ đứng");
            }
        }
        static bool IsJx2(string model) => model != null && model.StartsWith(Jx2Npcs.MODEL);

        /// <summary>Đi hết chuỗi bằng lệnh công khai: nhận, gặp, nộp, đánh, hái, trả; danh vọng từng bước và lúc trả đúng số server</summary>
        [Test]
        public void DiHetChuoi()
        {
            var c = Chars.NewChar("Thử", new NewLook { Species = "cao" }, BotConfig.DefaultBot(), Economy.SIM_EPOCH);
            var g = new Game(c, 7); Assert.IsTrue(g.TestBoost("vodang"));
            foreach (var id in new[] { "tt1", "tt2", "tt3", "tt4", "tt5", "tt6", "tt7" }) c.Qdone.Add(id);
            c.LsK = 200; double fame0 = c.Fame;
            void Step(int n = 1) { for (int i = 0; i < n; i++) { g.Tick(DT); g.Events.Clear(); } }
            void Heal() { g.Player.Hp = g.Player.St.HpMax; g.Player.Mp = g.Player.St.MpMax; }
            void At(string npc)
            {
                var n = World.Npc(npc); if (g.Map.Def.Id != n.Map) g.Enter(n.Map);
                g.Stop(); g.Player.X = g.Player.Px = n.X; g.Player.Y = g.Player.Py = n.Y + 1; g.Player.Path.Clear();
                Assert.That(g.NearNpc(npc), "đứng sát " + npc);
            }
            // Hạ một con bằng đòn của người chơi (đi qua Game.KillMob: đếm bước hạ quái, tung xúc xắc thu vật phẩm, thủ lĩnh)
            void Kill(Actor m)
            {
                var p = g.Player; p.X = p.Px = m.X + 1; p.Y = p.Py = m.Y; p.Path.Clear(); m.Hp = 1; Heal(); g.Attack(m.Id);
                for (int i = 0; i < 400 && m.Hp > 0 && !g.Dead; i++) Step();
                Assert.IsFalse(g.Dead, "chết khi đánh " + m.Name); g.Stop();
            }
            foreach (var id in IDS)
            {
                var q = Quests.QUEST[id];
                At(q.Giver); Assert.That(g.AcceptQuest(id), id + ": nhận ở " + q.Giver);
                for (int guard = 0; !g.QuestReady(id) && guard < 40; guard++)
                {
                    var st = c.Quests[id]; var s = g.Qstep(id); double step0 = st.Step, f0 = c.Fame; string w = id + " bước " + step0 + " (" + s.Kind + "): ";
                    switch (s.Kind)
                    {
                        case "talk":
                            At(s.Npc); Assert.That(g.NpcMark(s.Npc), Is.EqualTo("?"), w + "dấu ?"); Assert.That(g.Talk(s.Npc), Is.Not.Empty, w + "có lời");
                            break;
                        case "give":
                            Assert.That(g.BuyGoods(Shops.NGU_CAC_KHOA, s.Item, s.Need), w + "mua " + s.Item + " ở Ngự Các khóa");
                            At(s.Npc); g.Talk(s.Npc); Assert.AreEqual(0, g.GoodsHave(s.Item, true) + g.GoodsHave(s.Item, false), w + "đã nộp");
                            break;
                        case "kill":
                        case "collect":
                            if (g.Map.Def.Id != s.Map) g.Enter(s.Map);
                            st.N = s.Need - 1;   // còn một con (hay một món): hạ thật tới khi qua bước
                            for (int k = 0; k < 120 && st.Step == step0; k++)
                            {
                                var m = g.Mobs.Find(x => x.Def?.Id == s.Mob && x.Hp > 0 && x.Returning != true);
                                if (m == null) { Step(40); continue; }
                                Kill(m);
                            }
                            break;
                        case "elite":
                            if (g.Map.Def.Id != s.Map) g.Enter(s.Map);
                            var o = g.Qobjs.Find(x => x.Quest == id && x.Kind == "elite"); Assert.IsNotNull(o, w + "có chỗ thủ lĩnh hiện");
                            g.Player.X = g.Player.Px = o.X; g.Player.Y = g.Player.Py = o.Y + 2; g.Player.Path.Clear(); Step(3);
                            var b = g.Mobs.Find(x => x.Id == o.Mob && x.Hp > 0); Assert.IsNotNull(b, w + s.Obj + " hiện ra"); Assert.AreEqual(s.Obj, b.Name);
                            Kill(b);
                            break;
                        case "interact":
                            if (g.Map.Def.Id != s.Map) g.Enter(s.Map);
                            foreach (var x in g.Qobjs.FindAll(x => x.Quest == id && x.Kind == "interact"))
                            {
                                g.Stop(); g.Player.X = g.Player.Px = x.X; g.Player.Y = g.Player.Py = x.Y; g.Player.Path.Clear(); Heal();
                                Step(30);
                            }
                            break;
                        default: Assert.Fail(w + "kiểu bước lạ"); break;
                    }
                    Assert.That(st.Step > step0 || g.QuestReady(id), w + "qua bước");
                    Assert.AreEqual(s.Fame, c.Fame - f0, 1e-9, w + "danh vọng của bước");
                }
                Assert.That(g.QuestReady(id), id + ": xong mọi bước");
                At(Quests.ToOf(q)); double fq = c.Fame; Assert.That(g.TurnIn(id), id + ": trả ở " + Quests.ToOf(q));
                Assert.AreEqual(q.FameFix ?? -1, c.Fame - fq, 1e-9, id + ": danh vọng lúc trả");
                Assert.That(c.Qdone.Contains(id));
            }
            Assert.AreEqual(516, c.Fame - fame0, 1e-9, "cả chuỗi 516 danh vọng như server");
            Assert.That(Quests.ByGiver(QuestsJx2PhamTrongYem.GIA_CAT).All(q => !g.CanAccept(q.Id)), "hết chuỗi");
        }
    }
}
