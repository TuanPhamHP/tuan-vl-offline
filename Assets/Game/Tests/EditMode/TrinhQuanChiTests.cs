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
    /// <summary>Chuỗi Trịnh Quán Chi đoạn 1 tới 6 của thế giới JX2 (Data/QuestsJx2TrinhQuanChi.cs, docs/thiet-ke/nhiem-vu-jx2.md mục 9)</summary>
    public class TrinhQuanChiTests
    {
        const double DT = 0.05;
        bool jx2Was;
        [SetUp] public void Jx2() { jx2Was = World.JX2_ONLY; World.JX2_ONLY = true; }
        [TearDown] public void Restore() => World.JX2_ONLY = jx2Was;
        static readonly string[] IDS = { "tqc1", "tqc2", "tqc3", "tqc4", "tqc5", "tqc6", "tqc7", "tqc8" };
        /// <summary>Đoạn của server mà mỗi việc thuộc về (biến 1300 tới 1309)</summary>
        static readonly int[] SEG = { 1, 2, 2, 3, 4, 5, 5, 6 };
        /// <summary>Danh vọng từng đoạn theo server: Reputation_Award_List[Level_n][xn_step_k] × 4</summary>
        static readonly double[] SEG_FAME = { 0, 8, 56, 8, 44, 88, 32 };
        /// <summary>Cấp nhận theo điều kiện GetLevel của script server (lv10, lv20, Bách Hiểu Sinh, lv10 task_004/008, lv20 task_013)</summary>
        static readonly double[] LVL = { 10, 20, 50, 52, 35, 45, 50, 54 };

        static double FameOf(QuestDef q) => q.Fame + q.Steps.Sum(s => s.Fame);

        [Test]
        public void DuLieuChuoi()
        {
            string prev = null; double all = 0; var seg = new double[7]; int awards = 0;
            for (int i = 0; i < IDS.Length; i++)
            {
                var q = Quests.QUEST[IDS[i]]; Assert.IsNotNull(q, IDS[i]); string w = q.Id + ": ";
                Assert.AreEqual(prev, q.After, w + "nối sau việc trước"); prev = q.Id;
                Assert.AreEqual(QuestsJx2TrinhQuanChi.ARC, q.Arc); Assert.AreEqual("arc", q.Line); Assert.That(World.QuestOpen(q), w + "làm được ở thế giới JX2");
                Assert.That(QuestsJx2.QUESTS.Contains(q), w + "trong danh sách việc JX2 (thưởng theo luật chung)");
                Assert.That(Points.FixedFame(q), w + "danh vọng cố định, không vào lượt chia");
                Assert.AreEqual(q.FameFix ?? -1, q.Fame, w + "danh vọng lúc trả là số server");
                Assert.AreEqual(LVL[i], q.Lvl, w + "cấp nhận theo script server");
                Assert.Greater(q.Xp, 0, w + "có kinh nghiệm"); Assert.AreEqual(Js.Round((80 + q.Lvl * 60) * QuestsJx2.GOLD_K), q.Gold, w + "tiền theo luật việc JX2");
                Assert.IsNotNull(World.Npc(q.Giver), w + "người giao"); Assert.IsNotNull(World.Npc(Quests.ToOf(q)), w + "người nhận trả");
                foreach (var s in q.Steps)
                {
                    if (s.Kind == "talk" || s.Kind == "choose") { Assert.IsNotNull(World.Npc(s.Npc), w + s.Npc); continue; }
                    var m = World.MAP[s.Map]; Assert.IsNotNull(m, w + s.Map); Assert.IsNotNull(World.MOBS[s.Mob], w + s.Mob);
                    Assert.That(m.Camps.Exists(cp => cp.Mob == s.Mob), w + "có bãi " + s.Mob + " ở " + s.Map);
                }
                awards += (q.FameFix > 0 ? 1 : 0) + q.Steps.Count(s => s.Fame > 0);
                all += FameOf(q); seg[SEG[i]] += FameOf(q);
            }
            // Server: 20 lần GivePlayerAward ở đoạn 1 tới 6, một lần 0 điểm (Level_10 xn_step_1)
            Assert.AreEqual(19, awards, "số lần thưởng có danh vọng");
            for (int k = 1; k <= 6; k++) Assert.AreEqual(SEG_FAME[k], seg[k], "đoạn " + k);
            Assert.AreEqual(QuestsJx2TrinhQuanChi.FAME_TOTAL, all); Assert.AreEqual(236, all);
            Assert.AreEqual(QuestsJx2TrinhQuanChi.TRIEU, Quests.ToOf(Quests.QUEST["tqc5"]), "đoạn 4 trả ở Triệu Diên Niên");
            // Bước chọn của Vũ Lăng sơn: hai nhánh, mỗi bước đánh quái gắn một nhánh
            var vl = Quests.QUEST["tqc4"]; Assert.AreEqual("choose", vl.Steps[0].Kind);
            Assert.AreEqual(new[] { QuestsJx2TrinhQuanChi.OPT_CHAN, QuestsJx2TrinhQuanChi.OPT_NUI }, vl.Steps[0].Opts.Select(o => o.Id).ToArray());
            Assert.That(vl.Steps.Skip(1).All(s => s.If == QuestsJx2TrinhQuanChi.OPT_CHAN || s.If == QuestsJx2TrinhQuanChi.OPT_NUI));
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
            // 23 việc JX2 cũ (tt1 tới k9) vẫn cộng 450
            var old = new[] { "tt1", "tt2", "tt3", "tt4", "tt5", "tt6", "tt7", "b1", "b2", "v1", "v2", "v3", "v4", "v5", "k1", "k2", "k3", "k4", "k5", "k6", "k7", "k8", "k9" };
            Assert.AreEqual(450, old.Sum(id => Quests.QUEST[id].Fame));
        }

        [Test]
        public void NpcDungDungChoDiToiDuoc()
        {
            var seen = new HashSet<(string, int, int)>();
            foreach (var n in World.NPCS) if (!QuestsJx2TrinhQuanChi.NPCS.Contains(n)) seen.Add((n.Map, (int)n.X, (int)n.Y));
            foreach (var n in QuestsJx2TrinhQuanChi.NPCS)
            {
                Assert.AreSame(n, World.Npc(n.Id), n.Id + " có trong World.NPCS"); Assert.That(QuestsJx2.IsNpc(n.Id), n.Id + " không nhận thư sư môn");
                Assert.That(n.Look?.Model != null && n.Look.Model.StartsWith(Jx2Npcs.MODEL), n.Id + ": model JX2");
                Assert.That(seen.Add((n.Map, (int)n.X, (int)n.Y)), n.Id + ": trùng ô với NPC khác");
                var m = Game.GetMap(n.Map);
                var path = PathFind.FindPath(m, m.Entry, new Pt(n.X, n.Y));
                Assert.Greater(path.Count, 0, n.Id + " đi tới được từ điểm vào " + n.Map);
                var last = path[path.Count - 1]; Assert.Less(Math.Abs(last.X - n.X) + Math.Abs(last.Y - n.Y), 1.5, n.Id + " tới sát chỗ đứng");
            }
        }

        [Test]
        public void CapNhanTheoServer()
        {
            // Nhân vật cấp 49 đã xong đoạn 2a: chưa nhận được việc của Bạch Doanh Doanh (script đòi cấp 50); lên 50 thì nhận được
            var c = Chars.NewChar("Thử", new NewLook { Species = "cao" }, BotConfig.DefaultBot(), Economy.SIM_EPOCH);
            var g = new Game(c, 7); c.Lvl = 49; c.Qdone.Add("tqc1"); c.Qdone.Add("tqc2");
            Assert.IsFalse(g.CanAccept("tqc3")); c.Lvl = 50; Assert.IsTrue(g.CanAccept("tqc3"));
            Assert.IsFalse(g.CanAccept("tqc4"), "phải xong việc trước");
            c.Qdone.Add("tqc3"); c.Lvl = 51; Assert.IsFalse(g.CanAccept("tqc4"), "Vũ Lăng sơn đòi trên cấp 51"); c.Lvl = 52; Assert.IsTrue(g.CanAccept("tqc4"));
            // Chuỗi chỉ mở sau tqc1 ở Trịnh Quán Chi; nhân vật cấp 9 chưa nhận được
            var c2 = Chars.NewChar("Thử", new NewLook { Species = "cao" }, BotConfig.DefaultBot(), Economy.SIM_EPOCH); var g2 = new Game(c2, 7);
            c2.Lvl = 9; Assert.IsFalse(g2.CanAccept("tqc1")); c2.Lvl = 10; Assert.IsTrue(g2.CanAccept("tqc1")); Assert.IsFalse(g2.CanAccept("tqc2"));
            Assert.That(g2.Offers(QuestsJx2TrinhQuanChi.TRINH).Exists(q => q.Id == "tqc1"));
        }

        /// <summary>
        /// Auto làm hai việc đầu (người giao, người cần gặp đứng trong thành Đại Lý): nhận, thu dược liệu, hạ thủ lĩnh, gặp người, trả. Từ tqc3
        /// người cần gặp đứng ngoài thành (Bạch Doanh Doanh, Tộc trưởng Miêu Lĩnh), auto chờ phần gặp NPC ngoài thành đang dựng ở vòng khác
        /// </summary>
        [Test]
        public void AutoLamHaiViecDau()
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot());
            var g = new Game(c, 7); Assert.IsTrue(g.TestBoost("vodang"));
            c.Bot.SectJobs = false; c.Bot.DailyJobs = false; c.Bot.DvJobs = false; c.Bot.LetterJobs = false; c.Bot.SideQuests = true;
            // Các việc JX2 khác coi như đã xong, để auto chỉ còn chuỗi này
            foreach (var q in QuestsJx2.QUESTS) if (!q.Id.StartsWith("tqc")) c.Qdone.Add(q.Id);
            g.Enter("jx400"); g.Refresh();
            var b = new LacKiem.Bot.Bot(g); b.Start(); double fame0 = c.Fame;
            for (int i = 0; i < 200000 && !c.Qdone.Contains("tqc2"); i++)
            {
                g.Tick(DT); b.Tick(DT); foreach (var e in g.Events) b.OnEvent(e); g.Events.Clear();
                if (!g.Dead) g.Player.Hp = g.Player.St.HpMax;
            }
            string state = " (đang: " + b.Status + "; việc: " + string.Join(" ", c.Quests.Keys().Select(k => k + "@" + c.Quests[k].Step)) + "; bỏ: " + string.Join(" ", b.Skipped) + ")";
            Assert.That(c.Qdone.Contains("tqc1") && c.Qdone.Contains("tqc2"), "auto phải xong tqc1, tqc2" + state);
            Assert.IsFalse(b.Skipped.Contains("tqc1") || b.Skipped.Contains("tqc2"), "auto không được bỏ việc" + state);
            Assert.AreEqual(8 + 20, c.Fame - fame0, 1e-9, "danh vọng hai việc đầu");
        }

        /// <summary>Đi hết chuỗi bằng lệnh công khai: nhận, gặp, chọn, đánh, thu, trả; danh vọng từng bước và lúc trả đúng số server</summary>
        [TestCase(QuestsJx2TrinhQuanChi.OPT_CHAN)]
        [TestCase(QuestsJx2TrinhQuanChi.OPT_NUI)]
        public void DiHetChuoi(string opt)
        {
            var c = Chars.NewChar("Thử", new NewLook { Species = "cao" }, BotConfig.DefaultBot(), Economy.SIM_EPOCH);
            var g = new Game(c, 7); Assert.IsTrue(g.TestBoost("vodang"));
            double fame0 = c.Fame;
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
                At(q.Giver); Assert.AreEqual("!", g.NpcMark(q.Giver), id + ": dấu ! ở người giao"); Assert.That(g.AcceptQuest(id), id + ": nhận ở " + q.Giver);
                for (int guard = 0; !g.QuestReady(id) && guard < 40; guard++)
                {
                    var st = c.Quests[id]; var s = g.Qstep(id); double step0 = st.Step, f0 = c.Fame; string w = id + " bước " + step0 + " (" + s.Kind + "): ";
                    switch (s.Kind)
                    {
                        case "talk":
                            Assert.AreEqual(s.Npc, g.QuestWhere(id).Npc, w + "Tới nơi chỉ tới người cần gặp");
                            At(s.Npc); Assert.That(g.NpcMark(s.Npc), Is.EqualTo("?"), w + "dấu ?"); Assert.That(g.Talk(s.Npc), Is.Not.Empty, w + "có lời");
                            break;
                        case "choose":
                            At(s.Npc); Assert.AreEqual("?", g.NpcMark(s.Npc)); Assert.That(g.ChoicesAt(s.Npc), Does.Contain(id));
                            Assert.IsNull(g.ChooseWhy(id, opt)); Assert.That(g.Choose(id, opt), w + "chọn " + opt); Assert.That(g.Picked(opt));
                            break;
                        case "kill":
                        case "collect":
                            Assert.That(g.StepOn(s), w + "bước thuộc nhánh đã chọn");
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
                        default: Assert.Fail(w + "kiểu bước lạ"); break;
                    }
                    Assert.That(st.Step > step0 || g.QuestReady(id), w + "qua bước");
                    Assert.AreEqual(s.Fame, c.Fame - f0, 1e-9, w + "danh vọng của bước");
                }
                Assert.That(g.QuestReady(id), id + ": xong mọi bước");
                At(Quests.ToOf(q)); double fq = c.Fame, xp0 = c.Xp, lv0 = c.Lvl; Assert.That(g.TurnIn(id), id + ": trả ở " + Quests.ToOf(q));
                Assert.AreEqual(q.FameFix ?? -1, c.Fame - fq, 1e-9, id + ": danh vọng lúc trả");
                Assert.That(c.Qdone.Contains(id)); Assert.That(c.Xp != xp0 || c.Lvl != lv0, id + ": có kinh nghiệm");
                Assert.AreEqual(FameOf(q), g.QuestFame(q), id + ": sổ nhiệm vụ cộng đúng danh vọng cả việc");
            }
            Assert.AreEqual(236, c.Fame - fame0, 1e-9, "đoạn 1 tới 6 cộng 236 danh vọng như server");
            // Nhánh không chọn ở Vũ Lăng sơn không đánh thêm bước nào
            string other = opt == QuestsJx2TrinhQuanChi.OPT_CHAN ? QuestsJx2TrinhQuanChi.OPT_NUI : QuestsJx2TrinhQuanChi.OPT_CHAN;
            Assert.IsFalse(g.Picked(other));
        }
    }
}
