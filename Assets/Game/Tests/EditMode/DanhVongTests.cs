// Danh vọng ba phe Thiên Hành Tiêu Cục, Lục Phiến Môn, Tụ Bảo Trai (Data/DanhVong.cs, Sim/Game.DanhVong.cs; docs/thiet-ke/danh-vong.md)
using System;
using System.Linq;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Save;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class DanhVongTests
    {
        bool jx2Was;
        [SetUp] public void Jx2() { jx2Was = World.JX2_ONLY; World.JX2_ONLY = true; }
        [TearDown] public void Restore() => World.JX2_ONLY = jx2Was;

        const double DT = 0.05;
        static Game NewGame(double lvl = 85)
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot());
            var g = new Game(c, 1); Assert.IsTrue(g.TestBoost("vodang")); c.Lvl = lvl; g.Refresh(); return g;
        }
        static void Stand(Game g, string id)
        {
            var n = World.Npc(id); Assert.IsNotNull(n, id);
            if (g.Map.Def.Id != n.Map) g.Enter(n.Map, new Pt(n.X, n.Y));
            g.Player.X = g.Player.Px = n.X; g.Player.Y = g.Player.Py = n.Y + 1; g.Player.Path.Clear(); g.Events.Clear();
            Assert.IsTrue(g.NearNpc(id), "đứng cạnh " + id);
        }
        static void Step(Game g, int n = 1) { for (int i = 0; i < n; i++) { g.Tick(DT); g.Events.Clear(); if (!g.Dead) g.Player.Hp = g.Player.St.HpMax; } }
        static void Take(Game g, string id) { var q = Quests.QUEST[id]; Stand(g, q.Giver); Assert.IsTrue(g.AcceptQuest(id), id + ": " + g.DvAcceptWhy(q)); }
        static void Give(Game g, string id) { var q = Quests.QUEST[id]; Stand(g, Quests.ToOf(q)); Assert.IsTrue(g.QuestReady(id), id + " chưa xong bước"); Assert.IsTrue(g.TurnIn(id), "trả " + id); }
        /// <summary>Coi như xong mọi bước của việc đang giữ (bước đánh quái, thu vật có test riêng)</summary>
        static void Finish(Game g, string id) { g.C.Quests[id].Step = Quests.QUEST[id].Steps.Count; g.C.Quests[id].N = 0; }
        static void Run(Game g, string id) { Take(g, id); if (!g.QuestReady(id)) Finish(g, id); Give(g, id); }
        static void OpenAll(Game g) { for (int f = 0; f < 3; f++) foreach (var q in DanhVong.Intro(f)) Run(g, q.Id); }

        [Test]
        public void DuLieu()
        {
            Assert.AreEqual(3, DanhVong.FACTIONS.Length); Assert.AreEqual(26, DanhVong.QUESTS.Count);
            Assert.AreEqual(new[] { 3327.0, 3328, 3329 }, DanhVong.FACTIONS.Select(f => f.Task).ToArray());
            Assert.AreEqual(new[] { 3074, 3075, 3076 }, DanhVong.FACTIONS.Select(f => f.Shop).ToArray());
            for (int f = 0; f < 3; f++)
            {
                Assert.AreEqual(ThoiTrang.KeyPop(DanhVong.FACTIONS[f].Task), DanhVong.Key(f), "khóa danh vọng trùng khóa tiệm đọc");
                Assert.AreEqual(ThoiTrang.PopName(DanhVong.FACTIONS[f].Task), DanhVong.FACTIONS[f].Name);
                Assert.AreEqual(4, DanhVong.Repeats(f).Count, "ba việc ngày, một việc tuần");
                Assert.AreEqual(1, DanhVong.Repeats(f).Count(q => DanhVong.Meta(q.Id).Kind == DanhVong.K_WEEK));
                var intro = DanhVong.Intro(f); Assert.IsTrue(intro.Last().Steps.Count == 0 && DanhVong.Meta(intro.Last().Id).Opens, "việc cuối mở danh vọng");
                Assert.AreEqual(1, intro.Count(q => DanhVong.Meta(q.Id).Opens));
            }
            Assert.AreEqual(new[] { 0.0, 2000, 6000, 13000, 24000, 40000 }, DanhVong.TIERS);
            Assert.AreEqual("Công danh lớn lao", DanhVong.TierName(13000)); Assert.AreEqual("Bộc lộ tài năng", DanhVong.TierName(5999)); Assert.AreEqual("Sơ xuất mao lư", DanhVong.TierName(0));
            // Mốc mở hàng của ba tiệm nằm trong bảng mức
            foreach (var s in ThoiTrang.UL_SHOPS.Where(s => s.Kind == "dv")) foreach (var e in s.Ex) { var x = ThoiTrang.UlEx(e); CollectionAssert.Contains(DanhVong.TIERS, x.PopMin); }
            // Mọi nhiệm vụ nằm trong bảng tra, người giao và người nhận trả có thật, map, quái có thật; không vào Quests.QUESTS
            foreach (var q in DanhVong.QUESTS)
            {
                Assert.AreSame(q, Quests.QUEST[q.Id]); Assert.IsFalse(Quests.QUESTS.Contains(q), q.Id + " không vào QUESTS");
                Assert.IsNotNull(World.Npc(q.Giver), q.Id + " người giao"); Assert.IsNotNull(World.Npc(Quests.ToOf(q)), q.Id + " người nhận");
                Assert.IsTrue(World.IsTown(World.Npc(q.Giver).Map) && World.IsTown(World.Npc(Quests.ToOf(q)).Map), q.Id + " NPC đứng ở thành");
                CollectionAssert.Contains(Quests.ByGiver(q.Giver), q);
                Assert.IsTrue(World.QuestOpen(q), q.Id + " mở ở thế giới JX2");
                foreach (var s in q.Steps)
                {
                    if (s.Kind == "talk") { Assert.IsTrue(World.IsTown(World.Npc(s.Npc)?.Map), q.Id + " gặp " + s.Npc); continue; }
                    Assert.IsTrue(World.MAP.Has(s.Map) && World.Open(s.Map), q.Id + " map " + s.Map);
                    if (s.Kind == "kill") Assert.IsTrue(World.MAP[s.Map].Camps.Exists(x => x.Mob == s.Mob), q.Id + " bãi " + s.Mob + " ở " + s.Map);
                    if (s.Kind == "elite") Assert.IsNotNull(World.MOBS[s.Mob], q.Id + " khuôn thủ lĩnh");
                }
            }
            // Bốn NPC ở Đại Lý phủ, đứng ô đi được, không chung ô, đi bộ tới được
            var m = Jx2Maps.ALL[DanhVong.NPC_MAP]; var blk = m.Block(); var g = NewGame(); g.Enter(DanhVong.NPC_MAP); g.Events.Clear();
            foreach (var n in DanhVong.NPCS)
            {
                Assert.AreSame(n, World.Npc(n.Id)); Assert.AreEqual(DanhVong.NPC_MAP, n.Map);
                Assert.AreEqual(0, blk[(int)n.Y * m.N + (int)n.X], n.Id + " đứng trên ô chặn");
                Assert.AreEqual(1, World.NpcsOf(n.Map).Count(o => (int)o.X == (int)n.X && (int)o.Y == (int)n.Y), n.Id + " chung ô");
                g.GoNpc(n.Id); for (int i = 0; i < 20 * 120 && !g.NearNpc(n.Id); i++) { g.Tick(DT); g.Events.Clear(); }
                Assert.IsTrue(g.NearNpc(n.Id), "đi bộ tới " + n.Id);
            }
            // Model theo mẫu server (vòng D4): Thiên Khải 天王副帮主 (texture 023b, không mượn 天王帮主), Trư Tiểu Bạch 小白公猪 (enemy 222)
            Assert.AreEqual(Jx2Npcs.DV_THIENKHAI, World.Npc(DanhVong.NPC_TK).Look.Model); StringAssert.Contains("passby_023_023a_023b", Jx2Npcs.DV_THIENKHAI);
            Assert.AreEqual(Jx2Npcs.DV_TRUTIEUBACH, World.Npc(DanhVong.NPC_TTB).Look.Model); StringAssert.Contains("enemy_222_", Jx2Npcs.DV_TRUTIEUBACH);
            for (int f = 0; f < 3; f++) Assert.AreEqual(f, DanhVong.FactionOfNpc(DanhVong.FACTIONS[f].Npc));
            // Vật phẩm danh vọng: món hàng dùng được, icon client
            foreach (var id in DanhVong.GOODS) { Assert.IsNotNull(ItemLooks.Goods(id), id); Assert.IsTrue(Shops.Usable(id), id); StringAssert.StartsWith("jx2goods:", ItemLooks.Goods(id).Art); }
            Assert.AreEqual(0.012, DanhVong.BSM_P, 1e-9, "Bạc 3% × 400/1000");
        }

        [Test]
        public void ChuoiDanNhapMoDanhVong()
        {
            var g = NewGame(79); var q344 = Quests.QUEST["dv344"];
            Stand(g, DanhVong.NPC_TK);
            Assert.IsFalse(g.CanAccept("dv344"), "dưới cấp 80"); CollectionAssert.DoesNotContain(g.Offers(DanhVong.NPC_TK), q344);
            g.C.Lvl = 80; Assert.IsTrue(g.CanAccept("dv344")); CollectionAssert.Contains(g.Offers(DanhVong.NPC_TK), q344); Assert.AreEqual("!", g.NpcMark(DanhVong.NPC_TK));
            Assert.IsFalse(g.CanAccept("dv345"), "phải xong việc trước");
            Assert.IsFalse(g.CanAccept("dv358"), "việc ngày cần mở danh vọng"); StringAssert.Contains("hướng dẫn danh vọng", g.DvAcceptWhy(Quests.QUEST["dv358"]));
            double xp0 = g.C.Xp; int lv0 = (int)g.C.Lvl;
            Run(g, "dv344"); Assert.IsTrue(g.IsDone("dv344")); Assert.IsTrue(g.C.Lvl > lv0 || g.C.Xp > xp0, "100.000 kinh nghiệm JX2 quy theo cấp");
            // 345 trả ở Bách Hiểu Sinh (Đại Lý phủ), 346 do Bách Hiểu Sinh giao
            Take(g, "dv345"); Assert.IsTrue(g.QuestReady("dv345")); Assert.AreEqual("?", g.NpcMark(VanSuc.GUIDE_NPC)); Give(g, "dv345");
            Run(g, "dv346");
            // 347: Thiên Âm ác Đồ hiện ra ở Thiên Âm Thánh Địa (map không có bãi), hạ thì xong bước
            Take(g, "dv347"); var s = g.Qstep("dv347"); Assert.AreEqual("elite", s.Kind); Assert.AreEqual("jx6400", s.Map);
            g.Enter("jx6400"); g.Events.Clear(); var o = g.Qobjs.Find(x => x.Quest == "dv347"); Assert.IsNotNull(o, "chỗ thủ lĩnh");
            g.Player.X = g.Player.Px = o.X + 1; g.Player.Y = g.Player.Py = o.Y; g.Player.Path.Clear(); Step(g, 2);
            var boss = g.Mobs.Find(mm => mm.Id == o.Mob && mm.Hp > 0); Assert.IsNotNull(boss, "thủ lĩnh hiện ra"); Assert.AreEqual(DanhVong.NAME_TIEU_KY, boss.Name);
            boss.Hp = 1; g.Attack(boss.Id); for (int i = 0; i < 200 && !g.QuestReady("dv347"); i++) Step(g); Assert.IsTrue(g.QuestReady("dv347"), "hạ Thiên Âm ác Đồ là xong");
            Give(g, "dv347");
            Assert.IsFalse(g.DvOpen(0)); Assert.AreEqual(0, g.DvPoints(0));
            Run(g, "dv348");
            Assert.IsTrue(g.DvOpen(0)); Assert.AreEqual(2000, g.DvPoints(0)); Assert.AreEqual("Bộc lộ tài năng", DanhVong.TierName(g.DvPoints(0)));
            Assert.IsFalse(g.DvOpen(1)); Assert.IsFalse(g.CanAccept("dv348"), "dẫn nhập chỉ làm một lần");
            // Tiệm 3074 mở Tinh Hoa cấp 4 (40 vàng, từ 2.000), uẩn linh cấp 7 còn khóa (13.000)
            var shop = ThoiTrang.UlShop(3074); g.C.Money = 1e12;
            Assert.IsNull(g.TtUlBuyWhy(3074, 0), g.TtUlBuyWhy(3074, 0)); Assert.IsTrue(g.TtUlBuy(3074, 0));
            Assert.AreEqual(1, g.GoodsHave(ThoiTrang.TINH_HOA4, true), "Tinh Hoa khóa");
            int u7 = Array.FindIndex(shop.Wares, w => w.StartsWith("148_")); StringAssert.Contains("13.000", g.TtUlBuyWhy(3074, u7));
            // Lưu, nạp lại giữ danh vọng và cờ mở
            var g2 = new Game(SaveFile.Parse(SaveFile.Serialize(g.C), g.C.Epoch), 1); Assert.IsTrue(g2.DvOpen(0)); Assert.AreEqual(2000, g2.DvPoints(0));
        }

        [Test]
        public void ViecNgayTuan()
        {
            var g = NewGame(); OpenAll(g);
            for (int f = 0; f < 3; f++) Assert.AreEqual(2000, g.DvPoints(f), "mở cả ba phe");
            // Việc ngày: mỗi việc một lần mỗi ngày, +100
            foreach (var id in new[] { "dv358", "dv359", "dv360" }) Run(g, id);
            Assert.AreEqual(2300, g.DvPoints(0)); Assert.IsTrue(g.DvDoneToday("dv358"));
            Assert.IsFalse(g.CanAccept("dv358")); StringAssert.Contains("Ngày mai", g.DvAcceptWhy(Quests.QUEST["dv358"]));
            // Việc tuần lặp tới 10 lần
            for (int i = 0; i < DanhVong.WEEK_MAX; i++) Run(g, "dv361");
            Assert.AreEqual(3300, g.DvPoints(0)); Assert.AreEqual(10, g.DvWeekN("dv361"));
            Assert.IsFalse(g.CanAccept("dv361")); StringAssert.Contains("Tuần sau", g.DvAcceptWhy(Quests.QUEST["dv361"]));
            // Qua ngày: việc ngày nhận lại được; qua tuần: việc tuần đếm lại
            g.C.Epoch += 86400e3; Assert.IsTrue(g.CanAccept("dv358"));
            g.C.Epoch += 7 * 86400e3; Assert.AreEqual(0, g.DvWeekN("dv361")); Assert.IsTrue(g.CanAccept("dv361"));
            // Việc giữ qua đêm vẫn trả được, tính cho ngày trả
            Take(g, "dv362"); g.C.Epoch += 86400e3; Finish(g, "dv362"); Give(g, "dv362"); Assert.IsTrue(g.DvDoneToday("dv362")); Assert.AreEqual(2100, g.DvPoints(1));
            // Bước hạ quái đếm quái đúng loại ở bãi
            Take(g, "dv369"); var st = g.Qstep("dv369"); Assert.AreEqual("kill", st.Kind); Assert.AreEqual("jxm_2502", st.Mob);
            // Dạ yến: gặp ba người ở ba thành theo thứ tự
            Take(g, "dv368");
            foreach (var who in new[] { "jx200_44", "jx100_29", "jx300_38" }) { Assert.AreEqual(who, g.Qstep("dv368").Npc); Stand(g, who); Assert.IsTrue(g.TalkWaiting(who)); g.Talk(who); }
            Assert.IsTrue(g.QuestReady("dv368")); Give(g, "dv368"); Assert.AreEqual(2100, g.DvPoints(2));
            // Thu Biện Lôi: mười vật điều tra ở Thiên Âm Thánh Địa
            Take(g, "dv367"); g.Enter("jx6400"); g.Events.Clear(); Assert.AreEqual(10, g.Qobjs.Count(x => x.Quest == "dv367"));
            for (int k = 0; k < 20 && !g.QuestReady("dv367"); k++)
            {
                var o = g.Qobjs.Find(x => x.Quest == "dv367"); Assert.IsNotNull(o, "còn vật để thu"); g.Player.X = g.Player.Px = o.X; g.Player.Y = g.Player.Py = o.Y; g.Player.Path.Clear(); Step(g, 30);
            }
            Assert.IsTrue(g.QuestReady("dv367"), "thu đủ 10 Biện Lôi");
        }

        /// <summary>Auto (AutoQuest như sim) với DvJobs: tự nhận, làm chuỗi dẫn nhập Thiên Hành Tiêu Cục (gồm thủ lĩnh ở Thiên Âm Thánh Địa), rồi việc ngày</summary>
        [Test]
        public void AutoLamViecDanhVong()
        {
            var g = NewGame(90); var c = g.C; c.Bot.SideQuests = false; c.Bot.SectJobs = false; c.Bot.DvJobs = true;
            // Hai phe kia coi như đã làm chuỗi, để auto chỉ làm Thiên Hành Tiêu Cục cho nhanh
            foreach (int f in new[] { 1, 2 }) foreach (var q in DanhVong.Intro(f)) c.Qdone.Add(q.Id);
            Stand(g, DanhVong.NPC_TK); var b = new LacKiem.Bot.Bot(g); b.Start(); int stuck = 0;
            for (int i = 0; i < 72000 * 2 && !(g.DvOpen(0) && g.DvDoneToday("dv359")); i++)
            {
                g.Tick(DT); b.Tick(DT);
                foreach (var e in g.Events) { b.OnEvent(e); if (e is LogEvent l && l.Text.StartsWith("Bị kẹt", StringComparison.Ordinal)) stuck++; }
                g.Events.Clear();
                // Nhân vật thử không có đồ, chết cả với quái cấp 85: giữ đầy máu để chỉ thử luồng việc của auto (độ khó của thủ lĩnh để nguyên)
                if (!g.Dead) g.Player.Hp = g.Player.St.HpMax;
                // Chiêu trấn phái tốn sát khí (Sim/Game.SatKhi.cs, 27/12/2026): nạp đầy mỗi phút để auto tung đúng nhịp như hồi chiêu 60 giây cũ
                if (i % 1200 == 0) c.Mats[SatKhi.K_SK] = SatKhi.MAX;
            }
            Assert.IsTrue(g.DvOpen(0), "auto chưa mở danh vọng Thiên Hành Tiêu Cục (đang: " + b.Status + ", đã trả: " + string.Join(" ", c.Qdone.Where(x => x.StartsWith("dv"))) + ")");
            Assert.IsTrue(g.DvDoneToday("dv359"), "auto chưa làm việc ngày Báo bình an (đang: " + b.Status + ")");
            Assert.AreEqual(0, stuck, "auto bị kẹt");
            // Tắt công tắc thì không nhận việc danh vọng
            var g2 = NewGame(90); g2.C.Bot.SideQuests = false; g2.C.Bot.SectJobs = false; g2.C.Bot.DvJobs = false; Stand(g2, DanhVong.NPC_TK);
            var b2 = new LacKiem.Bot.Bot(g2); b2.Start();
            for (int i = 0; i < 72000 / 6; i++) { g2.Tick(DT); b2.Tick(DT); foreach (var e in g2.Events) b2.OnEvent(e); g2.Events.Clear(); }
            Assert.IsFalse(g2.C.Quests.Has("dv344") || g2.IsDone("dv344"), "tắt công tắc mà auto vẫn nhận việc danh vọng");
        }

        [Test]
        public void VatPhamDanhVong()
        {
            var g = NewGame(); var c = g.C;
            c.Mats[Shops.MatKey(DanhVong.LENH_KY, true)] = 2; c.Mats[Shops.MatKey(DanhVong.MAT_THU, false)] = 1;
            StringAssert.Contains("Hãy mở danh vọng Thiên Hành Tiêu Cục", g.UseGoodsWhy(DanhVong.LENH_KY)); Assert.IsFalse(g.UseGoods(DanhVong.LENH_KY));
            OpenAll(g);
            Assert.IsTrue(g.UseGoods(DanhVong.LENH_KY)); Assert.AreEqual(2100, g.DvPoints(0)); Assert.AreEqual(1, c.Mats[Shops.MatKey(DanhVong.LENH_KY, true)]);
            Assert.IsTrue(g.UseGoods(DanhVong.MAT_THU)); Assert.AreEqual(2010, g.DvPoints(1)); Assert.IsNotNull(g.UseGoodsWhy(DanhVong.MAT_THU), "hết món");
            // Trần 40.000
            c.Mats[DanhVong.Key(0)] = 39950; Assert.IsTrue(g.UseGoods(DanhVong.LENH_KY)); Assert.AreEqual(DanhVong.CAP, g.DvPoints(0));
            c.Mats[Shops.MatKey(DanhVong.LENH_KY, true)] = 1; StringAssert.Contains("cao nhất", g.UseGoodsWhy(DanhVong.LENH_KY));
            StringAssert.Contains("Tụ Bảo Trai", Shops.UseLine(DanhVong.HANG_HOA, false));
        }
    }
}
