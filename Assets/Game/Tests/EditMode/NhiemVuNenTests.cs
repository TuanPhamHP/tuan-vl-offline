// Vòng A0 của nhiệm vụ JX2 (docs/thiet-ke/nhiem-vu-jx2.md mục 6, chủ dự án chốt 28/12/2026): danh vọng cố định theo server không đi qua
// Points.SplitQuestFame và không làm đổi số của các việc đã có; bước chọn đường (gắn phe chiến trường c.Side); bước thắng một trận chiến
// trường; auto chọn theo phe rồi báo danh vào trận.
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
    public class NhiemVuNenTests
    {
        const double DT = 0.05, NOW = 1797000000000;
        bool jx2Was;
        [SetUp] public void Jx2() { jx2Was = World.JX2_ONLY; World.JX2_ONLY = true; }
        [TearDown] public void Restore() { World.JX2_ONLY = jx2Was; Quests.Unregister(Q); }

        /// <summary>
        /// Danh vọng của mọi việc trong Quests.QUESTS trước vòng A0 (origin/main 7f972ff, đọc bằng chương trình nhỏ trên bản đó): 27 hồi chính tuyến
        /// cũ, 23 việc thế giới JX2 (tt1–k9, cộng 450), 45 việc của thế giới mở rộng. Vòng A0 và các việc JX2 mới không được làm đổi số nào
        /// </summary>
        static readonly Dictionary<string, double> FAME_A0 = new Dictionary<string, double>
        {
            ["q1"] = 15, ["q1b"] = 25, ["q2"] = 25, ["q2b"] = 10, ["q3"] = 45, ["q3b"] = 5, ["q4"] = 15, ["q4b"] = 40, ["q5"] = 80, ["q5b"] = 20, ["q6"] = 20,
            ["q6b"] = 15, ["q7"] = 40, ["q7b"] = 30, ["q7c"] = 60, ["q8"] = 60, ["q8b"] = 80, ["q9a"] = 80, ["q9"] = 60, ["q9b"] = 130, ["q10"] = 40,
            ["q10b"] = 100, ["q11a"] = 50, ["q11"] = 50, ["q11b"] = 60, ["q11c"] = 30, ["q12"] = 30,
            ["tt1"] = 15, ["tt2"] = 15, ["tt3"] = 20, ["tt4"] = 20, ["tt5"] = 5, ["tt6"] = 5, ["tt7"] = 5, ["b1"] = 5, ["b2"] = 5, ["v1"] = 5, ["v2"] = 15,
            ["v3"] = 10, ["v4"] = 10, ["v5"] = 15, ["k1"] = 20, ["k2"] = 20, ["k3"] = 10, ["k4"] = 10, ["k5"] = 10, ["k6"] = 30, ["k7"] = 60, ["k8"] = 60,
            ["k9"] = 80,
            ["lk1"] = 5, ["lk2"] = 5, ["td1"] = 10, ["td2"] = 30, ["td3"] = 30, ["td4"] = 80, ["td5"] = 30, ["td6"] = 130, ["bk1"] = 5, ["bk2"] = 10,
            ["bk3"] = 15, ["bk4"] = 25, ["bk5"] = 50, ["bk6"] = 100, ["tc1"] = 40, ["tc2"] = 15, ["tc3"] = 30, ["tc4"] = 50, ["tc5"] = 25, ["tc6"] = 90,
            ["qt1"] = 30, ["qt2"] = 25, ["qt3"] = 50, ["qt4"] = 30, ["qt5"] = 120, ["ba1"] = 25, ["ba2"] = 100, ["ba3"] = 100, ["ba4"] = 30, ["ba5"] = 120,
            ["ls1"] = 50, ["ls2"] = 30, ["ls3"] = 100, ["w_bk1"] = 5, ["w_bk2"] = 5, ["w_bk3"] = 25, ["w_bk4"] = 30, ["w_td1"] = 10, ["w_td2"] = 40,
            ["w_td3"] = 25, ["w_td4"] = 30, ["w_tc1"] = 40, ["w_tc2"] = 80, ["w_tc3"] = 30, ["w_tc4"] = 30,
        };

        [Test]
        public void DanhVongViecCuGiuNguyen()
        {
            var old = Quests.QUESTS.Where(q => !Points.FixedFame(q)).ToList();
            Assert.AreEqual(FAME_A0.Count, old.Count, "số việc chia danh vọng theo cấp đổi: " + string.Join(" ", old.Select(q => q.Id)));
            foreach (var q in old) Assert.AreEqual(FAME_A0[q.Id], q.Fame, q.Id + ": danh vọng đổi");
            Assert.AreEqual(450, QuestsJx2.QUESTS.Where(q => !Points.FixedFame(q)).Sum(q => Quests.QUEST[q.Id].Fame), "23 việc thế giới JX2 cộng 450 danh vọng như trước (việc mới có danh vọng cố định không tính)");
        }

        [Test]
        public void ViecDanhVongCoDinhKhongVaoLuotChia()
        {
            // Chép mọi việc đang có (chỉ Id, cấp) rồi chen ba việc có danh vọng cố định ở giữa dải cấp: chia lại phải ra đúng số cũ
            var copy = Quests.QUESTS.Where(q => !Points.FixedFame(q)).Select(q => new QuestDef { Id = q.Id, Lvl = q.Lvl, Steps = new List<QuestStep>() }).ToList();
            var a = new QuestDef { Id = "fx_a", Lvl = 35, FameFix = 25, Steps = new List<QuestStep>() };
            var b = new QuestDef { Id = "fx_b", Lvl = 12, Steps = new List<QuestStep> { new QuestStep { Kind = "talk", Fame = 15 } } };
            var d = new QuestDef { Id = "fx_c", Lvl = 64, Steps = new List<QuestStep> { new QuestStep { Kind = "choose", Opts = new List<QuestOpt> { new QuestOpt { Id = "x", Fame = 25 }, new QuestOpt { Id = "y" } } } } };
            copy.Insert(30, a); copy.Insert(3, b); copy.Add(d);
            Assert.IsTrue(Points.FixedFame(a) && Points.FixedFame(b) && Points.FixedFame(d));
            Points.SplitQuestFame(copy);
            foreach (var q in copy) if (q != a && q != b && q != d) Assert.AreEqual(FAME_A0[q.Id], q.Fame, q.Id + ": chen việc cố định làm đổi số");
            Assert.AreEqual(25, a.Fame, "danh vọng khi trả là FameFix"); Assert.AreEqual(0, b.Fame); Assert.AreEqual(0, d.Fame);
            Assert.AreEqual(Points.QUEST_FAME, copy.Where(q => !Points.FixedFame(q)).Sum(q => q.Fame), "lượt chia vẫn đủ 3.600");
        }

        const string Q = "a0_thu", KHAU = "jx200_36", TRIEU = "jx200_27";
        /// <summary>Việc thử: gặp người (bước +10), chọn Liêu (+25 ngay) hay Tống, nhánh Tống về báo Khấu Chuẩn (+25), thắng một trận chiến trường, trả +25</summary>
        static QuestDef TestQuest() => new QuestDef
        {
            Id = Q, Line = "world", Name = "Thử nền A0", Giver = KHAU, Lvl = 40, Text = "Thử.", Done = "Xong.", FameFix = 25,
            Steps = new List<QuestStep>
            {
                new QuestStep { Kind = "talk", Npc = TRIEU, Need = 1, Say = "Hỏi tin.", Fame = 10 },
                new QuestStep { Kind = "choose", Npc = TRIEU, Need = 1, Say = "Theo bên nào?", Opts = new List<QuestOpt>
                {
                    new QuestOpt { Id = "a0_lieu", Label = "Theo Liêu", Say = "Liêu.", Side = Points.SIDE_LIEU, Fame = 25 },
                    new QuestOpt { Id = "a0_tong", Label = "Theo Tống", Say = "Tống.", Side = Points.SIDE_TONG },
                } },
                new QuestStep { Kind = "talk", Npc = KHAU, Need = 1, Say = "Về báo.", If = "a0_tong", Fame = 25 },
                new QuestStep { Kind = "battle", Need = 1 },
            },
        };

        static Game Ready(string side)
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); c.Lvl = 45; c.Sect = "vodang"; c.Branch = "daogia"; c.Side = side;
            c.Skills = new JsMap<double> { [Skills.Basic("vodang", "daogia").Id] = 1 };
            var g = new Game(c, 11); g.Enter("jx200"); g.Refresh(); return g;
        }
        static void At(Game g, string npc) { var n = World.Npc(npc); if (g.Map.Def.Id != n.Map) g.Enter(n.Map); g.Player.X = n.X; g.Player.Y = n.Y + 1; }
        /// <summary>Vào trận rồi cho hết giờ ngay với điểm hai phe đặt sẵn (win: phe mình hơn điểm)</summary>
        static void Battle(Game g, bool win)
        {
            Assert.IsTrue(g.EnterBattle(), g.BattleWhy());
            g.Bf.Phase = "fight"; g.Bf.T = ChienTruong.FIGHT; g.Bf.PubMine = win ? 500 : 0; g.Bf.PubTheirs = win ? 0 : 500;
            g.Tick(DT); g.Events.Clear(); Assert.IsNull(g.Bf, "trận phải kết thúc");
        }

        [Test]
        public void BuocChonVaBuocThangChienTruong()
        {
            Assert.IsTrue(Quests.Register(TestQuest())); Assert.AreEqual(25, Quests.QUEST[Q].Fame, "việc thêm lúc chạy cũng lấy FameFix");
            var g = Ready(Points.SIDE_TONG); var c = g.C; c.Fame = 0;
            At(g, KHAU); Assert.IsTrue(g.AcceptQuest(Q));
            Assert.AreEqual(TRIEU, g.QuestWhere(Q).Npc);
            At(g, TRIEU); g.Talk(TRIEU); Assert.AreEqual(10, c.Fame, "danh vọng cố định của bước cộng ngay khi xong bước");

            // Bước chọn: dấu "?" ở NPC, không lẫn với "Kể lại sự việc"; đã theo Tống thì không chọn Liêu được
            var s = g.Qstep(Q); Assert.AreEqual("choose", s.Kind);
            Assert.AreEqual(new[] { Q }, g.ChoicesAt(TRIEU).ToArray()); Assert.AreEqual("?", g.NpcMark(TRIEU)); Assert.IsFalse(g.TalkWaiting(TRIEU));
            StringAssert.StartsWith("Quyết định với Triệu Diên Niên", Quests.StepLabel(s));
            StringAssert.Contains("phe Tống", g.ChooseWhy(Q, "a0_lieu")); Assert.IsFalse(g.Choose(Q, "a0_lieu"));
            Assert.IsTrue(g.Choose(Q, "a0_tong")); Assert.IsTrue(g.Picked("a0_tong") && !g.Picked("a0_lieu"));
            Assert.AreEqual(1, c.Mats["qchon_a0_tong"], "lựa chọn ghi ở c.Mats, không đổi hình dạng save");
            Assert.AreEqual(Points.SIDE_TONG, c.Side); Assert.AreEqual(10, c.Fame);

            // Nhánh Tống: về báo Khấu Chuẩn (+25), rồi thắng một trận chiến trường
            Assert.AreEqual(KHAU, g.QuestWhere(Q).Npc); At(g, KHAU); g.Talk(KHAU); Assert.AreEqual(35, c.Fame);
            s = g.Qstep(Q); Assert.AreEqual("battle", s.Kind); Assert.AreEqual("Thắng một trận chiến trường Nhạn Môn Quan", Quests.StepLabel(s));
            Assert.AreEqual(ChienTruong.SignupOf(Points.SIDE_TONG), g.QuestWhere(Q).Npc, "tới người báo danh của phe mình");
            Battle(g, false); Assert.AreEqual(0, c.Quests[Q].N, "thua không tính"); Assert.IsFalse(g.QuestReady(Q));
            Battle(g, true); Assert.IsTrue(g.QuestReady(Q), "thắng một trận là xong bước");

            // Trả việc: danh vọng cố định khi trả (FameFix), sổ nhiệm vụ cộng đủ phần của nhánh đã chọn
            At(g, KHAU); Assert.IsTrue(g.TurnIn(Q)); Assert.AreEqual(60, c.Fame);
            Assert.AreEqual(60, g.QuestFame(Quests.QUEST[Q]));
            // Lựa chọn còn sau khi lưu, nạp lại
            var m = SaveFile.Parse(SaveFile.Serialize(c), NOW); Assert.AreEqual(1, m.Mats["qchon_a0_tong"]); Assert.AreEqual(Chars.SAVE_V, m.V);
        }

        [Test]
        public void ChonKhiChuaCoPheLaGiaNhapPhe()
        {
            Assert.IsTrue(Quests.Register(TestQuest()));
            var g = Ready(""); var c = g.C; c.Fame = 0;
            At(g, KHAU); g.AcceptQuest(Q); At(g, TRIEU); g.Talk(TRIEU);
            Assert.IsNull(g.ChooseWhy(Q, "a0_lieu")); Assert.IsTrue(g.Choose(Q, "a0_lieu"));
            Assert.AreEqual(Points.SIDE_LIEU, c.Side, "chọn lựa chọn gắn phe khi chưa có phe là gia nhập phe đó");
            Assert.AreEqual(35, c.Fame, "danh vọng của lựa chọn cộng ngay");
            // Bước của nhánh Tống tự bỏ qua, sang thẳng bước chiến trường; sổ nhiệm vụ không tính bước đó
            Assert.AreEqual("battle", g.Qstep(Q).Kind); Assert.IsFalse(g.StepOn(Quests.QUEST[Q].Steps[2]));
            Assert.AreEqual(ChienTruong.SignupOf(Points.SIDE_LIEU), g.QuestWhere(Q).Npc);
            Assert.AreEqual(60, g.QuestFame(Quests.QUEST[Q]), "10 + 25 của lựa chọn + 25 khi trả");
        }

        [Test]
        public void AutoChonTheoPheRoiBaoDanhChienTruong()
        {
            // Auto làm việc thử: gặp người, chọn đúng phe đang theo (Tống), về báo, rồi báo danh vào trận để thắng chiến trường
            Assert.IsTrue(Quests.Register(TestQuest()));
            var g = Ready(Points.SIDE_TONG); var c = g.C; c.Bot.SectJobs = false; c.Bot.SideQuests = true; At(g, KHAU);
            // Các chuỗi JX2 có sẵn coi như đã xong, để auto chỉ có việc thử để làm
            foreach (var q in QuestsJx2.QUESTS) c.Qdone.Add(q.Id);
            var b = new LacKiem.Bot.Bot(g); b.Start();
            for (int i = 0; i < 20000 && g.Bf == null; i++)
            {
                g.Tick(DT); b.Tick(DT); foreach (var e in g.Events) b.OnEvent(e); g.Events.Clear();
                if (!g.Dead) g.Player.Hp = g.Player.St.HpMax;
            }
            Assert.IsTrue(g.Picked("a0_tong") && !g.Picked("a0_lieu"), "auto phải chọn đúng phe Tống (đang: " + b.Status + "; việc: " + string.Join(" ", c.Quests.Keys().Select(k => k + "@" + c.Quests[k].Step)) + "; bỏ: " + string.Join(" ", b.Skipped) + ")");
            Assert.AreEqual("battle", g.Qstep(Q)?.Kind, "auto chưa tới bước chiến trường (đang: " + b.Status + ")");
            Assert.IsNotNull(g.Bf, "auto phải báo danh vào trận cho bước thắng chiến trường (đang: " + b.Status + ")");
            Assert.IsFalse(b.Skipped.Contains(Q), "auto không được bỏ việc");
        }
    }
}
