using System.Collections.Generic;
using System.Linq;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    /// <summary>
    /// Chuỗi Tây Bắc đoạn 01 tới 28 (Data/QuestsJx2TayBac.cs, docs/thiet-ke/nhiem-vu-tay-bac-phai.md): dữ liệu theo server (kinh nghiệm, danh vọng
    /// từng lần trả và từng thủ lĩnh, cấp nhận, đồ tặng), hai nhánh song song và chỗ hợp lại, NPC dựng thêm đứng ô đi tới được, đi hết cả hai nhánh
    /// bằng lệnh công khai
    /// </summary>
    public class TayBacTests
    {
        const double DT = 0.05;
        [SetUp] public void Jx2() => World.JX2_ONLY = true;
        [TearDown] public void Legacy() => World.JX2_ONLY = false;

        /// <summary>Danh vọng server từng lần trả ở NPC: Reputation_Award_List["Award_XB_nn"].Easy × 4 của task_award.lua (xb1 tới xb17 đoạn chung,
        /// xb18 tới xb48 nhánh 1, xb49 tới xb57 nhánh 2)</summary>
        static readonly double[] FAME =
        {
            10, 20, 24, 30, 10, 100, 24, 10, 10, 10, 100, 40, 40, 10, 100, 10, 10,
            10, 36, 40, 50, 10, 10, 50, 50, 100, 10, 50, 50, 100, 10, 50, 50, 50, 50, 30, 50, 10, 50, 100, 10, 10, 100, 10, 100, 100, 0, 100,
            10, 100, 10, 100, 10, 100, 50, 100, 100,
        };
        /// <summary>Kinh nghiệm server từng lần trả: Exp_Award_List × 2 cộng world_task_exp.ini [xibei], cộng phần kinh nghiệm của thủ lĩnh trong việc</summary>
        static readonly double[] XP =
        {
            866000, 2548000, 1757000, 3798000, 779600, 3688000, 797000, 722000, 2738000, 722000, 3516000, 3879680, 2408000, 785840, 2971680, 785840, 1470880,
            1420880, 2231800, 2256800, 2306800, 735440, 8800000, 1125000, 425000, 6750000, 225000, 11250000, 1350000, 17500000, 150000, 1500000, 1800000,
            750000, 750000, 450000, 1500000, 150000, 1500000, 7500000, 150000, 150000, 10250000, 150000, 7500000, 7500000, 17500000, 30000000,
            150000, 4500000, 150000, 4500000, 150000, 4500000, 1500000, 6000000, 7500000,
        };
        /// <summary>Danh vọng cộng ngay khi hạ thủ lĩnh (OnDeath gọi GivePlayerAward): Thống lĩnh tượng binh mã (Award_XB_29), Trảo Vương (31), Trấn mộ
        /// thú (32), đủ bốn Trấn mộ Tướng quân (33), Độc Hành lão xà (47), Sát Thủ Oa Oa (48); Tây Hạ Pháp Vương (53) có danh vọng 0</summary>
        static readonly Dictionary<string, double[]> STEP_FAME = new Dictionary<string, double[]>
        {
            ["xb28"] = new double[] { 0, 0, 0, 0, 100 },
            ["xb30"] = new double[] { 0, 100, 0, 0, 100, 0, 0, 0, 100, 0, 0 },
            ["xb43"] = new double[] { 0, 100, 0, 0, 50 },
        };
        static string Id(int i) => "xb" + (i + 1);
        /// <summary>Việc đứng trước: nối tiếp trong đoạn chung và trong mỗi nhánh; xb18 (nhánh 1) và xb49 (nhánh 2) cùng mở sau xb17</summary>
        static string AfterOf(int i) => i == 0 ? null : i == 48 ? QuestsJx2TayBac.COMMON_LAST : Id(i - 1);
        /// <summary>Thứ tự đi: đoạn chung, nhánh 1 tới xb41, cả nhánh 2, rồi phần còn lại của nhánh 1 (xb42 chờ nhánh 2 xong)</summary>
        static IEnumerable<int> Order()
        {
            for (int i = 0; i <= 40; i++) yield return i;
            for (int i = 48; i <= 56; i++) yield return i;
            for (int i = 41; i <= 47; i++) yield return i;
        }

        static Game NewGame(double lvl)
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot());
            var g = new Game(c, 1); Assert.IsTrue(g.TestBoost("vodang")); c.Lvl = lvl; c.Xp = 0; g.Refresh(); return g;
        }
        static void Stand(Game g, string id)
        {
            var n = World.Npc(id); Assert.IsNotNull(n, id);
            if (g.Map.Def.Id != n.Map) g.Enter(n.Map, new Pt(n.X, n.Y));
            g.Stop(); g.Player.X = g.Player.Px = n.X; g.Player.Y = g.Player.Py = n.Y + 1; g.Player.Path.Clear(); g.Events.Clear();
            Assert.IsTrue(g.NearNpc(id), "đứng cạnh " + id);
        }

        [Test]
        public void DuLieuTheoServer()
        {
            var qs = QuestsJx2TayBac.QUESTS;
            Assert.AreEqual(57, qs.Count); Assert.AreEqual(57, FAME.Length); Assert.AreEqual(57, XP.Length);
            Assert.AreEqual(558, FAME.Take(17).Sum(), "đoạn 01 tới 08: 558 danh vọng"); Assert.AreEqual(2026, FAME.Skip(17).Sum(), "40 lần trả của hai nhánh: 2.026");
            Assert.AreEqual(34233520, XP.Take(17).Sum()); Assert.AreEqual(174576720, XP.Skip(17).Sum(), "hai nhánh: 174.576.720 kinh nghiệm");
            Assert.AreEqual(550, qs.Sum(q => q.Steps.Sum(s => s.Fame)), "bảy thủ lĩnh cộng 550 danh vọng");
            Assert.AreEqual(3134, FAME.Sum() + 550, "cả 64 lần GivePlayerAward của server");
            for (int i = 0; i < qs.Count; i++)
            {
                var q = qs[i]; string id = Id(i);
                Assert.AreEqual(id, q.Id); Assert.AreSame(q, Quests.QUEST[id]); CollectionAssert.Contains(Quests.QUESTS, q);
                Assert.AreEqual(AfterOf(i), q.After, id + ": việc đứng trước");
                Assert.AreEqual("arc", q.Line); Assert.AreEqual(QuestsJx2TayBac.ARC, q.Arc);
                Assert.AreEqual(id == "xb28" ? 72 : id == "xb54" ? 85 : 70, q.Lvl, id + ": cấp nhận (Khấu Chuẩn 70, Liễu Tùng Vân 72, Diệp Tử Thu 85)");
                Assert.AreEqual(id == "xb42" ? QuestsJx2TayBac.B2_LAST : null, q.After2, id + ": chỉ xb42 chờ nhánh 2");
                Assert.AreEqual(FAME[i], q.FameFix, id + ": danh vọng server"); Assert.AreEqual(FAME[i], q.Fame, id + ": không bị lượt chia đổi số");
                Assert.IsTrue(Points.FixedFame(q), id + ": danh vọng cố định");
                Assert.AreEqual(XP[i], q.Xp, id + ": kinh nghiệm server"); Assert.AreEqual(0, q.Gold, id + ": server không cho tiền");
                CollectionAssert.AreEqual(STEP_FAME.TryGetValue(id, out var sf) ? sf : q.Steps.Select(_ => 0.0).ToArray(), q.Steps.Select(s => s.Fame).ToArray(), id + ": danh vọng thủ lĩnh");
                Assert.IsTrue(World.QuestOpen(q), id + ": mở ở thế giới JX2");
                Assert.IsNotNull(World.Npc(q.Giver), id + " người giao"); Assert.IsNotNull(World.Npc(Quests.ToOf(q)), id + " người nhận trả");
                foreach (var s in q.Steps)
                {
                    if (s.Kind == "talk") { Assert.IsNotNull(World.Npc(s.Npc), id + " gặp " + s.Npc); Assert.That(s.Say, Is.Not.Empty); continue; }
                    if (s.Kind == "give")
                    {
                        Assert.IsNotNull(World.Npc(s.Npc), id + " nộp cho " + s.Npc); Assert.IsNotNull(ItemLooks.Goods(s.Item), s.Item + " có tên, tranh");
                        CollectionAssert.Contains(Shops.NGU_CAC_QUEST, s.Item, s.Item + ": đồ kỹ năng sống bán ở Ngự Các khóa");
                        Assert.AreEqual(1, Shops.Good(Shops.Of(Shops.NGU_CAC_KHOA), s.Item).Price, s.Item + ": 1 linh thạch khóa");
                        continue;
                    }
                    Assert.IsTrue(World.MAP.Has(s.Map) && World.Open(s.Map), id + " map " + s.Map);
                    var m = World.MAP[s.Map];
                    if (s.Kind == "collect" || s.Kind == "kill") Assert.IsTrue(m.Camps.Exists(x => x.Mob == s.Mob), id + " bãi " + s.Mob + " ở " + s.Map);
                    if (s.Kind == "elite") { Assert.IsNotNull(World.MOBS[s.Mob], id + " khuôn thủ lĩnh"); Assert.IsTrue(m.Camps.Exists(x => x.Mob == s.Near), id + " bãi của thủ lĩnh"); }
                    if (s.Kind == "interact") Assert.IsTrue(m.Camps.Exists(x => x.Mob == s.Near), id + " chỗ đặt vật quanh bãi " + s.Near);
                }
            }
            // Đồ tặng đúng lần trả của server: give_wp_award 11, 49, give_zb_award 26, 34, 44, give_ss_award 59, 64; Bách Thảo mật tịch ở Award_XB_55
            CollectionAssert.AreEqual(new[] { "xb11", "xb26", "xb30", "xb40", "xb43", "xb52", "xb57" }, qs.Where(q => q.Tpl != null).Select(q => q.Id).ToArray());
            Assert.AreEqual(QuestsJx2TayBac.BOOK_BACH_THAO, Quests.QUEST["xb48"].Book); Assert.AreEqual(1, qs.Count(q => q.Book.HasValue));
            if (Jx2Items.LoadDefault())
                foreach (var q in qs.Where(q => q.Tpl != null))
                {
                    var ts = q.Tpl.Select(Jx2Items.Get).Where(t => t != null).ToList();
                    Assert.That(ts.Count, Is.GreaterThan(0), q.Id + ": có mẫu đồ trong bảng"); Assert.IsTrue(ts.All(t => t.Slot == ts[0].Slot), q.Id + ": cùng một ô");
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

        /// <summary>Hai nhánh mở cùng lúc sau đoạn 08; nhánh 1 dừng ở xb42 tới khi nhánh 2 xong; cấp 72 ở Liễu Tùng Vân, 85 ở Diệp Tử Thu</summary>
        [Test]
        public void HaiNhanhSongSong()
        {
            var g = NewGame(70); var c = g.C;
            for (int i = 0; i < 17; i++) c.Qdone.Add(Id(i));
            Assert.IsTrue(g.CanAccept(QuestsJx2TayBac.B1_FIRST), "nhánh 1 mở ở Thác Bạt Hoằng"); Assert.IsTrue(g.CanAccept(QuestsJx2TayBac.B2_FIRST), "nhánh 2 mở ở Âu Dương Họa");
            Assert.AreEqual(QuestsJx2TayBac.TBH, Quests.QUEST[QuestsJx2TayBac.B1_FIRST].Giver); Assert.AreEqual(QuestsJx2TayBac.ADH, Quests.QUEST[QuestsJx2TayBac.B2_FIRST].Giver);
            for (int i = 17; i < 27; i++) c.Qdone.Add(Id(i));
            Assert.IsFalse(g.CanAccept("xb28"), "Liễu Tùng Vân đòi cấp 72"); c.Lvl = 72; Assert.IsTrue(g.CanAccept("xb28"));
            for (int i = 27; i < 41; i++) c.Qdone.Add(Id(i));
            Assert.IsFalse(g.CanAccept("xb42"), "Tôn Phương Nhân chờ nhánh 2 xong"); Assert.AreEqual(QuestsJx2TayBac.B2_LAST, g.AfterWait(Quests.QUEST["xb42"]));
            Stand(g, QuestsJx2TayBac.TPN); Assert.IsFalse(g.Offers(QuestsJx2TayBac.TPN).Exists(q => q.Id == "xb42"));
            for (int i = 48; i < 53; i++) c.Qdone.Add(Id(i));
            Assert.IsFalse(g.CanAccept("xb54"), "Diệp Tử Thu đòi cấp 85"); c.Lvl = 85; Assert.IsTrue(g.CanAccept("xb54"));
            for (int i = 53; i < 57; i++) c.Qdone.Add(Id(i));
            Assert.IsNull(g.AfterWait(Quests.QUEST["xb42"])); Assert.IsTrue(g.CanAccept("xb42"), "nhánh 2 xong thì nhận được");
        }

        [Test]
        public void DiHetChuoiBangLenhCongKhai()
        {
            bool items = Jx2Items.LoadDefault(), books = Jx2Books.LoadDefault();
            const double L = 90;
            var g = NewGame(69); var c = g.C; g.Refresh();
            Stand(g, "jx200_36"); Assert.IsFalse(g.CanAccept(QuestsJx2TayBac.FIRST), "dưới cấp 70 Khấu Chuẩn chưa giao");
            c.Lvl = L; c.Xp = 0; g.Refresh();
            void Step(int n = 1) { for (int i = 0; i < n; i++) { g.Tick(DT); g.Events.Clear(); } }
            void Heal() { g.Player.Hp = g.Player.St.HpMax; g.Player.Mp = g.Player.St.MpMax; }
            double fame0 = c.Fame;
            foreach (int i in Order())
            {
                var q = QuestsJx2TayBac.QUESTS[i]; string id = q.Id;
                Stand(g, q.Giver); Assert.IsTrue(g.CanAccept(id), id + " nhận được"); Assert.AreEqual("!", g.NpcMark(q.Giver), id + ": người giao có dấu !");
                Assert.IsTrue(g.AcceptQuest(id), id);
                for (int k = 0; k < q.Steps.Count; k++)
                {
                    var s = q.Steps[k]; Assert.AreSame(s, g.Qstep(id), id + " bước " + k); double f0 = c.Fame; string w = id + " bước " + k + " (" + s.Kind + "): ";
                    switch (s.Kind)
                    {
                        case "talk":
                            Assert.AreEqual(s.Npc, g.QuestWhere(id).Npc, w + "Tới nơi chỉ tới người cần gặp");
                            Stand(g, s.Npc); Assert.IsTrue(g.TalkWaiting(s.Npc), w); Assert.AreEqual("?", g.NpcMark(s.Npc), w + "dấu ?"); Assert.That(g.Talk(s.Npc), Is.Not.Empty, w + "có lời");
                            break;
                        case "give":
                            // Đồ kỹ năng sống mua ở Ngự Các khóa, 1 linh thạch khóa mỗi món
                            Stand(g, s.Npc); StringAssert.Contains("Còn thiếu", g.Talk(s.Npc), w + "thiếu món thì nhắc");
                            c.LsK += s.Need; Assert.IsTrue(g.BuyGoods(Shops.NGU_CAC_KHOA, s.Item, s.Need), w + "mua ở Ngự Các khóa");
                            g.Talk(s.Npc); Assert.AreEqual(0, g.GoodsHave(s.Item, true) + g.GoodsHave(s.Item, false), w + "đã nộp đủ");
                            break;
                        case "elite":
                            // Thủ lĩnh hạ thật (đi qua Game.KillMob): chỗ hiện quanh bãi của map, danh vọng của bước cộng ngay khi hạ
                            if (g.Map.Def.Id != s.Map) g.Enter(s.Map);
                            var o = g.Qobjs.Find(x => x.Quest == id && x.Kind == "elite"); Assert.IsNotNull(o, w + "có chỗ thủ lĩnh hiện");
                            g.Player.X = g.Player.Px = o.X; g.Player.Y = g.Player.Py = o.Y + 2; g.Player.Path.Clear(); Step(3);
                            var b = g.Mobs.Find(x => x.Id == o.Mob && x.Hp > 0); Assert.IsNotNull(b, w + s.Obj + " hiện ra"); Assert.AreEqual(s.Obj, b.Name);
                            var p = g.Player; p.X = p.Px = b.X + 1; p.Y = p.Py = b.Y; p.Path.Clear(); b.Hp = 1; Heal(); g.Attack(b.Id);
                            for (int t = 0; t < 600 && b.Hp > 0 && !g.Dead; t++) { Step(); Heal(); }
                            Assert.IsFalse(g.Dead, w + "chết khi đánh " + b.Name); g.Stop();
                            break;
                        default:
                            // Hạ quái, thu vật, điều tra dùng luật chung đã có test riêng (KiemMonQuanTests, TrinhQuanChiTests): coi như xong
                            c.Quests[id].Step = k + 1; c.Quests[id].N = 0; break;
                    }
                    Assert.That(g.QuestReady(id) || c.Quests[id].Step == k + 1, w + "qua bước");
                    Assert.AreEqual(s.Fame, c.Fame - f0, 1e-9, w + "danh vọng của bước");
                }
                Assert.IsTrue(g.QuestReady(id), id + " xong mọi bước");
                Stand(g, Quests.ToOf(q)); Assert.AreEqual("?", g.NpcMark(Quests.ToOf(q)), id + ": người nhận trả có dấu ?");
                c.Lvl = L; c.Xp = 0; g.Refresh();
                double f1 = c.Fame, m0 = c.Money; int bag0 = c.Bag.Count, book0 = c.Books?.Count ?? 0;
                Assert.IsTrue(g.TurnIn(id), "trả " + id); Assert.IsTrue(g.IsDone(id));
                Assert.AreEqual(FAME[i], c.Fame - f1, 1e-9, id + ": danh vọng lúc trả");
                // Kinh nghiệm đúng số server: cộng các cấp vừa lên (đường cong cấp 70 tới 99 đang được sửa theo server ở việc khác) với phần dư
                double got = c.Xp; for (double l = L; l < c.Lvl; l++) got += World.XpNeed(l, c.Rebirth);
                Assert.AreEqual(XP[i], got, 1e-6, id + ": kinh nghiệm");
                Assert.AreEqual(m0, c.Money, id + ": không có tiền");
                var tp = g.QuestTpl(q);
                if (q.Tpl != null && items)
                {
                    Assert.IsNotNull(tp, id + ": có món hợp nhân vật"); Assert.AreEqual(bag0 + 1, c.Bag.Count, id + ": nhận một món");
                    var it = c.Bag[c.Bag.Count - 1]; CollectionAssert.Contains(q.Tpl, it.T, id + ": món đúng bảng server"); Assert.AreEqual(true, it.Bind, id + ": món khóa");
                    if (tp.Sex != 0) Assert.AreEqual(c.Gender == "nu" ? 2 : 1, tp.Sex, id + ": đúng giới tính");
                }
                else if (q.Tpl == null) Assert.IsNull(tp);
                if (q.Book.HasValue && books) { Assert.AreEqual(book0 + 1, c.Books.Count, id + ": nhận mật tịch"); Assert.AreEqual(q.Book.Value, c.Books[c.Books.Count - 1].N); }
            }
            Assert.AreEqual(3134, c.Fame - fame0, 1e-9, "cả 64 lần thưởng của server: 2.584 lúc trả, 550 khi hạ thủ lĩnh");
            Assert.IsFalse(g.Available().Exists(q => q.Arc == QuestsJx2TayBac.ARC), "hết việc của chuỗi");
        }

        /// <summary>Vũ khí dòng Phong, dòng Tinh (give_wp_award(11), (49)) theo loại vũ khí của nhánh, không có thì của phái; quần Chỉ Trần Trang theo giới tính</summary>
        [Test]
        public void DoTangTheoNhanVat()
        {
            if (!Jx2Items.LoadDefault()) Assert.Ignore("chưa có Jx2Data/items.tsv");
            var g = NewGame(90); var c = g.C;
            var b = Skills.Branch(c.Sect, c.Branch); var want = b?.WeaponTypes != null && b.WeaponTypes.Count > 0 ? b.WeaponTypes[0] : Skills.SECTS[c.Sect].EntryWeaponTypes[0];
            foreach (var id in new[] { "xb11", "xb43" })
            {
                var t = g.QuestTpl(Quests.QUEST[id]); Assert.IsNotNull(t, id); Assert.AreEqual("weapon", t.Slot, id);
                Assert.AreEqual(want, t.WType, id + ": loại vũ khí của nhánh hay của phái");
            }
            var quan = g.QuestTpl(Quests.QUEST["xb26"]); Assert.AreEqual("pants", quan.Slot); Assert.AreEqual(c.Gender == "nu" ? 2 : 1, quan.Sex);
            c.Gender = c.Gender == "nu" ? "nam" : "nu"; Assert.AreEqual(c.Gender == "nu" ? 2 : 1, g.QuestTpl(Quests.QUEST["xb26"]).Sex, "đổi giới tính thì đổi bản");
        }
    }
}
