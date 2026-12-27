using System;
using System.Collections.Generic;
using System.Linq;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Save;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    /// <summary>
    /// Chuỗi Hạ Hầu Cầm ở Dương Châu (Data/QuestsJx2HaHauCam.cs, docs/thiet-ke/nhiem-vu-jx2.md mục 10): dữ liệu theo server (kinh nghiệm, danh vọng
    /// từng lần trả), đi hết chuỗi bằng lệnh công khai, NPC đứng ô đi tới được, bước hạ quái, điều tra, thủ lĩnh; k5 tới k9 theo người giao của
    /// server mà save đang làm dở vẫn trả được; auto làm việc đầu qua khung gặp NPC ngoài thành
    /// </summary>
    public class HaHauCamTests
    {
        const double DT = 0.05;
        [SetUp] public void Jx2() => World.JX2_ONLY = true;
        [TearDown] public void Legacy() => World.JX2_ONLY = false;

        /// <summary>Id theo thứ tự trong QuestsJx2HaHauCam.QUESTS</summary>
        static readonly string[] IDS = new[] { "v6" }.Concat(Enumerable.Range(1, 39).Select(i => "hh" + i)).ToArray();
        /// <summary>Danh vọng server từng lần trả (Reputation_Award_List × 4 của task_award.lua); hh37 gộp hai lần Level_50 normal</summary>
        static readonly double[] FAME = { 20, 20, 4, 4, 4, 20, 4, 20, 4, 20, 4, 4, 20, 4, 4, 4, 20, 4, 4, 20, 4, 8, 24, 24, 8, 8, 24, 8, 24, 24, 24, 24, 24, 36, 12, 12, 28, 40, 20, 36 };
        /// <summary>Kinh nghiệm server từng lần trả: Exp_Award_List × 2 cộng world_task_exp.ini [yangzhou_xiahouqin] (v6, hh1 không có khóa riêng)</summary>
        static readonly double[] XP = { 1666, 1666, 10802, 10802, 10802, 12576, 17999, 21199, 26029, 31797, 26029, 26029, 31797, 30614, 30614, 30614, 40223, 30614,
            30614, 40218, 35227, 40221, 52373, 96473, 61384, 61384, 96473, 61384, 96473, 96473, 66440, 96473, 96473, 174902, 87359, 87359, 150583, 203902, 101951, 174902 };
        /// <summary>Việc đứng trước theo server: nhánh một, hai mở khi lục được thi thể Lôi Thắng (hh14), nhánh ba mở ở Đường Xuân (hh22), nhánh bốn
        /// không có việc trước</summary>
        static readonly Dictionary<string, string> AFTER = new Dictionary<string, string> { ["v6"] = "v5", ["hh1"] = "k5", ["hh20"] = "hh14", ["hh21"] = "hh14", ["hh23"] = "hh22", ["hh34"] = "hh33", ["hh37"] = null };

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
            var qs = QuestsJx2HaHauCam.QUESTS;
            Assert.AreEqual(IDS.Length, qs.Count); Assert.AreEqual(FAME.Length, qs.Count); Assert.AreEqual(XP.Length, qs.Count);
            Assert.AreEqual(QuestsJx2HaHauCam.FAME_TOTAL, FAME.Sum(), "cả chuỗi 620 danh vọng, chưa tính 10 điểm nói thật"); Assert.AreEqual(2400913, XP.Sum());
            for (int i = 0; i < qs.Count; i++)
            {
                var q = qs[i]; string id = IDS[i];
                Assert.AreEqual(id, q.Id); Assert.AreSame(q, Quests.QUEST[id]); CollectionAssert.Contains(Quests.QUESTS, q);
                string after = AFTER.TryGetValue(id, out var a) ? a : IDS[i - 1];
                Assert.AreEqual(after, q.After, id + ": việc đứng trước");
                Assert.AreEqual("arc", q.Line); Assert.AreEqual(i < 2 ? QuestsJx2.ARC1 : QuestsJx2HaHauCam.ARC, q.Arc, id + ": chuỗi");
                Assert.AreEqual(FAME[i], q.FameFix, id + ": danh vọng server"); Assert.AreEqual(FAME[i], q.Fame, id + ": không bị lượt chia đổi số");
                Assert.IsTrue(Points.FixedFame(q), id + ": danh vọng cố định");
                Assert.AreEqual(XP[i], q.Xp, id + ": kinh nghiệm server"); Assert.AreEqual(0, q.Gold, id + ": server không cho tiền");
                Assert.IsTrue(World.QuestOpen(q), id + ": mở ở thế giới JX2");
                Assert.IsNotNull(World.Npc(q.Giver), id + " người giao"); Assert.IsNotNull(World.Npc(Quests.ToOf(q)), id + " người nhận trả");
                Assert.IsFalse(string.IsNullOrEmpty(q.Text) || string.IsNullOrEmpty(q.Done), id + ": có lời giao, lời trả");
                foreach (var s in q.Steps)
                {
                    if (s.Kind == "talk" || s.Kind == "give" || s.Kind == "choose") { Assert.IsNotNull(World.Npc(s.Npc), id + " gặp " + s.Npc); }
                    if (s.Kind == "give") CollectionAssert.Contains(Shops.NGU_CAC_QUEST, s.Item, id + ": món kỹ năng sống bán ở Ngự Các khóa");
                    if (s.Kind == "talk" || s.Kind == "give" || s.Kind == "choose") continue;
                    Assert.IsTrue(World.MAP.Has(s.Map) && World.Open(s.Map), id + " map " + s.Map);
                    var m = World.MAP[s.Map];
                    if (s.Kind == "kill" || s.Kind == "collect") Assert.IsTrue(m.Camps.Exists(x => x.Mob == s.Mob), id + " bãi " + s.Mob + " ở " + s.Map);
                    if (s.Kind == "elite") { Assert.IsNotNull(World.MOBS[s.Mob], id + " khuôn thủ lĩnh"); Assert.IsTrue(m.Camps.Exists(x => x.Mob == s.Near), id + " thủ lĩnh hiện quanh bãi " + s.Near); }
                    if (s.Kind == "interact") Assert.IsTrue(m.Camps.Exists(x => x.Mob == s.Near), id + " chỗ đặt vật quanh bãi " + s.Near);
                }
            }
            // 23 việc JX2 đã có giữ số danh vọng chia như trước (cộng 450)
            var old = QuestsJx2.QUESTS.Where(q => !Points.FixedFame(q)).ToList();
            Assert.AreEqual(23, old.Count); Assert.AreEqual(450, old.Sum(q => q.Fame), "23 việc cũ");
            CollectionAssert.IsSubsetOf(qs, QuestsJx2.QUESTS, "nối vào cuối QuestsJx2.QUESTS");
            // Nói thật với Viễn Tinh cộng thêm 10 danh vọng ở lựa chọn (QuestOpt.Fame), gạt cô ta thì không
            var ch = Quests.QUEST["hh39"].Steps.Find(s => s.Kind == "choose");
            Assert.AreEqual(QuestsJx2HaHauCam.OPT_THAT, ch.Opts[0].Id); Assert.AreEqual(10, ch.Opts[0].Fame); Assert.AreEqual(0, ch.Opts[1].Fame);
            // Hỏa Kỳ Lân: khuôn không có bãi ở Lưỡng Thủy động 2, nên hiện quanh bãi Xi Hỏa giáo đồ theo cấp nhân vật
            var kl = Quests.QUEST["hh33"].Steps[0]; Assert.IsFalse(World.MAP[kl.Map].Camps.Exists(x => x.Mob == kl.Mob));
        }

        [Test]
        public void NpcDungODiToiDuoc()
        {
            var g = NewGame(60);
            Assert.AreEqual(8, QuestsJx2HaHauCam.NPCS.Count);
            foreach (var n in QuestsJx2HaHauCam.NPCS)
            {
                Assert.AreSame(n, World.Npc(n.Id), n.Id); Assert.IsTrue(QuestsJx2.IsNpc(n.Id), n.Id + ": không nhận thư sư môn");
                StringAssert.StartsWith("jx2:", n.Look.Model);
                var jx = Jx2Maps.ALL[n.Map]; var blk = jx.Block();
                Assert.AreEqual(0, blk[(int)n.Y * jx.N + (int)n.X], n.Id + " đứng trên ô chặn");
                Assert.AreEqual(1, World.NpcsOf(n.Map).Count(o => (int)o.X == (int)n.X && (int)o.Y == (int)n.Y), n.Id + " chung ô");
                g.Enter(n.Map); g.Events.Clear();
                if (g.Map.Entry != null && !g.Town) Assert.That(PathFind.FindPath(g.Map, g.Map.Entry, new Pt(n.X, n.Y)).Count, Is.GreaterThan(0), n.Id + ": đi tới được từ cửa map");
                Stand(g, n.Id);
            }
            // Bốn người mới ở Dương Châu đứng trong thành, bốn người kia ở đúng map ngoài thành của server
            foreach (var id in new[] { QuestsJx2HaHauCam.TRAN_MAN, QuestsJx2HaHauCam.MANH_NHAM, QuestsJx2HaHauCam.PHUNG, QuestsJx2HaHauCam.TUONG_DUY }) Assert.AreEqual("jx150", World.Npc(id).Map, id);
            Assert.AreEqual("jx106", World.Npc(QuestsJx2HaHauCam.HUONG).Map); Assert.AreEqual("jx107", World.Npc(QuestsJx2HaHauCam.DUONG_NINH).Map);
            Assert.AreEqual("jx305", World.Npc(QuestsJx2HaHauCam.DUONG_XUAN).Map); Assert.AreEqual("jx108", World.Npc(QuestsJx2HaHauCam.VIEN_TINH).Map);
            // Model đều đã có trong danh sách nhập (Tools/Jx2Gen/npc_models.tsv): Phùng Đồng Nhi 少年女3 cùng lưới 015d với 少年女2
            StringAssert.Contains("passby_015_015_015d", World.Npc(QuestsJx2HaHauCam.PHUNG).Look.Model);
        }

        [Test]
        public void DiHetChuoiBangLenhCongKhai()
        {
            var g = NewGame(50); var c = g.C; c.Qdone.Add("v5"); c.Qdone.Add(QuestsJx2HaHauCam.AFTER); g.Refresh();
            Assert.That(World.XpNeed(50), Is.GreaterThan(XP.Max()));
            double fame0 = c.Fame;
            for (int i = 0; i < QuestsJx2HaHauCam.QUESTS.Count; i++)
            {
                var q = QuestsJx2HaHauCam.QUESTS[i]; string id = q.Id; double fs = c.Fame;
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
                    else if (s.Kind == "choose")
                    {
                        Stand(g, s.Npc); Assert.AreEqual("?", g.NpcMark(s.Npc)); CollectionAssert.Contains(g.ChoicesAt(s.Npc), id);
                        double f1 = c.Fame; Assert.IsTrue(g.Choose(id, QuestsJx2HaHauCam.OPT_THAT), "nói thật");
                        Assert.AreEqual(QuestsJx2HaHauCam.FAME_TRUE, c.Fame - f1, "nói thật cộng 10 danh vọng ngay khi chọn");
                    }
                    // Bước đánh quái, thu vật, điều tra, thủ lĩnh có test riêng: coi như xong
                    else { c.Quests[id].Step = k + 1; c.Quests[id].N = 0; }
                }
                Assert.IsTrue(g.QuestReady(id), id + " xong mọi bước");
                Stand(g, Quests.ToOf(q)); Assert.AreEqual("?", g.NpcMark(Quests.ToOf(q)));
                c.Xp = 0; double f0 = c.Fame, m0 = c.Money, l0 = c.Lvl;
                Assert.IsTrue(g.TurnIn(id), "trả " + id); Assert.IsTrue(g.IsDone(id));
                Assert.AreEqual(FAME[i], c.Fame - f0, id + ": danh vọng"); Assert.AreEqual(l0, c.Lvl); Assert.AreEqual(XP[i], c.Xp, id + ": kinh nghiệm");
                Assert.AreEqual(m0, c.Money, id + ": không có tiền");
                Assert.AreEqual(g.QuestFame(q), c.Fame - fs, id + ": sổ nhiệm vụ hiện đúng danh vọng cả việc");
            }
            Assert.AreEqual(QuestsJx2HaHauCam.FAME_TOTAL + QuestsJx2HaHauCam.FAME_TRUE, c.Fame - fame0, "cả chuỗi 630 khi nói thật");
            Assert.IsFalse(g.Available().Exists(q => QuestsJx2HaHauCam.QUESTS.Contains(q)), "hết việc của chuỗi");
        }

        [Test]
        public void HaQuaiDieuTraVaThuLinh()
        {
            var g = NewGame(60); var c = g.C;
            // Hạ quái: Thương thần (Thương Cuồng) ở Lưỡng Thủy động 1 đếm cho hh28
            for (int i = 1; i <= 27; i++) c.Qdone.Add("hh" + i);
            Stand(g, "jx150_28"); Assert.IsTrue(g.AcceptQuest("hh28"));
            g.Enter("jx112"); g.Events.Clear();
            var mob = g.Mobs.Where(m => m.Def.Id == "jxm_130" && m.Hp > 0).OrderBy(m => Math.Abs(m.X - g.Player.X) + Math.Abs(m.Y - g.Player.Y)).FirstOrDefault();
            Assert.IsNotNull(mob, "có Thương thần ở Lưỡng Thủy động 1");
            g.Player.X = g.Player.Px = mob.X + 1; g.Player.Y = g.Player.Py = mob.Y; g.Player.Path.Clear(); mob.Hp = 1; g.Attack(mob.Id);
            for (int i = 0; i < 400 && c.Quests["hh28"].N < 1; i++) Step(g);
            Assert.AreEqual(1, c.Quests["hh28"].N, "hạ một Thương thần");

            // Điều tra: đào dưới tấm bia ở Vũ Di sơn (hh17), đặt quanh bãi Thương Viên
            c.Quests.Delete("hh28"); c.Qdone.Clear(); for (int i = 1; i <= 16; i++) c.Qdone.Add("hh" + i);
            Stand(g, QuestsJx2HaHauCam.HHC); Assert.IsTrue(g.AcceptQuest("hh17"));
            g.Enter("jx107"); g.Events.Clear(); var o = g.Qobjs.Find(x => x.Quest == "hh17"); Assert.IsNotNull(o, "có tấm bia");
            Assert.AreEqual("Tấm bia trên Vũ Di sơn", o.Name);
            g.Player.X = g.Player.Px = o.X; g.Player.Y = g.Player.Py = o.Y; g.Player.Path.Clear(); Step(g, 30);
            Assert.IsTrue(g.QuestReady("hh17"), "đào được bảo vật");

            // Thủ lĩnh: Thượng Cổ Hỏa Kỳ Lân hiện quanh bãi Xi Hỏa giáo đồ ở Lưỡng Thủy động 2, cấp theo nhân vật (khuôn không có bãi ở đây)
            c.Quests.Delete("hh17"); c.Qdone.Clear(); for (int i = 1; i <= 32; i++) c.Qdone.Add("hh" + i);
            Stand(g, "jx150_24"); Assert.IsTrue(g.AcceptQuest("hh33"));
            g.Enter("jx113"); g.Events.Clear(); var ob = g.Qobjs.Find(x => x.Quest == "hh33"); Assert.IsNotNull(ob, "chỗ thủ lĩnh");
            var camp = g.Map.Camps.Find(x => x.Mob == "jxm_711");
            Assert.That(Math.Sqrt((ob.X - camp.X) * (ob.X - camp.X) + (ob.Y - camp.Y) * (ob.Y - camp.Y)), Is.LessThan(camp.R + 4), "quanh bãi Xi Hỏa giáo đồ");
            g.Player.X = g.Player.Px = ob.X + 1; g.Player.Y = g.Player.Py = ob.Y; g.Player.Path.Clear(); Step(g, 2);
            var chief = g.Mobs.Find(m => m.Id == ob.Mob && m.Hp > 0); Assert.IsNotNull(chief, "Hỏa Kỳ Lân hiện ra");
            Assert.AreEqual("Thượng Cổ Hỏa Kỳ Lân", chief.Name); Assert.AreEqual(c.Lvl + 2, chief.Lvl, "theo cấp nhân vật"); Assert.AreEqual("jxm_170", chief.Def.Id);
            chief.Hp = 1; g.Attack(chief.Id); for (int i = 0; i < 400 && !g.QuestReady("hh33"); i++) Step(g);
            Assert.IsTrue(g.QuestReady("hh33"), "hạ Hỏa Kỳ Lân là xong");

            // Thủ lĩnh ở bãi: Ngư Quái Đầu Mục ở Đông Hải Hải Tân 1, cao hơn bãi Ngư Quái 2 cấp
            c.Quests.Delete("hh33");
            Stand(g, QuestsJx2HaHauCam.VIEN_TINH); Assert.IsTrue(g.AcceptQuest("hh37"), "nhánh bốn không có việc trước, chỉ cần cấp 50");
            g.Enter("jx103"); g.Events.Clear(); var ob2 = g.Qobjs.Find(x => x.Quest == "hh37"); Assert.IsNotNull(ob2);
            g.Player.X = g.Player.Px = ob2.X + 1; g.Player.Y = g.Player.Py = ob2.Y; g.Player.Path.Clear(); Step(g, 2);
            var dm = g.Mobs.Find(m => m.Id == ob2.Mob && m.Hp > 0); Assert.IsNotNull(dm, "Ngư Quái Đầu Mục hiện ra");
            Assert.AreEqual("Ngư Quái Đầu Mục", dm.Name); Assert.AreEqual(g.Map.Def.Camps.Find(x => x.Mob == "jxm_173").Lvl + 2, dm.Lvl);
        }

        /// <summary>
        /// k5 tới k9 theo người giao của server (k5 Hạ Hầu Cầm; k6, k7, k9 Công Tôn Thư; k8 Tử Hạc Chân Nhân; km1 nối sau k9 ở Công Tôn Thư); save cũ
        /// đang làm dở (nhận ở Hạ Hầu Cầm) qua lưu rồi nạp lại vẫn làm tiếp và trả được ở người giao mới, Id và bước không đổi
        /// </summary>
        [Test]
        public void K5DenK9TheoServerSaveCuVanTraDuoc()
        {
            var giver = new Dictionary<string, string> { ["k5"] = "jx150_22", ["k6"] = QuestsJx2KiemMon.CTT, ["k7"] = QuestsJx2KiemMon.CTT, ["k8"] = QuestsJx2KiemMon.THCN, ["k9"] = QuestsJx2KiemMon.CTT };
            foreach (var kv in giver) { Assert.AreEqual(kv.Value, Quests.QUEST[kv.Key].Giver, kv.Key); Assert.IsNull(Quests.QUEST[kv.Key].To, kv.Key + ": trả ở người giao"); }
            Assert.AreEqual(QuestsJx2KiemMon.CTT, Quests.QUEST[QuestsJx2KiemMon.FIRST].Giver, "km1 ở người trả k9");
            string prev = "k4";
            foreach (var id in giver.Keys)
            {
                // Save cũ: việc đang làm, một nửa ở bước đầu, một nửa đã xong mọi bước chờ trả
                foreach (bool ready in new[] { false, true })
                {
                    var g0 = NewGame(30); var c0 = g0.C; var q = Quests.QUEST[id];
                    foreach (var d in new[] { "b2", "k1", "k2", "k3", "k4", "k5", "k6", "k7", "k8" }) { if (d == id) break; c0.Qdone.Add(d); }
                    Assert.IsTrue(g0.IsDone(prev), id + ": việc trước đã trả");
                    c0.Quests[id] = new QState { Step = ready ? q.Steps.Count : 0, N = 0 };
                    var c = SaveFile.Parse(SaveFile.Serialize(c0), Economy.SIM_EPOCH); Assert.IsNotNull(c, "nạp lại save");
                    var g = new Game(c, 1); g.Refresh();
                    Assert.IsTrue(c.Quests.Has(id), id + ": save giữ việc đang làm");
                    if (!ready)
                    {
                        Assert.AreSame(q.Steps[0], g.Qstep(id)); for (int k = 0; k < q.Steps.Count; k++) { c.Quests[id].Step = k + 1; c.Quests[id].N = 0; }
                    }
                    Assert.IsTrue(g.QuestReady(id), id + " chờ trả");
                    if (id != "k5") { Stand(g, "jx150_22"); Assert.IsFalse(g.TurnIn(id), id + ": Hạ Hầu Cầm không nhận trả nữa"); }
                    Stand(g, giver[id]); Assert.AreEqual("?", g.NpcMark(giver[id]), id + ": người giao mới có dấu ?");
                    Assert.IsTrue(g.TurnIn(id), id + ": trả được ở " + giver[id]); Assert.IsTrue(g.IsDone(id));
                }
                prev = id;
            }
            // Trả k5 thì Hạ Hầu Cầm có việc mới của chuỗi (hh1) và Công Tôn Thư có k6
            var g2 = NewGame(30); foreach (var d in new[] { "b2", "k1", "k2", "k3", "k4", "k5" }) g2.C.Qdone.Add(d);
            CollectionAssert.Contains(g2.Offers("jx150_22").Select(q => q.Id).ToList(), QuestsJx2HaHauCam.FIRST);
            CollectionAssert.Contains(g2.Offers(QuestsJx2KiemMon.CTT).Select(q => q.Id).ToList(), "k6");
        }

        /// <summary>
        /// Auto gặp NPC đứng ngoài thành (Bot/Bot.NgoaiThanh.cs, nhiem-vu-jx2.md mục 12): hh1 báo tin cho Công Tôn Thư (Tương Dương), Triệu Diên
        /// Niên (Biện Kinh) và Gia Cát Kỳ (Nam Thành Đô, ngoài thành, đường vào chỉ qua bãi cấp 12) rồi về trả Hạ Hầu Cầm: auto nhận và làm hết
        /// </summary>
        [Test]
        public void AutoLamViecDau()
        {
            var g = NewGame(40); var c = g.C; c.Bot.SectJobs = false; c.Bot.DvJobs = false; c.Bot.DailyJobs = false;
            foreach (var q in QuestsJx2.QUESTS) if (q.Id != QuestsJx2HaHauCam.FIRST) c.Qdone.Add(q.Id);
            Stand(g, Quests.QUEST[QuestsJx2HaHauCam.FIRST].Giver); Assert.IsTrue(g.CanAccept(QuestsJx2HaHauCam.FIRST));
            var b = new LacKiem.Bot.Bot(g); b.Start();
            for (int i = 0; i < 72000 && !g.IsDone(QuestsJx2HaHauCam.FIRST); i++) { g.Tick(DT); b.Tick(DT); foreach (var e in g.Events) b.OnEvent(e); g.Events.Clear(); if (!g.Dead) g.Player.Hp = g.Player.St.HpMax; }
            Assert.IsTrue(g.IsDone(QuestsJx2HaHauCam.FIRST), "auto phải làm xong hh1 trong một giờ game (đang: " + b.Status + "; bỏ: " + string.Join(" ", b.Skipped) + ")");
        }
    }
}
