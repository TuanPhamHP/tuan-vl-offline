using System.Linq;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    /// <summary>
    /// Chuỗi nhập môn bảy phái (Data/QuestsJx2NhapMon.cs, docs/thiet-ke/nhiem-vu-tay-bac-phai.md mục 3, nhiem-vu-tieu-ngao.md mục 6): chỉ nhận khi
    /// đang ở đúng phái (QuestDef.Sect), 10 danh vọng cố định và áo, mũ phái theo giới tính như server, nộp tiền, Hiệp Thiếu Kiếm, Cuộn Băng, NPC
    /// đứng ô đi tới được, đi hết từng chuỗi bằng lệnh công khai
    /// </summary>
    public class NhapMonTests
    {
        [SetUp] public void Jx2() => World.JX2_ONLY = true;
        /// <summary>Áo, mũ phái server tặng (AddItem(0,109,…), AddItem(0,108,…) của faction_main_*.lua): mẫu body 1 (nam), body 3 (nữ); Thiếu Lâm chỉ
        /// có nam, Nga Mi chỉ có nữ</summary>
        static readonly System.Collections.Generic.Dictionary<string, string[]> GIFT = new System.Collections.Generic.Dictionary<string, string[]>
        {
            ["nm_thieulam"] = new[] { "109_73", "108_73" }, ["nm_vodang"] = new[] { "109_74|109_82", "108_74|108_82" }, ["nm_ngami"] = new[] { "109_81", "108_81" },
            ["nm_caibang"] = new[] { "109_75|109_83", "108_75|108_83" }, ["nm_duongmon"] = new[] { "109_76|109_84", "108_76|108_84" },
            ["nm_ngudoc"] = new[] { "109_125|109_127", "108_123|108_125" }, ["nm_duonggia"] = new[] { "109_105|109_107", "108_105|108_107" },
        };
        [TearDown] public void Legacy() => World.JX2_ONLY = false;

        static Game NewGame(string sect)
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot());
            var g = new Game(c, 1); Assert.IsTrue(g.TestBoost(sect)); c.Lvl = 12; c.Xp = 0; g.Refresh(); return g;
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
            var qs = QuestsJx2NhapMon.QUESTS;
            Assert.AreEqual(7, qs.Count);
            CollectionAssert.AreEquivalent(new[] { "thieulam", "vodang", "ngami", "caibang", "duongmon", "ngudoc", "duonggia" }, qs.Select(q => q.Sect));
            foreach (var q in qs)
            {
                Assert.AreSame(q, Quests.QUEST[q.Id]); Assert.IsTrue(Skills.JOINABLE.Contains(q.Sect), q.Id);
                Assert.AreEqual(10, q.FameFix, q.Id + ": 10 danh vọng như ModifyReputation(10) của server"); Assert.AreEqual(10, q.Fame, q.Id);
                Assert.IsTrue(World.QuestOpen(q), q.Id); Assert.IsNotNull(World.Npc(q.Giver), q.Id + " người giao"); Assert.IsNotNull(World.Npc(Quests.ToOf(q)), q.Id + " người trả");
                // Quà như server: áo, mũ phái theo giới tính, không có thưởng chung (kinh nghiệm, tiền, tinh thiết, thuốc)
                CollectionAssert.AreEqual(GIFT[q.Id], q.Gift, q.Id + ": áo, mũ phái"); Assert.AreEqual(0, q.Xp, q.Id + ": server không cho kinh nghiệm"); Assert.AreEqual(0, q.Gold, q.Id);
                Assert.IsNull(q.Iron, q.Id); Assert.IsNull(q.Pots, q.Id);
                if (Jx2Items.Loaded) foreach (var gf in q.Gift)
                {
                    var two = gf.Split('|'); var nam = Jx2Items.Get(two[0]); var nu = two.Length > 1 ? Jx2Items.Get(two[1]) : null;
                    Assert.IsNotNull(nam, q.Id + " " + two[0]); Assert.IsTrue(ThoiTrang.IsSlot(nam.Slot), q.Id + ": ngoại trang " + nam.Slot);
                    if (nu != null) { Assert.AreEqual(1, nam.Sex, two[0] + " dáng nam"); Assert.AreEqual(2, nu.Sex, two[1] + " dáng nữ"); Assert.AreEqual(nam.Slot, nu.Slot); }
                    else Assert.IsTrue(two.Length == 1, q.Id + " " + gf);
                }
                foreach (var s in q.Steps)
                {
                    if (s.Kind == "talk" || s.Kind == "give")
                    {
                        Assert.IsNotNull(World.Npc(s.Npc), q.Id + " gặp " + s.Npc);
                        // Nộp tiền như Pay của server, Hiệp Thiếu Kiếm bán ở tiệm vũ khí (cửa hàng 33), món kỹ năng sống bán ở Ngự Các khóa
                        if (s.Kind == "give" && s.Item == Quests.GIVE_MONEY) Assert.That(s.Need, Is.EqualTo(50).Or.EqualTo(100), q.Id + ": tiền nộp");
                        else if (s.Kind == "give" && s.Item == QuestsJx2NhapMon.HIEP_THIEU_KIEM) Assert.IsTrue(System.Array.Exists(Jx2Shops.SHOP["33"].Wares, w => w.T == s.Item), "Hiệp Thiếu Kiếm bán ở tiệm vũ khí");
                        else if (s.Kind == "give") CollectionAssert.Contains(Shops.NGU_CAC_QUEST, s.Item);
                        continue;
                    }
                    var m = World.MAP[s.Map]; Assert.IsNotNull(m, q.Id + " map " + s.Map);
                    Assert.IsTrue(m.Camps.Exists(x => x.Mob == (s.Kind == "collect" ? s.Mob : s.Near)), q.Id + " bãi " + s.Mob + " ở " + s.Map);
                }
            }
            Assert.AreEqual(23, QuestsJx2.QUESTS.Count(q => !Points.FixedFame(q)), "23 việc JX2 cũ giữ số chia");
        }

        [Test]
        public void NpcDungODiToiDuoc()
        {
            var g = NewGame("thieulam");
            foreach (var n in QuestsJx2NhapMon.NPCS)
            {
                Assert.AreSame(n, World.Npc(n.Id), n.Id); Assert.IsTrue(QuestsJx2.IsNpc(n.Id), n.Id + ": không nhận thư sư môn");
                var jx = Jx2Maps.ALL[n.Map]; Assert.AreEqual(0, jx.Block()[(int)n.Y * jx.N + (int)n.X], n.Id + " đứng trên ô chặn");
                Assert.AreEqual(1, World.NpcsOf(n.Map).Count(o => (int)o.X == (int)n.X && (int)o.Y == (int)n.Y), n.Id + " chung ô");
                g.Enter(n.Map); g.Events.Clear();
                Assert.That(PathFind.FindPath(g.Map, g.Map.Entry, new Pt(n.X, n.Y)).Count, Is.GreaterThan(0), n.Id + ": đi tới được từ cửa map");
            }
        }

        [Test]
        public void AoMuTheoGioiTinh()
        {
            if (!Jx2Items.Loaded) Assert.Ignore("chưa có Jx2Data/items.tsv");
            var g = NewGame("vodang"); var q = Quests.QUEST["nm_vodang"];
            g.C.Gender = "nam"; CollectionAssert.AreEqual(new[] { "109_74", "108_74" }, g.QuestGiftTpls(q).Select(t => t.Id).ToArray(), "nam: Bát Quái Đạo y, Thanh phong quán");
            g.C.Gender = "nu"; CollectionAssert.AreEqual(new[] { "109_82", "108_82" }, g.QuestGiftTpls(q).Select(t => t.Id).ToArray(), "nữ: Tĩnh Tính Đạo y, Bạch Hồng quán");
            Assert.AreEqual("Tĩnh Tính Đạo y", Jx2Items.Get("109_82").Name); Assert.AreEqual("Bạch Hồng quán", Jx2Items.Get("108_82").Name);
            // Server không có dáng nữ cho áo Thiếu Lâm, dáng nam cho áo Nga Mi: giới kia không nhận món mặc không được
            g.C.Gender = "nu"; Assert.AreEqual(0, g.QuestGiftTpls(Quests.QUEST["nm_thieulam"]).Count, "nữ không nhận áo Thiếu Lâm dáng nam");
            g.C.Gender = "nam"; Assert.AreEqual(0, g.QuestGiftTpls(Quests.QUEST["nm_ngami"]).Count, "nam không nhận áo Nga Mi dáng nữ");
        }

        [Test]
        public void TuiThieuOChuaTra()
        {
            if (!Jx2Items.Loaded) Assert.Ignore("chưa có Jx2Data/items.tsv");
            var g = NewGame("caibang"); var c = g.C; var q = Quests.QUEST["nm_caibang"];
            Stand(g, q.Giver); Assert.IsTrue(g.AcceptQuest(q.Id)); c.Quests[q.Id].Step = q.Steps.Count;
            // Áo và mũ cần hai ô trống: còn một ô thì chưa trả được, như món tặng của chuỗi Tây Bắc
            var filler = Jx2Items.Get(QuestsJx2NhapMon.HIEP_THIEU_KIEM);
            while (Chars.BagFree(c) > 1) c.Bag.Add(Items.FromTpl(filler, c.NextId++, c.Sect));
            Stand(g, Quests.ToOf(q)); Assert.IsFalse(g.TurnIn(q.Id), "còn một ô thì chưa trả"); Assert.IsFalse(g.IsDone(q.Id));
            c.Bag.RemoveAt(c.Bag.Count - 1); Assert.IsTrue(g.TurnIn(q.Id), "đủ hai ô thì trả được");
        }

        [Test]
        public void ChiNhanKhiDungPhai()
        {
            var g = NewGame("vodang");
            Assert.IsFalse(g.CanAccept("nm_thieulam"), "phái khác không nhận"); Assert.IsTrue(g.CanAccept("nm_vodang"));
        }

        [Test]
        public void DiHetChuoiBangLenhCongKhai()
        {
            foreach (var q in QuestsJx2NhapMon.QUESTS)
            {
                // Nga Mi chỉ có áo, mũ dáng nữ (server chỉ nhận nữ), các phái khác thử với nhân vật nam
                var g = NewGame(q.Sect); var c = g.C; string id = q.Id; c.Gender = q.Sect == "ngami" ? "nu" : "nam";
                Stand(g, q.Giver); Assert.IsTrue(g.CanAccept(id), id + " nhận được"); Assert.IsTrue(g.AcceptQuest(id), id);
                for (int k = 0; k < q.Steps.Count; k++)
                {
                    var s = q.Steps[k]; Assert.AreSame(s, g.Qstep(id), id + " bước " + k);
                    if (s.Kind == "give" && s.Item == Quests.GIVE_MONEY)
                    {
                        // Thiếu tiền thì NPC nhắc, chưa qua bước; đủ thì trừ đúng số
                        Stand(g, s.Npc); c.Money = s.Need - 1; g.Talk(s.Npc); Assert.AreEqual(k, c.Quests[id].Step, id + ": thiếu tiền");
                        c.Money = s.Need + 7; g.Talk(s.Npc); Assert.AreEqual(7, c.Money, id + ": nộp " + s.Need + " đồng");
                    }
                    else if (s.Kind == "give" && s.Item == QuestsJx2NhapMon.HIEP_THIEU_KIEM)
                    {
                        // Hiệp Thiếu Kiếm mua ở tiệm vũ khí bằng lệnh mua hàng, nộp thì món rời túi
                        Stand(g, s.Npc); g.Talk(s.Npc); Assert.AreEqual(k, c.Quests[id].Step, id + ": chưa có Hiệp Thiếu Kiếm");
                        Stand(g, "jx200_01"); c.Money += 1000; Assert.IsNotNull(g.BuyWare("jx200_01", s.Item), "mua Hiệp Thiếu Kiếm");
                        Assert.AreEqual(1, g.BagTpl(s.Item).Count); Stand(g, s.Npc); g.Talk(s.Npc); Assert.AreEqual(0, g.BagTpl(s.Item).Count, "đã nộp kiếm");
                    }
                    else if (s.Kind == "give") { Stand(g, s.Npc); c.LsK += s.Need; Assert.IsTrue(g.BuyGoods(Shops.NGU_CAC_KHOA, s.Item, s.Need), id + " mua " + s.Item); g.Talk(s.Npc); }
                    else if (s.Kind == "talk") { Stand(g, s.Npc); Assert.IsTrue(g.TalkWaiting(s.Npc), id + " chờ gặp " + s.Npc); g.Talk(s.Npc); }
                    else { c.Quests[id].Step = k + 1; c.Quests[id].N = 0; }
                }
                Assert.IsTrue(g.QuestReady(id), id + " xong mọi bước");
                Stand(g, Quests.ToOf(q)); double f0 = c.Fame, x0 = c.Xp, l0 = c.Lvl, m0 = c.Money; int b0 = c.Bag.Count;
                Assert.IsTrue(g.TurnIn(id), "trả " + id); Assert.AreEqual(10, c.Fame - f0, id + ": danh vọng");
                Assert.AreEqual(x0, c.Xp, id + ": không kinh nghiệm"); Assert.AreEqual(l0, c.Lvl); Assert.AreEqual(m0, c.Money, id + ": không tiền");
                // Áo, mũ phái vào túi, khóa, đúng mẫu theo giới tính của nhân vật
                if (Jx2Items.Loaded)
                {
                    Assert.AreEqual(b0 + 2, c.Bag.Count, id + ": nhận áo, mũ");
                    var want = GIFT[id].Select(x => { var two = x.Split('|'); return two.Length > 1 && c.Gender == "nu" ? two[1] : two[0]; }).ToArray();
                    CollectionAssert.AreEqual(want, c.Bag.Skip(b0).Select(it => it.T).ToArray(), id + ": đúng mẫu");
                    Assert.IsTrue(c.Bag.Skip(b0).All(it => it.Bind == true && ThoiTrang.IsSlot(it.Slot)), id + ": ngoại trang khóa");
                }
            }
        }
    }
}
