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
    /// <summary>Chuỗi cốt truyện Thiên Môn Trận của thế giới JX2 (Data/QuestsJx2ThienMonTran.cs, docs/thiet-ke/nhiem-vu-jx2.md mục 11)</summary>
    public class ThienMonTranTests
    {
        const double DT = 0.05;
        bool jx2Was;
        [SetUp] public void Jx2() { jx2Was = World.JX2_ONLY; World.JX2_ONLY = true; }
        [TearDown] public void Restore() => World.JX2_ONLY = jx2Was;
        static readonly string[] IDS = Enumerable.Range(1, 20).Select(i => "tmt" + i).ToArray();
        /// <summary>
        /// Danh vọng server từng việc (ModifyReputation của các NPC, bước 0 tới 141): tmt1 gồm 4 ở Tiểu nhị (khai ở bước gặp Nhân sĩ giang hồ) và 10
        /// lúc trả; tmt18 là 25 ở lựa chọn Liêu hay 25 ở Dương Nghiệp (nhánh Tống)
        /// </summary>
        static readonly double[] FAME = { 14, 15, 15, 12, 12, 0, 18, 15, 12, 15, 15, 10, 20, 15, 18, 0, 25, 25, 0, 0 };
        /// <summary>Kinh nghiệm server từng việc: world_task_exp.ini [tianmenzhen] (ModifyExp 1.000 ở Nhân sĩ giang hồ)</summary>
        static readonly double[] XP = { 1000, 1216000, 405080, 1216000, 405080, 658540, 1976000, 658540, 1824000, 608000, 608000, 608000, 1710000, 570000, 570000, 608000, 1140000, 720000, 450000, 850000 };
        /// <summary>Tiền server từng việc (Earn còn bật)</summary>
        static readonly double[] GOLD = { 800, 1000, 0, 0, 1000, 0, 0, 1200, 1000, 1000, 1000, 1000, 0, 0, 0, 0, 0, 0, 0, 0 };

        static double FameOf(QuestDef q, string opt) =>
            q.Fame + q.Steps.Where(s => s.If == null || s.If == opt).Sum(s => s.Fame) + q.Steps.Where(s => s.Opts != null).SelectMany(s => s.Opts).Where(o => o.Id == opt).Sum(o => o.Fame);

        [Test]
        public void DuLieuChuoi()
        {
            string prev = null; double tong = 0, lieu = 0, xp = 0;
            for (int i = 0; i < IDS.Length; i++)
            {
                var q = Quests.QUEST[IDS[i]]; Assert.IsNotNull(q, IDS[i]); string w = q.Id + ": ";
                Assert.AreEqual(prev, q.After, w + "nối sau việc trước"); prev = q.Id;
                Assert.AreEqual(QuestsJx2ThienMonTran.ARC, q.Arc); Assert.AreEqual("arc", q.Line); Assert.That(World.QuestOpen(q), w + "làm được ở thế giới JX2");
                Assert.That(QuestsJx2.QUESTS.Contains(q), w + "trong danh sách việc JX2");
                Assert.That(Points.FixedFame(q), w + "danh vọng cố định, không vào lượt chia");
                Assert.AreEqual(q.FameFix ?? -1, q.Fame, w + "danh vọng lúc trả là số server");
                Assert.AreEqual(15, q.Lvl, w + "cấp nhận 15 như Tiểu nhị (server chỉ xét cấp ở bước đầu)");
                Assert.AreEqual(XP[i], q.Xp, w + "kinh nghiệm theo world_task_exp.ini"); Assert.AreEqual(GOLD[i], q.Gold, w + "tiền theo Earn của server");
                Assert.IsNotNull(World.Npc(q.Giver), w + "người giao"); Assert.IsNotNull(World.Npc(Quests.ToOf(q)), w + "người nhận trả");
                foreach (var s in q.Steps)
                {
                    if (s.Kind == "talk" || s.Kind == "choose") { Assert.IsNotNull(World.Npc(s.Npc), w + s.Npc); continue; }
                    if (s.Kind == "battle") continue;
                    var m = World.MAP[s.Map]; Assert.IsNotNull(m, w + s.Map); Assert.IsNotNull(World.MOBS[s.Mob], w + s.Mob);
                    Assert.That(m.Camps.Exists(cp => cp.Mob == s.Mob), w + "có bãi " + s.Mob + " ở " + s.Map);
                }
                Assert.AreEqual(FAME[i], FameOf(q, QuestsJx2ThienMonTran.OPT_TONG), w + "danh vọng nhánh Tống");
                Assert.AreEqual(FAME[i], FameOf(q, QuestsJx2ThienMonTran.OPT_LIEU), w + "danh vọng nhánh Liêu");
                tong += FameOf(q, QuestsJx2ThienMonTran.OPT_TONG); lieu += FameOf(q, QuestsJx2ThienMonTran.OPT_LIEU); xp += q.Xp;
            }
            Assert.AreEqual(QuestsJx2ThienMonTran.FAME_TOTAL, tong); Assert.AreEqual(256, tong); Assert.AreEqual(256, lieu);
            Assert.AreEqual(QuestsJx2ThienMonTran.XP_TOTAL, xp);
            // Bước 120: hai lựa chọn gắn phe chiến trường, bước về Dương Nghiệp chỉ ở nhánh Tống; bước 137 thắng trận chiến trường
            var ch = Quests.QUEST["tmt18"].Steps[0]; Assert.AreEqual("choose", ch.Kind);
            Assert.AreEqual(new[] { Points.SIDE_TONG, Points.SIDE_LIEU }, ch.Opts.Select(o => o.Side).ToArray());
            Assert.AreEqual(QuestsJx2ThienMonTran.OPT_TONG, Quests.QUEST["tmt18"].Steps[1].If);
            Assert.AreEqual("battle", Quests.QUEST["tmt19"].Steps[0].Kind);
        }

        [Test]
        public void DanhVongViecCuKhongDoi()
        {
            var src = Quests.QUESTS.Where(q => !Points.FixedFame(q)).ToList();
            var cl = src.Select(q => new QuestDef { Id = q.Id, Lvl = q.Lvl, Steps = new List<QuestStep>() }).ToList();
            Points.SplitQuestFame(cl);
            for (int i = 0; i < src.Count; i++) Assert.AreEqual(src[i].Fame, cl[i].Fame, src[i].Id);
            foreach (var id in IDS) Assert.That(src.All(q => q.Id != id), id + " không vào lượt chia");
            var old = new[] { "tt1", "tt2", "tt3", "tt4", "tt5", "tt6", "tt7", "b1", "b2", "v1", "v2", "v3", "v4", "v5", "k1", "k2", "k3", "k4", "k5", "k6", "k7", "k8", "k9" };
            Assert.AreEqual(450, old.Sum(id => Quests.QUEST[id].Fame), "23 việc JX2 cũ vẫn cộng 450");
        }

        [Test]
        public void NpcDungDungChoDiToiDuoc()
        {
            var seen = new HashSet<(string, int, int)>();
            foreach (var n in World.NPCS) if (!QuestsJx2ThienMonTran.NPCS.Contains(n)) seen.Add((n.Map, (int)n.X, (int)n.Y));
            foreach (var n in QuestsJx2ThienMonTran.NPCS)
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
        public void MoChuoiOTieuNhi()
        {
            var c = Chars.NewChar("Thử", new NewLook { Species = "cao" }, BotConfig.DefaultBot(), Economy.SIM_EPOCH); var g = new Game(c, 7);
            c.Lvl = 14; Assert.IsFalse(g.CanAccept("tmt1"), "Tiểu nhị chỉ kể cho người từ cấp 15"); c.Lvl = 15; Assert.IsTrue(g.CanAccept("tmt1"));
            Assert.IsFalse(g.CanAccept("tmt2"), "phải xong việc trước");
            Assert.That(g.Offers(QuestsJx2ThienMonTran.TIEU_NHI).Exists(q => q.Id == "tmt1"));
        }

        /// <summary>
        /// Đi hết chuỗi bằng lệnh công khai, phe chiến trường có sẵn: nhận, gặp, thu, chọn phe, thắng trận, hạ Gia Luật Bảo Đồ, trả; danh vọng từng
        /// bước, lựa chọn và lúc trả đúng số server
        /// </summary>
        [TestCase("tong")]
        [TestCase("lieu")]
        public void DiHetChuoi(string side)
        {
            var c = Chars.NewChar("Thử", new NewLook { Species = "cao" }, BotConfig.DefaultBot(), Economy.SIM_EPOCH);
            var g = new Game(c, 7); Assert.IsTrue(g.TestBoost("vodang")); c.Side = side;
            string opt = side == Points.SIDE_TONG ? QuestsJx2ThienMonTran.OPT_TONG : QuestsJx2ThienMonTran.OPT_LIEU;
            string other = side == Points.SIDE_TONG ? QuestsJx2ThienMonTran.OPT_LIEU : QuestsJx2ThienMonTran.OPT_TONG;
            double fame0 = c.Fame;
            void Step(int n = 1) { for (int i = 0; i < n; i++) { g.Tick(DT); g.Events.Clear(); } }
            void Heal() { g.Player.Hp = g.Player.St.HpMax; g.Player.Mp = g.Player.St.MpMax; }
            void At(string npc)
            {
                var n = World.Npc(npc); if (g.Map.Def.Id != n.Map) g.Enter(n.Map);
                g.Stop(); g.Player.X = g.Player.Px = n.X; g.Player.Y = g.Player.Py = n.Y + 1; g.Player.Path.Clear();
                Assert.That(g.NearNpc(npc), "đứng sát " + npc);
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
                At(q.Giver); Assert.AreEqual("!", g.NpcMark(q.Giver), id + ": dấu ! ở người giao"); Assert.That(g.AcceptQuest(id), id + ": nhận ở " + q.Giver);
                for (int guard = 0; !g.QuestReady(id) && guard < 40; guard++)
                {
                    var st = c.Quests[id]; var s = g.Qstep(id); double step0 = st.Step, f0 = c.Fame; string w = id + " bước " + step0 + " (" + s.Kind + "): ";
                    double want = s.Fame;
                    switch (s.Kind)
                    {
                        case "talk":
                            Assert.AreEqual(s.Npc, g.QuestWhere(id).Npc, w + "Tới nơi chỉ tới người cần gặp");
                            At(s.Npc); Assert.That(g.NpcMark(s.Npc), Is.EqualTo("?"), w + "dấu ?"); Assert.That(g.Talk(s.Npc), Is.Not.Empty, w + "có lời");
                            break;
                        case "choose":
                            At(s.Npc); Assert.AreEqual("?", g.NpcMark(s.Npc)); Assert.That(g.ChoicesAt(s.Npc), Does.Contain(id));
                            Assert.IsNotNull(g.ChooseWhy(id, other), w + "phe khác không chọn được"); Assert.IsFalse(g.Choose(id, other));
                            Assert.IsNull(g.ChooseWhy(id, opt)); Assert.That(g.Choose(id, opt), w + "chọn " + opt); Assert.That(g.Picked(opt));
                            want = s.Opts.Find(o => o.Id == opt).Fame;
                            break;
                        case "collect":
                            Assert.That(g.StepOn(s), w + "bước thuộc nhánh đã chọn");
                            if (g.Map.Def.Id != s.Map) g.Enter(s.Map);
                            st.N = s.Need - 1;   // còn một món: hạ thật tới khi qua bước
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
                        case "battle":
                            // Bước 137: thắng một trận Thiên Môn Trận (phe mình đạt 1.000 điểm) báo danh ở Quách Quân Bằng; trận Nhạn Môn Quan không tính
                            Assert.AreEqual(ThienMonTran.MAP, s.Map, w + "bước thắng trận là Thiên Môn Trận");
                            Assert.AreEqual(ThienMonTran.SIGNUP, g.QuestWhere(id).Npc, w + "Tới nơi chỉ tới Quách Quân Bằng");
                            At(ChienTruong.SignupOf(side)); Battle(g, true); Assert.AreEqual(0, c.Quests[id].N, w + "thắng Nhạn Môn Quan không tính");
                            At(ThienMonTran.SIGNUP); Tmt(g, false); Assert.AreEqual(0, c.Quests[id].N, w + "hòa chưa đủ 1.000 điểm không tính"); Assert.IsFalse(g.QuestReady(id));
                            At(ThienMonTran.SIGNUP); Tmt(g, true);
                            Assert.That(g.QuestReady(id), w + "thắng một trận chiến trường Nhạn Môn Quan là xong bước 137");
                            break;
                        default: Assert.Fail(w + "kiểu bước lạ"); break;
                    }
                    Assert.That(c.Quests[id] == null || c.Quests[id].Step > step0 || g.QuestReady(id), w + "qua bước");
                    Assert.AreEqual(want, c.Fame - f0, 1e-9, w + "danh vọng của bước");
                }
                Assert.That(g.QuestReady(id), id + ": xong mọi bước");
                At(Quests.ToOf(q)); double fq = c.Fame, xp0 = c.Xp, lv0 = c.Lvl; Assert.That(g.TurnIn(id), id + ": trả ở " + Quests.ToOf(q));
                Assert.AreEqual(q.FameFix ?? -1, c.Fame - fq, 1e-9, id + ": danh vọng lúc trả");
                Assert.That(c.Qdone.Contains(id)); Assert.That(c.Xp != xp0 || c.Lvl != lv0, id + ": có kinh nghiệm");
                Assert.AreEqual(FameOf(q, opt), g.QuestFame(q), id + ": sổ nhiệm vụ cộng đúng danh vọng cả việc");
            }
            Assert.AreEqual(256, c.Fame - fame0, 1e-9, "Thiên Môn Trận cộng 256 danh vọng như server");
            Assert.IsFalse(g.Picked(other)); Assert.AreEqual(side, c.Side, "phe chiến trường giữ nguyên");
        }

        /// <summary>
        /// Auto làm hai việc đầu (người giao, người gặp, người trả đứng trong thành Biện Kinh): nhận, gặp, thu đuôi hổ, quan phục, trả. Từ tmt3 người
        /// nhận trả đứng ngoài thành (Nhạn Môn quan), auto bỏ qua tới khi có phần gặp NPC ngoài thành
        /// </summary>
        [Test]
        public void AutoLamHaiViecDau()
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot());
            var g = new Game(c, 7); Assert.IsTrue(g.TestBoost("vodang"));
            c.Bot.SectJobs = false; c.Bot.DailyJobs = false; c.Bot.DvJobs = false; c.Bot.LetterJobs = false; c.Bot.SideQuests = true;
            foreach (var q in QuestsJx2.QUESTS) if (!q.Id.StartsWith("tmt")) c.Qdone.Add(q.Id);
            g.Enter("jx200"); g.Refresh();
            var b = new LacKiem.Bot.Bot(g); b.Start(); double fame0 = c.Fame;
            for (int i = 0; i < 200000 && !c.Qdone.Contains("tmt2"); i++)
            {
                g.Tick(DT); b.Tick(DT); foreach (var e in g.Events) b.OnEvent(e); g.Events.Clear();
                if (!g.Dead) g.Player.Hp = g.Player.St.HpMax;
            }
            string state = " (đang: " + b.Status + "; việc: " + string.Join(" ", c.Quests.Keys().Select(k => k + "@" + c.Quests[k].Step)) + "; bỏ: " + string.Join(" ", b.Skipped) + ")";
            Assert.That(c.Qdone.Contains("tmt1") && c.Qdone.Contains("tmt2"), "auto phải xong tmt1, tmt2" + state);
            Assert.AreEqual(4 + 10 + 15, c.Fame - fame0, 1e-9, "danh vọng hai việc đầu" + state);
        }

        /// <summary>
        /// Báo danh Thiên Môn Trận ở Quách Quân Bằng (đang đứng cạnh) lúc khung giờ mở, đủ cấp, đủ tiền; win: phe mình đạt 1.000 điểm, không thì
        /// hết 40 phút hòa với 900 điểm
        /// </summary>
        static void Tmt(Game g, bool win)
        {
            var c = g.C; if (c.Lvl < ThienMonTran.LVL) c.Lvl = ThienMonTran.LVL; g.Refresh();
            c.Epoch += ThienMonTran.SecToOpen(c.Epoch) * 1000 + 60e3; c.Money += TrangBiBo.Money(ThienMonTran.FEE_VANG);
            if (g.TmtTurns() <= 0) c.Epoch += 24 * 3600e3;
            Assert.IsTrue(g.TmtSignUp(ThienMonTran.SIGNUP), g.TmtSignUpWhy(ThienMonTran.SIGNUP));
            g.Bf.Phase = "fight"; g.Bf.T = win ? 0 : ThienMonTran.FIGHT; g.Bf.PubMine = win ? ThienMonTran.WIN_PT : 900; g.Bf.Tmt.Tick = ThienMonTran.PT_TICK;
            g.Tick(DT); g.Events.Clear(); Assert.IsNull(g.Bf, "trận phải kết thúc");
        }

        /// <summary>Vào trận rồi cho hết giờ ngay với điểm hai phe đặt sẵn (win: phe mình hơn điểm), như NhiemVuNenTests</summary>
        static void Battle(Game g, bool win)
        {
            Assert.IsTrue(g.EnterBattle(), g.BattleWhy());
            g.Bf.Phase = "fight"; g.Bf.T = ChienTruong.FIGHT; g.Bf.PubMine = win ? 500 : 0; g.Bf.PubTheirs = win ? 0 : 500;
            g.Tick(DT); g.Events.Clear(); Assert.IsNull(g.Bf, "trận phải kết thúc");
        }
    }
}
