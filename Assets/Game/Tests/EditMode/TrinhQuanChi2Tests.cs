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
    /// <summary>Chuỗi Trịnh Quán Chi đoạn 7 tới 13 của thế giới JX2 (Data/QuestsJx2TrinhQuanChi2.cs, docs/thiet-ke/nhiem-vu-trinh-quan-chi-2.md)</summary>
    public class TrinhQuanChi2Tests
    {
        const double DT = 0.05;
        bool jx2Was;
        [SetUp] public void Jx2() { jx2Was = World.JX2_ONLY; World.JX2_ONLY = true; }
        [TearDown] public void Restore() => World.JX2_ONLY = jx2Was;
        static readonly string[] IDS = { "tqc9", "tqc10", "tqc11", "tqc12", "tqc13", "tqc14", "tqc15", "tqc16", "tqc17", "tqc18", "tqc19" };
        /// <summary>Việc phải xong trước (tqc17 của Cao Thăng Tuyền mở song song với tqc13 khi xong món nợ, như server đòi biến 1312 = 6, 1313 = 5)</summary>
        static readonly string[] AFTER = { "tqc8", "tqc9", "tqc10", "tqc11", "tqc12", "tqc13", "tqc14", "tqc15", "tqc12", "tqc17", "tqc18" };
        /// <summary>Đoạn của server mà mỗi việc thuộc về</summary>
        static readonly int[] SEG = { 7, 8, 8, 9, 10, 10, 11, 11, 12, 13, 13 };
        /// <summary>Danh vọng từng đoạn theo server (Reputation_Award_List × 4), chưa kể lựa chọn từ chối ngân lượng ở đoạn 7</summary>
        static readonly double[] SEG_FAME = { 0, 0, 0, 0, 0, 0, 0, 32, 60, 36, 60, 84, 28, 144 };
        /// <summary>Kinh nghiệm từng việc theo server: Exp_Award_List × 2 cộng world_task_exp.ini [dali] trong đoạn</summary>
        static readonly double[] XP = { 405377, 744000, 557600, 1604340, 1321200, 888300, 1463750, 2738300, 1438210, 1525550, 5214400 };
        /// <summary>Cấp nhận: Đổng Già La đòi cấp 55 ở Bạch Thủy động, cấp 80 ở đoạn 13; các bước khác script không xét cấp</summary>
        static readonly double[] LVL = { 54, 55, 55, 55, 55, 55, 55, 55, 55, 80, 80 };

        static double FameOf(QuestDef q) => q.Fame + q.Steps.Sum(s => s.Fame);

        [Test]
        public void DuLieuChuoi()
        {
            double all = 0, xp = 0; var seg = new double[14]; int awards = 0;
            for (int i = 0; i < IDS.Length; i++)
            {
                var q = Quests.QUEST[IDS[i]]; Assert.IsNotNull(q, IDS[i]); string w = q.Id + ": ";
                Assert.AreEqual(AFTER[i], q.After, w + "nối sau việc trước");
                Assert.AreEqual(QuestsJx2TrinhQuanChi.ARC, q.Arc, w + "chung chuỗi với đoạn 1 tới 6"); Assert.AreEqual("arc", q.Line);
                Assert.That(World.QuestOpen(q), w + "làm được ở thế giới JX2"); Assert.That(QuestsJx2.QUESTS.Contains(q), w + "trong danh sách việc JX2");
                Assert.That(Points.FixedFame(q), w + "danh vọng cố định, không vào lượt chia");
                Assert.AreEqual(q.FameFix ?? -1, q.Fame, w + "danh vọng lúc trả là số server");
                Assert.AreEqual(LVL[i], q.Lvl, w + "cấp nhận");
                Assert.AreEqual(XP[i], q.Xp, w + "kinh nghiệm server"); Assert.AreEqual(0, q.Gold, w + "server tắt Earn của GivePlayerAward");
                Assert.IsNotNull(World.Npc(q.Giver), w + "người giao"); Assert.IsNotNull(World.Npc(Quests.ToOf(q)), w + "người nhận trả");
                foreach (var s in q.Steps)
                {
                    if (s.Kind == "talk" || s.Kind == "choose") { Assert.IsNotNull(World.Npc(s.Npc), w + s.Npc); continue; }
                    var m = World.MAP[s.Map]; Assert.IsNotNull(m, w + s.Map); string near = s.Kind == "kill" || s.Kind == "collect" ? s.Mob : s.Near;
                    Assert.That(m.Camps.Exists(cp => cp.Mob == near), w + "có bãi " + near + " ở " + s.Map);
                    if (s.Kind != "reach") Assert.IsNotNull(World.MOBS[s.Mob], w + s.Mob);
                }
                awards += (q.FameFix > 0 ? 1 : 0) + q.Steps.Count(s => s.Fame > 0);
                all += FameOf(q); xp += q.Xp; seg[SEG[i]] += FameOf(q);
            }
            Assert.AreEqual(20, awards, "20 lần GivePlayerAward có danh vọng");
            for (int k = 7; k <= 13; k++) Assert.AreEqual(SEG_FAME[k], seg[k], "đoạn " + k);
            Assert.AreEqual(QuestsJx2TrinhQuanChi2.FAME_TOTAL, all); Assert.AreEqual(444, all);
            Assert.AreEqual(QuestsJx2TrinhQuanChi2.XP_TOTAL, xp);
            // Lựa chọn ở Đổng Già La: nhận 250.000 đồng (Earn 250000) hay từ chối lấy 10 danh vọng (ModifyReputation(10)); cả chuỗi 454 như nghiên cứu
            var ch = Quests.QUEST["tqc9"].Steps.Last(); Assert.AreEqual("choose", ch.Kind); Assert.AreEqual(QuestsJx2TrinhQuanChi2.DONG, ch.Npc);
            Assert.AreEqual(250000, ch.Opts[0].Gold); Assert.AreEqual(0, ch.Opts[0].Fame);
            Assert.AreEqual(10, ch.Opts[1].Fame); Assert.AreEqual(0, ch.Opts[1].Gold);
            Assert.AreEqual(454, all + ch.Opts[1].Fame);
            // Đoạn 1 tới 6 vẫn theo luật chung, không đổi
            Assert.AreEqual(QuestsJx2TrinhQuanChi.FAME_TOTAL, QuestsJx2TrinhQuanChi.QUESTS.Sum(FameOf));
        }

        [Test]
        public void NpcDungDungChoDiToiDuoc()
        {
            var seen = new HashSet<(string, int, int)>();
            foreach (var n in World.NPCS) if (!QuestsJx2TrinhQuanChi2.NPCS.Contains(n)) seen.Add((n.Map, (int)n.X, (int)n.Y));
            foreach (var n in QuestsJx2TrinhQuanChi2.NPCS)
            {
                Assert.AreSame(n, World.Npc(n.Id), n.Id + " có trong World.NPCS"); Assert.That(QuestsJx2.IsNpc(n.Id), n.Id + " không nhận thư sư môn");
                Assert.AreEqual(Jx2Npcs.BP_LDD, n.Look.Model, n.Id + ": model 大理二皇子 đã nhập");
                Assert.That(seen.Add((n.Map, (int)n.X, (int)n.Y)), n.Id + ": trùng ô với NPC khác");
                var m = Game.GetMap(n.Map);
                var path = PathFind.FindPath(m, m.Entry, new Pt(n.X, n.Y));
                Assert.Greater(path.Count, 0, n.Id + " đi tới được từ điểm vào " + n.Map);
                var last = path[path.Count - 1]; Assert.Less(Math.Abs(last.X - n.X) + Math.Abs(last.Y - n.Y), 1.5, n.Id + " tới sát chỗ đứng");
            }
        }

        [Test]
        public void CapNhanVaNhanhSongSong()
        {
            var c = Chars.NewChar("Thử", new NewLook { Species = "cao" }, BotConfig.DefaultBot(), Economy.SIM_EPOCH);
            var g = new Game(c, 7); c.Lvl = 54;
            for (int i = 1; i <= 8; i++) c.Qdone.Add("tqc" + i);
            Assert.IsTrue(g.CanAccept("tqc9")); Assert.That(g.Offers(QuestsJx2TrinhQuanChi2.DONG).Exists(q => q.Id == "tqc9"), "Đổng Già La giao việc sau Phụng Hoàng Linh");
            c.Qdone.Add("tqc9"); Assert.IsFalse(g.CanAccept("tqc10"), "Bạch Thủy động đòi cấp 55"); c.Lvl = 55; Assert.IsTrue(g.CanAccept("tqc10"));
            c.Qdone.Add("tqc10"); c.Qdone.Add("tqc11"); c.Qdone.Add("tqc12");
            // Xong món nợ: Trịnh Quán Chi (Long Nhãn động) và Cao Thăng Tuyền (chiến thư) cùng mở
            Assert.IsTrue(g.CanAccept("tqc13")); Assert.IsTrue(g.CanAccept("tqc17"));
            c.Qdone.Add("tqc17"); c.Lvl = 79; Assert.IsFalse(g.CanAccept("tqc18"), "đoạn 13 đòi cấp 80"); c.Lvl = 80; Assert.IsTrue(g.CanAccept("tqc18"));
        }

        /// <summary>Đi hết chuỗi bằng lệnh công khai: nhận, gặp, tới nơi, chọn, đánh, thu, trả; danh vọng, kinh nghiệm, tiền đúng số server</summary>
        [TestCase(QuestsJx2TrinhQuanChi2.OPT_BAC)]
        [TestCase(QuestsJx2TrinhQuanChi2.OPT_TU)]
        public void DiHetChuoi(string opt)
        {
            var c = Chars.NewChar("Thử", new NewLook { Species = "cao" }, BotConfig.DefaultBot(), Economy.SIM_EPOCH);
            var g = new Game(c, 7); Assert.IsTrue(g.TestBoost("vodang"));
            for (int i = 1; i <= 8; i++) c.Qdone.Add("tqc" + i);
            double fame0 = c.Fame, money0 = c.Money;
            void Step(int n = 1) { for (int i = 0; i < n; i++) { g.Tick(DT); g.Events.Clear(); } }
            void Heal() { g.Player.Hp = g.Player.St.HpMax; g.Player.Mp = g.Player.St.MpMax; }
            void Go(double x, double y) { g.Stop(); g.Player.X = g.Player.Px = x; g.Player.Y = g.Player.Py = y; g.Player.Path.Clear(); }
            void At(string npc)
            {
                var n = World.Npc(npc); if (g.Map.Def.Id != n.Map) g.Enter(n.Map);
                Go(n.X, n.Y + 1); Assert.That(g.NearNpc(npc), "đứng sát " + npc);
            }
            void Kill(Actor m)
            {
                var p = g.Player; p.X = p.Px = m.X + 1; p.Y = p.Py = m.Y; p.Path.Clear(); m.Hp = 1; Heal(); g.Attack(m.Id);
                for (int i = 0; i < 400 && m.Hp > 0 && !g.Dead; i++) Step();
                Assert.IsFalse(g.Dead, "chết khi đánh " + m.Name); g.Stop();
            }
            foreach (var id in IDS)
            {
                var q = Quests.QUEST[id];
                if (q.Lvl > c.Lvl) { c.Lvl = q.Lvl; c.Xp = 0; g.Refresh(); }
                At(q.Giver); Assert.AreEqual("!", g.NpcMark(q.Giver), id + ": dấu ! ở người giao"); Assert.That(g.AcceptQuest(id), id + ": nhận ở " + q.Giver);
                for (int guard = 0; !g.QuestReady(id) && guard < 40; guard++)
                {
                    var st = c.Quests[id]; var s = g.Qstep(id); double step0 = st.Step, f0 = c.Fame, m0 = c.Money; string w = id + " bước " + step0 + " (" + s.Kind + "): ";
                    switch (s.Kind)
                    {
                        case "talk":
                            Assert.AreEqual(s.Npc, g.QuestWhere(id).Npc, w + "Tới nơi chỉ tới người cần gặp");
                            At(s.Npc); Assert.That(g.NpcMark(s.Npc), Is.EqualTo("?"), w + "dấu ?"); Assert.That(g.Talk(s.Npc), Is.Not.Empty, w + "có lời");
                            break;
                        case "choose":
                            At(s.Npc); Assert.AreEqual("?", g.NpcMark(s.Npc)); Assert.That(g.ChoicesAt(s.Npc), Does.Contain(id));
                            Assert.IsNull(g.ChooseWhy(id, opt)); Assert.That(g.Choose(id, opt), w + "chọn " + opt); Assert.That(g.Picked(opt));
                            var o = s.Opts.Find(x => x.Id == opt);
                            Assert.AreEqual(o.Gold, c.Money - m0, 1e-9, w + "tiền của lựa chọn"); Assert.AreEqual(o.Fame, c.Fame - f0, 1e-9, w + "danh vọng của lựa chọn");
                            f0 += o.Fame;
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
                        case "reach":
                            if (g.Map.Def.Id != s.Map) g.Enter(s.Map);
                            var r = g.Qobjs.Find(x => x.Quest == id && x.Kind == "reach"); Assert.IsNotNull(r, w + "có chỗ cần tới");
                            Go(r.X, r.Y); Step(20);
                            break;
                        case "elite":
                            if (g.Map.Def.Id != s.Map) g.Enter(s.Map);
                            var e = g.Qobjs.Find(x => x.Quest == id && x.Kind == "elite"); Assert.IsNotNull(e, w + "có chỗ thủ lĩnh hiện");
                            Go(e.X, e.Y + 2); Step(3);
                            var b = g.Mobs.Find(x => x.Id == e.Mob && x.Hp > 0); Assert.IsNotNull(b, w + s.Obj + " hiện ra"); Assert.AreEqual(s.Obj, b.Name);
                            var camp = World.MAP[s.Map].Camps.Find(cp => cp.Mob == s.Mob);
                            Assert.AreEqual((camp != null ? camp.Lvl : c.Lvl) + 2, b.Lvl, w + "cấp thủ lĩnh");
                            Kill(b);
                            break;
                        default: Assert.Fail(w + "kiểu bước lạ"); break;
                    }
                    Assert.That(st.Step > step0 || g.QuestReady(id), w + "qua bước");
                    Assert.AreEqual(s.Fame, c.Fame - f0, 1e-9, w + "danh vọng của bước");
                }
                Assert.That(g.QuestReady(id), id + ": xong mọi bước");
                At(Quests.ToOf(q)); double fq = c.Fame, mq = c.Money; Assert.That(g.TurnIn(id), id + ": trả ở " + Quests.ToOf(q));
                Assert.AreEqual(q.FameFix ?? -1, c.Fame - fq, 1e-9, id + ": danh vọng lúc trả"); Assert.AreEqual(0, c.Money - mq, 1e-9, id + ": không có tiền khi trả");
                double optF = id == "tqc9" && opt == QuestsJx2TrinhQuanChi2.OPT_TU ? QuestsJx2TrinhQuanChi2.FAME_OPT : 0;
                Assert.That(c.Qdone.Contains(id)); Assert.AreEqual(FameOf(q) + optF, g.QuestFame(q), 1e-9, id + ": sổ nhiệm vụ cộng đúng danh vọng cả việc");
            }
            bool tu = opt == QuestsJx2TrinhQuanChi2.OPT_TU;
            Assert.AreEqual(tu ? 454 : 444, c.Fame - fame0, 1e-9, "đoạn 7 tới 13 cộng 444 danh vọng, từ chối ngân lượng thêm 10");
            // Tiền: chỉ lựa chọn nhận ngân lượng (đã so ở bước chọn), lúc trả không có; quái hạ trong lúc làm rơi tiền nên không so tổng
            Assert.GreaterOrEqual(c.Money - money0, tu ? 0 : 250000, "lựa chọn nhận ngân lượng có 250.000 đồng");
        }

        /// <summary>Kinh nghiệm lúc trả đúng số server (GainXp nhân XpMul của game; đặt 1 để so)</summary>
        [Test]
        public void KinhNghiemLucTra()
        {
            var c = Chars.NewChar("Thử", new NewLook { Species = "cao" }, BotConfig.DefaultBot(), Economy.SIM_EPOCH);
            var g = new Game(c, 7); c.Lvl = 55; g.SetXpMul(1); g.Refresh();
            for (int i = 1; i <= 10; i++) c.Qdone.Add("tqc" + i);
            var n = World.Npc(QuestsJx2TrinhQuanChi2.DONG); g.Enter(n.Map); g.Player.X = g.Player.Px = n.X; g.Player.Y = g.Player.Py = n.Y + 1;
            Assert.That(g.AcceptQuest("tqc11"));
            c.Quests["tqc11"].Step = Quests.QUEST["tqc11"].Steps.Count;   // coi như đã hạ Dạ Xoa
            double xp0 = c.Xp; Assert.That(g.TurnIn("tqc11"));
            Assert.AreEqual(557600, c.Xp - xp0, 1e-6, "Level_61 xn_step_1 × 2 cộng cihuoyecha");
        }
    }
}
