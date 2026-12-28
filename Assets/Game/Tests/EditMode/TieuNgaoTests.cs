using System.Linq;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    /// <summary>
    /// Chuỗi Tiếu Ngạo việc 1 tới 13 (Data/QuestsJx2TieuNgao.cs, docs/thiet-ke/nhiem-vu-tieu-ngao.md): dữ liệu theo bảng gtask của server (người
    /// giao, người nhận trả, cấp 80, kinh nghiệm gtask_prize, không danh vọng), NPC dựng thêm đứng ô đi tới được, vật tới nơi và Bao trưởng lão hiện
    /// cạnh NPC của map, đi hết 13 việc bằng lệnh công khai
    /// </summary>
    public class TieuNgaoTests
    {
        [SetUp] public void Jx2() => World.JX2_ONLY = true;
        [TearDown] public void Legacy() => World.JX2_ONLY = false;

        const double DT = 0.05;
        /// <summary>Kinh nghiệm server từng việc: Exp của gtask_prize.txt 30019, 30020, 30021, 30023 tới 30032 (gf_Modify('Exp') cộng thẳng)</summary>
        static readonly double[] XP = { 3e6, 6e6, 3e6, 3e6, 6e6, 3e6, 3e6, 7.5e6, 3e6, 6e6, 3e6, 3e6, 3e6 };
        /// <summary>Người giao, người nhận trả theo cột From_NPC, To_NPC của gtask_main.txt dòng 3 tới 15</summary>
        static readonly (string from, string to)[] NPC =
        {
            (QuestsJx2TieuNgao.CHU_TUU, QuestsJx2TieuNgao.NBQ), (QuestsJx2TieuNgao.NBQ, QuestsJx2TieuNgao.NBQ), (QuestsJx2TieuNgao.NBQ, QuestsJx2TieuNgao.BHS),
            (QuestsJx2TieuNgao.BHS, QuestsJx2TieuNgao.BACH), (QuestsJx2TieuNgao.BACH, QuestsJx2TieuNgao.BACH), (QuestsJx2TieuNgao.BACH, QuestsJx2TieuNgao.THCN),
            (QuestsJx2TieuNgao.THCN, QuestsJx2TieuNgao.BAO), (QuestsJx2TieuNgao.BAO, QuestsJx2TieuNgao.THCN), (QuestsJx2TieuNgao.THCN, QuestsJx2TieuNgao.LUU),
            (QuestsJx2TieuNgao.LUU, QuestsJx2TieuNgao.LUU), (QuestsJx2TieuNgao.LUU, QuestsJx2TieuNgao.LUU), (QuestsJx2TieuNgao.LUU, QuestsJx2TieuNgao.LY_LAO),
            (QuestsJx2TieuNgao.LY_LAO, QuestsJx2TieuNgao.NBQ),
        };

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
        /// <summary>Tổng kinh nghiệm đã có qua mọi cấp (so kinh nghiệm nhận được khi một lần trả làm lên cấp)</summary>
        static double TotalXp(LacKiem.Sim.Char c) { double t = c.Xp; for (double l = 1; l < c.Lvl; l++) t += World.XpNeed(l, c.Rebirth); return t; }
        /// <summary>Đã trả các việc trước việc thứ k (1 tới 13) của chuỗi</summary>
        static void DoneBefore(Game g, int k) { for (int i = 1; i < k; i++) g.C.Qdone.Add("tng" + i); }

        [Test]
        public void DuLieuTheoServer()
        {
            var qs = QuestsJx2TieuNgao.QUESTS;
            Assert.AreEqual(13, qs.Count, "việc 1 tới 13, việc 14 trở đi cần map 6009 tới 6018"); Assert.AreEqual(52.5e6, XP.Sum(), "cộng 52,5 triệu kinh nghiệm");
            string prev = null;
            for (int i = 0; i < qs.Count; i++)
            {
                var q = qs[i]; string id = "tng" + (i + 1);
                Assert.AreEqual(id, q.Id); Assert.AreSame(q, Quests.QUEST[id]); CollectionAssert.Contains(Quests.QUESTS, q);
                Assert.AreEqual(prev, q.After, id + ": nối sau việc trước (ExTask)"); prev = id;
                Assert.AreEqual("arc", q.Line); Assert.AreEqual(QuestsJx2TieuNgao.ARC, q.Arc); Assert.AreEqual(80, q.Lvl, id + ": cấp 80 như điều kiện 30001");
                Assert.AreEqual(NPC[i].from, q.Giver, id + " người giao"); Assert.AreEqual(NPC[i].to, Quests.ToOf(q), id + " người nhận trả");
                Assert.AreEqual(XP[i], q.Xp, id + ": kinh nghiệm server"); Assert.AreEqual(0, q.Gold, id + ": không tiền");
                Assert.AreEqual(0, q.FameFix, id + ": server không cho danh vọng"); Assert.AreEqual(0, q.Fame); Assert.IsTrue(Points.FixedFame(q), id + ": đứng ngoài lượt chia");
                Assert.IsNull(q.Iron, id + ": không tinh thiết"); Assert.IsNull(q.Pots, id + ": không thuốc");
                Assert.IsTrue(World.QuestOpen(q), id + ": mở ở thế giới JX2");
                Assert.IsNotNull(World.Npc(q.Giver), id + " người giao"); Assert.IsNotNull(World.Npc(Quests.ToOf(q)), id + " người nhận trả");
                foreach (var s in q.Steps)
                {
                    if (s.Kind == "talk") { Assert.IsNotNull(World.Npc(s.Npc), id + " gặp " + s.Npc); continue; }
                    if (s.Kind == "give") { Assert.IsNotNull(World.Npc(s.Npc), id + " nộp cho " + s.Npc); CollectionAssert.Contains(Shops.NGU_CAC_QUEST, s.Item, id + ": bán ở Ngự Các khóa"); Assert.IsNotNull(ItemLooks.Goods(s.Item), s.Item); continue; }
                    Assert.IsTrue(World.MAP.Has(s.Map) && World.Open(s.Map), id + " map " + s.Map);
                    var m = World.MAP[s.Map];
                    if (s.Kind == "kill" || s.Kind == "collect") Assert.IsTrue(m.Camps.Exists(x => x.Mob == s.Mob), id + " bãi " + s.Mob + " ở " + s.Map);
                    if (s.Kind == "elite") { Assert.IsNotNull(World.MOBS[s.Mob], id + " khuôn thủ lĩnh"); Assert.IsTrue(m.Camps.Exists(x => x.Mob == s.Near) || World.Npc(s.Near)?.Map == s.Map, id + " chỗ thủ lĩnh hiện"); }
                    if (s.Kind == "reach") Assert.AreEqual(s.Map, World.Npc(s.Near)?.Map, id + ": vật đặt cạnh NPC của map");
                }
            }
            // Quái của bước đúng tên server (Sói xanh, Sói xám ở Bắc Tuyền Châu, ác là ở Bạch Thủy động 2, Cóc ở Vân Mộng Trạch)
            Assert.AreEqual("Sói xanh", World.MOBS["jxm_332"].Name); Assert.AreEqual("Sói xám", World.MOBS["jxm_331"].Name);
            Assert.AreEqual("ác là", World.MOBS["jxm_1111"].Name); Assert.AreEqual("Cóc", World.MOBS["jxm_32"].Name);
            // 23 việc JX2 đã có giữ số danh vọng chia như trước (cộng 450)
            var old = QuestsJx2.QUESTS.Where(q => !Points.FixedFame(q)).ToList();
            Assert.AreEqual(23, old.Count); Assert.AreEqual(450, old.Sum(q => q.Fame), "23 việc cũ");
            CollectionAssert.IsSubsetOf(qs, QuestsJx2.QUESTS, "nối vào cuối QuestsJx2.QUESTS");
        }

        [Test]
        public void NpcDungODiToiDuoc()
        {
            var g = NewGame(80);
            foreach (var n in QuestsJx2TieuNgao.NPCS)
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
        public void ToiNoiVaThuLinhCanhNpc()
        {
            var g = NewGame(90); var c = g.C;
            // Việc 3: chỗ dùng Thanh Linh Tán đặt cạnh Lý Hoa ở Long Môn trấn, đứng tới là qua bước
            DoneBefore(g, 3); Stand(g, QuestsJx2TieuNgao.NBQ); Assert.IsTrue(g.AcceptQuest("tng3"));
            g.Enter("jx507"); g.Events.Clear(); var o = g.Qobjs.Find(x => x.Quest == "tng3"); Assert.IsNotNull(o, "có chỗ dùng Thanh Linh Tán");
            var hoa = World.Npc(QuestsJx2TieuNgao.LY_HOA); Assert.That(System.Math.Sqrt((o.X - hoa.X) * (o.X - hoa.X) + (o.Y - hoa.Y) * (o.Y - hoa.Y)), Is.LessThan(4), "cạnh Lý Hoa");
            g.Player.X = g.Player.Px = o.X; g.Player.Y = g.Player.Py = o.Y; g.Player.Path.Clear(); Step(g, 30);
            Assert.AreEqual(1, c.Quests["tng3"].Step, "đã dùng Thanh Linh Tán");
            Stand(g, QuestsJx2TieuNgao.LY_HOA); g.Talk(QuestsJx2TieuNgao.LY_HOA); Stand(g, QuestsJx2TieuNgao.TIEU_THUY); g.Talk(QuestsJx2TieuNgao.TIEU_THUY);
            Assert.IsTrue(g.QuestReady("tng3"), "đã hỏi Lý Hoa, Tiểu Thúy");

            // Việc 8: nhận ở Bao trưởng lão, hắn hiện ra đánh nhau ngay cạnh chỗ đứng ở Hắc Phong động
            c.Quests.Delete("tng3"); for (int i = 3; i < 8; i++) c.Qdone.Add("tng" + i);
            Stand(g, QuestsJx2TieuNgao.BAO); Assert.IsTrue(g.AcceptQuest("tng8"));
            g.Enter("jx215"); g.Events.Clear(); var e = g.Qobjs.Find(x => x.Quest == "tng8"); Assert.IsNotNull(e, "chỗ Bao trưởng lão hiện");
            var bao = World.Npc(QuestsJx2TieuNgao.BAO); Assert.That(System.Math.Sqrt((e.X - bao.X) * (e.X - bao.X) + (e.Y - bao.Y) * (e.Y - bao.Y)), Is.LessThan(4), "cạnh NPC Bao trưởng lão");
            g.Player.X = g.Player.Px = e.X; g.Player.Y = g.Player.Py = e.Y; g.Player.Path.Clear(); Step(g, 2);
            var mob = g.Mobs.FirstOrDefault(m => m.Name == "Bao trưởng lão" && m.Hp > 0); Assert.IsNotNull(mob, "Bao trưởng lão xuất hiện");
            g.Player.X = g.Player.Px = mob.X + 1; g.Player.Y = g.Player.Py = mob.Y; g.Player.Path.Clear(); mob.Hp = 1; g.Attack(mob.Id);
            for (int i = 0; i < 400 && !g.QuestReady("tng8"); i++) Step(g);
            Assert.IsTrue(g.QuestReady("tng8"), "hạ Bao trưởng lão là xong");
        }

        [Test]
        public void DiHetChuoiBangLenhCongKhai()
        {
            var g = NewGame(79); var c = g.C;
            Stand(g, QuestsJx2TieuNgao.CHU_TUU); Assert.IsFalse(g.CanAccept(QuestsJx2TieuNgao.FIRST), "dưới cấp 80 chưa nhận");
            // Kinh nghiệm một lần trả (tới 7,5 triệu) có thể làm lên cấp, nên so tổng kinh nghiệm đã nhận qua mọi cấp
            c.Lvl = 85; c.Xp = 0; g.Refresh();
            double fame0 = c.Fame, money0 = c.Money;
            for (int i = 0; i < QuestsJx2TieuNgao.QUESTS.Count; i++)
            {
                var q = QuestsJx2TieuNgao.QUESTS[i]; string id = q.Id;
                Stand(g, q.Giver); Assert.IsTrue(g.CanAccept(id), id + " nhận được"); Assert.AreEqual("!", g.NpcMark(q.Giver), id + ": người giao có dấu !");
                Assert.IsTrue(g.AcceptQuest(id), id);
                for (int k = 0; k < q.Steps.Count; k++)
                {
                    var s = q.Steps[k]; Assert.AreSame(s, g.Qstep(id), id + " bước " + k);
                    if (s.Kind == "talk") { Stand(g, s.Npc); Assert.IsTrue(g.TalkWaiting(s.Npc)); g.Talk(s.Npc); }
                    else if (s.Kind == "give")
                    {
                        Stand(g, s.Npc); g.Talk(s.Npc); Assert.AreEqual(k, c.Quests[id].Step, id + ": chưa có " + s.Item + " thì chưa qua bước");
                        c.LsK += s.Need; Assert.IsTrue(g.BuyGoods(Shops.NGU_CAC_KHOA, s.Item, s.Need), id + " mua " + s.Item); g.Talk(s.Npc);
                    }
                    // Bước hạ quái, thu vật, thủ lĩnh, tới nơi dùng luật chung (ToiNoiVaThuLinhCanhNpc, KiemMonQuanTests): coi như xong
                    else { c.Quests[id].Step = k + 1; c.Quests[id].N = 0; }
                }
                Assert.IsTrue(g.QuestReady(id), id + " xong mọi bước");
                Stand(g, Quests.ToOf(q)); Assert.AreEqual("?", g.NpcMark(Quests.ToOf(q)), id + ": người nhận trả có dấu ?");
                double f0 = c.Fame, x0 = TotalXp(c), m0 = c.Money;
                Assert.IsTrue(g.TurnIn(id), "trả " + id); Assert.IsTrue(g.IsDone(id));
                Assert.AreEqual(XP[i], TotalXp(c) - x0, 1e-6, id + ": kinh nghiệm"); Assert.AreEqual(f0, c.Fame, id + ": không danh vọng");
                Assert.AreEqual(m0, c.Money, id + ": không tiền");
            }
            Assert.AreEqual(fame0, c.Fame); Assert.AreEqual(money0, c.Money);
            Assert.IsFalse(g.Available().Exists(q => q.Arc == QuestsJx2TieuNgao.ARC), "hết việc của chuỗi");
        }
    }
}
