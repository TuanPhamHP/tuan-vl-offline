using System.Linq;
using Newtonsoft.Json.Linq;
using LacKiem.Save;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    /// <summary>
    /// Thế giới JX2 (Jx2Maps, Tools/Jx2Gen/jx2world.py): lưới đọc được, điểm vào và cổng đi tới được, bãi quái nằm trên chỗ trống,
    /// nhân vật mới xuất phát ở thành JX2, save đứng ở map cũ về thành JX2, Thần hành chỉ tới map JX2, auto luyện công ở map JX2
    /// </summary>
    public class Jx2MapTests
    {
        static bool Free(MapRt m, double x, double y) => !PathFind.Blocked(m, x, y);
        [SetUp] public void Jx2() => World.JX2_ONLY = true;
        [TearDown] public void Legacy() => World.JX2_ONLY = false;

        [Test]
        public void LuoiDiemVaoVaCong()
        {
            Assert.That(Jx2Maps.ALL.Count, Is.GreaterThan(0));
            foreach (var d in Jx2Maps.ALL.Values)
            {
                Assert.That(World.MAP.Has(d.Id), d.Id + " có trong World.MAP");
                var m = Game.GetMap(d.Id);
                Assert.That(m.N, Is.EqualTo(d.N)); Assert.That(m.Block.Length, Is.EqualTo(d.N * d.N));
                Assert.That(Free(m, m.Entry.X, m.Entry.Y), d.Id + ": điểm vào đi được");
                int free = m.Block.Count(b => b == 0);
                // Từ 26/12/2026 lưới chỉ giữ phần có tranh nền tới được từ điểm neo (docs/thiet-ke/luoi-map-jx2.md): mật thất của phái
                // (Mộc nhân hạng 209 ô, U Nan Quật 194 ô) và mái Tử Cấm (Thiên ngoại phi tiên 168 ô) nhỏ hơn 500 dù đúng cỡ phòng
                Assert.That(free, Is.GreaterThan(150), d.Id + ": đủ chỗ đi");
                if (m.Boss != null) Assert.That(Free(m, m.Boss.X, m.Boss.Y), d.Id + ": chỗ boss đi được");
                foreach (var o in d.Portals) Assert.That(JsMath.Hypot(m.Entry.X - o.X, m.Entry.Y - o.Y), Is.GreaterThan(o.R), d.Id + ": điểm vào nằm ngoài vùng cổng");
                foreach (var c in m.Camps) Assert.That(Free(m, c.X, c.Y), d.Id + ": bãi quái trên ô trống");
                Assert.That(m.Camps.Count, Is.EqualTo(World.MAP[d.Id].Camps.Count), d.Id + ": đặt đủ bãi quái");
                foreach (var o in d.Portals)
                {
                    Assert.That(Free(m, o.X, o.Y), d.Id + ": cổng trên ô trống");
                    Assert.That(Jx2Maps.Has(o.To), d.Id + ": cổng dẫn tới map có thật");
                    var to = Game.GetMap(o.To);
                    Assert.That(Free(to, o.Tx, o.Ty), d.Id + ": chỗ tới của cổng đi được");
                    // Chỗ tới không nằm trong vùng cổng quay về, không thì vừa sang đã bị đưa ngược lại
                    foreach (var back in Jx2Maps.ALL[o.To].Portals) Assert.That(JsMath.Hypot(o.Tx - back.X, o.Ty - back.Y), Is.GreaterThan(back.R + 1), d.Id + ": chỗ tới cách cổng về");
                    Assert.That(PathFind.FindPath(m, m.Entry, new Pt(o.X, o.Y)), Is.Not.Empty, d.Id + ": có đường từ điểm vào tới cổng");
                }
            }
        }

        [Test]
        public void BuocQuaCongSangMap()
        {
            var g = new Game(Chars.NewChar("Thử", new NewLook { Species = "cao" }, LacKiem.Bot.BotConfig.DefaultBot(), Economy.SIM_EPOCH), 3);
            var o = Jx2Maps.ALL["jx100"].Portals[0];
            g.Enter("jx100", new Pt(o.X, o.Y));
            g.Tick(0.05);
            Assert.That(g.Map.Def.Id, Is.EqualTo(o.To));
            Assert.That(JsMath.Hypot(g.Player.X - o.Tx, g.Player.Y - o.Ty), Is.LessThan(2));
            for (int i = 0; i < 40; i++) g.Tick(0.05);
            Assert.That(g.Map.Def.Id, Is.EqualTo(o.To), "đứng yên ở chỗ tới thì không bị đưa ngược lại");
        }
    

        /// <summary>NPC JX2 chỉ đứng trong thành, mỗi NPC một ô, đi tới được từ điểm vào của thành; thành chính đủ các vai chức năng</summary>
        [Test]
        public void NpcThanhJx2()
        {
            var seen = new System.Collections.Generic.HashSet<(string, int, int)>();
            foreach (var n in Jx2Maps.NPCS)
            {
                // Sư phụ lưu phái (ghép sách trấn phái, Data/TranPhai.cs) đứng ở đất môn phái; NPC chuỗi Hỏa Phụng đứng ở hang, Vạn Linh Đài như server
                Assert.That(World.IsTown(n.Map) || n.Role == TranPhai.ROLE || HoaPhung.Wild(n.Role) || n.Role == KinhMach.ROLE, n.Id + ": đứng trong thành");
                Assert.That(seen.Add((n.Map, (int)n.X, (int)n.Y)), n.Id + ": trùng ô với NPC khác");
                var m = Game.GetMap(n.Map);
                Assert.That(Free(m, n.X, n.Y), n.Id + ": đứng trên ô đi được");
                Assert.That(PathFind.FindPath(m, m.Entry, new Pt(n.X, n.Y)), Is.Not.Empty, n.Id + ": đi tới được từ điểm vào");
            }
            foreach (var t in Jx2Maps.TOWNS)
                foreach (var role in new[] { "doctor", "merchant", "smith", "xaphu", "bounty", "sect" })
                    Assert.That(World.NpcOfRole(t.Id, role), Is.Not.Null, t.Id + " có NPC " + role);
        }

        /// <summary>Chết ở map ngoài JX2 thì hồi sinh về thành gần nhất (MapDef.Hub) của map đó</summary>
        [Test]
        public void HoiSinhVeThanhJx2()
        {
            foreach (var d in World.MAPS)
            {
                if (!Jx2Maps.Has(d.Id) || d.Town == true || d.Camps.Count == 0) continue;
                var c = Chars.SimChar("Thử", LacKiem.Bot.BotConfig.DefaultBot(), "tho"); c.Map = d.Id; var g = new Game(c, 3);
                Assert.That(g.Map.Def.Id, Is.EqualTo(d.Id));
                g.Player.Hp = 0; g.Player.State = "dead"; g.Revive(false);
                Assert.That(g.Map.Def.Id, Is.EqualTo(World.HubOf(d.Id)), "hồi sinh từ " + d.Id);
                Assert.That(g.Town && Jx2Maps.Has(g.Map.Def.Id), d.Id + ": về thành JX2");
            }
        }

        [Test]
        public void TanThuTuyenChau()
        {
            // Chuỗi Tân thủ (QuestsJx2): mọi NPC đứng ở Tuyền Châu, bãi quái nằm đúng map của bước, việc nối nhau bằng After
            string prev = null;
            foreach (var q in QuestsJx2.QUESTS)
            {
                if (q.Arc != QuestsJx2.ARC) continue;
                Assert.That(World.QuestOpen(q), q.Id + ": làm được ở thế giới JX2");
                Assert.That(q.Giver, Is.EqualTo(QuestsJx2.GIVER)); Assert.That(q.After, Is.EqualTo(prev), q.Id + ": nối sau việc trước"); prev = q.Id;
                foreach (var s in q.Steps)
                {
                    if (s.Kind == "talk") Assert.That(World.Npc(s.Npc)?.Map, Is.EqualTo(Jx2Maps.START), q.Id + ": " + s.Npc + " ở Tuyền Châu");
                    if (s.Kind == "kill") Assert.That(World.MAP[s.Map].Camps.Exists(cp => cp.Mob == s.Mob), q.Id + ": có bãi " + s.Mob + " ở " + s.Map);
                }
            }
            World.JX2_ONLY = false; Assert.That(World.QuestOpen(Quests.QUEST[QuestsJx2.FIRST]), Is.False, "thế giới cũ không nhận việc JX2"); World.JX2_ONLY = true;

            // Nhân vật mới nhận luôn việc đầu, bấm tới nơi là tới chủ tiệm đầu tiên ở Tuyền Châu
            var c = Chars.NewChar("Thử", new NewLook { Species = "cao" }, LacKiem.Bot.BotConfig.DefaultBot(), Economy.SIM_EPOCH);
            var g = new Game(c, 3);
            Assert.That(g.StartNewbie()); Assert.That(g.StartNewbie(), Is.False, "chỉ nhận một lần");
            var w = g.QuestWhere(QuestsJx2.FIRST);
            Assert.That(w.Map, Is.EqualTo(Jx2Maps.START)); Assert.That(w.Npc, Is.EqualTo(Quests.QUEST[QuestsJx2.FIRST].Steps[0].Npc));
            // Chào đủ sáu chủ tiệm là xong, về Dã Tẩu trả việc thì Dã Tẩu có việc thứ hai
            foreach (var s in Quests.QUEST[QuestsJx2.FIRST].Steps)
            {
                var n = World.Npc(s.Npc); g.Player.X = n.X; g.Player.Y = n.Y + 1;
                Assert.That(g.Talk(s.Npc), Is.Not.Empty, s.Npc + " có lời");
            }
            Assert.That(g.QuestReady(QuestsJx2.FIRST));
            var gv = World.Npc(QuestsJx2.GIVER); g.Player.X = gv.X; g.Player.Y = gv.Y + 1;
            Assert.That(g.TurnIn(QuestsJx2.FIRST)); Assert.That(c.Money, Is.GreaterThan(0));
            Assert.That(g.Offers(QuestsJx2.GIVER).Select(q => q.Id).ToArray(), Is.EqualTo(new[] { "tt2" }));
        }

        [Test]
        public void LuyenCapVaDuaThuBanhNgo()
        {
            var c = Chars.NewChar("Thử", new NewLook { Species = "cao" }, LacKiem.Bot.BotConfig.DefaultBot(), Economy.SIM_EPOCH);
            var g = new Game(c, 3);
            void At(string npc) { var n = World.Npc(npc); g.Player.X = n.X; g.Player.Y = n.Y + 1; }
            // Bước luyện tới cấp: nhận việc khi đã đủ cấp thì bước đó qua luôn; còn thiếu cấp thì lên cấp xong mới qua
            foreach (var id in new[] { "tt1" }) c.Qdone.Add(id);
            At(QuestsJx2.GIVER); Assert.That(g.AcceptQuest("tt2"));
            var tt2 = Quests.QUEST["tt2"]; int lv = tt2.Steps.FindIndex(x => x.Kind == "level");
            Assert.That(lv, Is.GreaterThan(0)); Assert.That(Quests.StepLabel(tt2.Steps[lv]), Does.StartWith("Luyện tới cấp 6"));
            c.Quests["tt2"].Step = lv; Assert.That(g.QuestReady("tt2"), Is.False);
            g.GainXp(World.XpNeed(c.Lvl, c.Rebirth) * 0.5); Assert.That(g.QuestReady("tt2"), Is.False, "chưa đủ cấp 6");
            while (c.Lvl < 6) g.GainXp(World.XpNeed(c.Lvl, c.Rebirth));
            Assert.That(g.QuestReady("tt2"), "lên cấp 6 là qua bước");

            // Đưa thư: nhận ở Dã Tẩu, mang Bánh Ngô (Ngự Các khóa, 1 linh thạch khóa) tới Triệu Diên Niên ở Biện Kinh, trả ngay ở đó
            c.Quests.Delete("tt2"); foreach (var id in new[] { "tt2", "tt3", "tt4", "tt5", "tt6" }) c.Qdone.Add(id);
            c.Lvl = 10; c.Sect = "vodang"; g.Refresh();
            At(QuestsJx2.GIVER); Assert.That(g.AcceptQuest("tt7"), "Đưa thư nhận ở Dã Tẩu");
            const string trieu = "jx200_27";
            Assert.That(g.QuestWhere("tt7").Npc, Is.EqualTo(trieu)); Assert.That(g.QuestWhere("tt7").Map, Is.EqualTo("jx200"));
            g.Enter("jx200"); At(trieu);
            Assert.That(g.TalkWaiting(trieu)); Assert.That(g.NpcMark(trieu), Is.EqualTo("?"));
            Assert.That(g.Talk(trieu), Does.Contain("thiếu 1 Bánh Ngô"), "thiếu bánh thì nhắc");
            Assert.That(g.QuestReady("tt7"), Is.False);
            c.LsK = 5; Assert.That(g.BuyGoods(Shops.NGU_CAC_KHOA, "banh_ngo", 1)); Assert.That(c.LsK, Is.EqualTo(4), "1 linh thạch khóa");
            g.Talk(trieu); Assert.That(g.QuestReady("tt7")); Assert.That(g.GoodsHave("banh_ngo", true) + g.GoodsHave("banh_ngo", false), Is.EqualTo(0), "bánh đã nộp");
            Assert.That(g.Given(trieu).Exists(q => q.Id == "tt7"), "Triệu Diên Niên nhận trả");
            Assert.That(g.TurnIn("tt7"));
            Assert.That(g.Offers(trieu).Select(q => q.Id).ToArray(), Is.EqualTo(new[] { "b1", "b2", "b3" }), "trao ba bức thư (b3 cho Phạm Trọng Yêm, QuestsJx2PhamTrongYem)");

            // Thư cho Vương Nghiệp Vĩ: nhận là xong, về Tuyền Châu trả ở người nhận thư, rồi người đó có việc của nhánh 1C
            Assert.That(g.AcceptQuest("b1")); Assert.That(g.QuestReady("b1"));
            const string vuong = "jx100_33";
            Assert.That(g.QuestWhere("b1").Npc, Is.EqualTo(vuong));
            g.Enter(Jx2Maps.START); At(vuong);
            Assert.That(g.NpcMark(vuong), Is.EqualTo("?")); Assert.That(g.TurnIn("b1"));
            Assert.That(g.Offers(vuong).Select(q => q.Id).ToArray(), Is.EqualTo(new[] { "v1" }));
            // Nhánh 1C nối liền tới việc cuối, mọi việc làm được ở thế giới JX2
            foreach (var id in new[] { "v1", "v2", "v3", "v4", "v5" }) Assert.That(World.QuestOpen(Quests.QUEST[id]), id);
            // Nhánh 1B của Khấu Chuẩn: nối liền từ thư b2 tới k9, thư chuyển qua Triệu Diên Niên rồi Hạ Hầu Cầm ở Dương Châu
            string prev = "b2";
            foreach (var id in new[] { "k1", "k2", "k3", "k4", "k5", "k6", "k7", "k8", "k9" })
            {
                var q = Quests.QUEST[id]; Assert.That(q.After, Is.EqualTo(prev), id); prev = id;
                Assert.That(World.QuestOpen(q), id); Assert.That(q.Lvl, Is.GreaterThanOrEqualTo(Quests.QUEST[q.After].Lvl), id + ": cấp không lùi");
            }
            Assert.That(Quests.ToOf(Quests.QUEST["k4"]), Is.EqualTo("jx150_22"), "thư khẩn tới Hạ Hầu Cầm ở Dương Châu");
        }

        [Test]
        public void ThuongNhiemVuJx2()
        {
            // Chủ dự án chốt 23/12/2026: thư 25% một cấp, việc hạ thủ lĩnh 90%, việc khác 70%; tiền gấp 3 công thức chung
            foreach (var q0 in QuestsJx2.QUESTS)
            {
                // Chuỗi Kiếm Môn quan, Thiên Môn Trận, Hạ Hầu Cầm lấy kinh nghiệm, tiền đúng số server (QuestsJx2KiemMon, QuestsJx2ThienMonTran,
                // QuestsJx2HaHauCam; test KiemMonQuanTests, ThienMonTranTests, HaHauCamTests)
                if (q0.Arc == QuestsJx2KiemMon.ARC || q0.Arc == QuestsJx2ThienMonTran.ARC || QuestsJx2HaHauCam.QUESTS.Contains(q0) || QuestsJx2PhongDo.QUESTS.Contains(q0)) continue;
                // Trịnh Quán Chi đoạn 7 tới 13 cũng theo số server (QuestsJx2TrinhQuanChi2, test TrinhQuanChi2Tests); đoạn 1 tới 6 theo luật chung
                if (QuestsJx2TrinhQuanChi2.QUESTS.Contains(q0)) continue;
                // Tây Bắc cũng theo số server (QuestsJx2TayBac, test TayBacTests)
                if (q0.Arc == QuestsJx2TayBac.ARC) continue;
                // Tiếu Ngạo theo số Exp của gtask_prize (QuestsJx2TieuNgao, test TieuNgaoTests)
                if (q0.Arc == QuestsJx2TieuNgao.ARC) continue;
                // Chuỗi nhập môn chỉ tặng áo, mũ phái như server, không có thưởng chung (QuestDef.Gift, test NhapMonTests)
                if (q0.Gift != null) continue;
                // Việc thế giới nhỏ theo bảng task_award.txt (QuestsJx2ViecNho, test ViecNhoTests), trừ Cổ Mặc 2 server không cho kinh nghiệm nên theo luật chung
                if (QuestsJx2ViecNho.QUESTS.Contains(q0) && q0.Id != "vn_comac2") continue;
                var q = Quests.QUEST[q0.Id]; bool letter = q.Steps.Count == 0 && q.To != null, boss = q.Steps.Exists(s => s.Kind == "elite" || s.Kind == "sect");
                double k = letter ? 0.25 : boss ? 0.9 : 0.7;
                Assert.That(q.Xp, Is.EqualTo(Js.Round(World.XpNeed(q.Lvl) * k)), q.Id + ": kinh nghiệm");
                Assert.That(q.Gold, Is.EqualTo(Js.Round((80 + q.Lvl * 60) * 3)), q.Id + ": tiền");
            }
            Assert.That(Quests.QUEST["b1"].Xp, Is.LessThan(Quests.QUEST["v1"].Xp), "thư ít hơn việc thường cùng cấp");
        }

        [Test]
        public void DuaThuHangNgay()
        {
            var c = Chars.NewChar("Thử", new NewLook { Species = "cao" }, LacKiem.Bot.BotConfig.DefaultBot(), Economy.SIM_EPOCH);
            var g = new Game(c, 3); c.Lvl = 20; g.Refresh();
            void At(string npc) { var n = World.Npc(npc); if (g.Map.Def.Id != n.Map) g.Enter(n.Map); g.Player.X = n.X; g.Player.Y = n.Y + 1; }
            const string da = "jx100_00";
            At(da);
            Assert.That(g.DuaThuWhy(da), Does.Contain("Đưa thư"), "chưa xong việc Đưa thư của chuỗi Tân thủ thì chưa nhận");
            c.Qdone.Add(DuaThu.AFTER);
            Assert.That(g.DuaThuAvail()); Assert.That(g.DuaThuWhy(da), Is.Null);
            double money0 = c.Money, lst0 = c.LsT;
            for (int i = 1; i <= DuaThu.PER_DAY; i++)
            {
                At(da); Assert.That(g.DuaThuTake(da), "lần " + i);
                var to = g.DuaThuTo(); Assert.That(to, Is.Not.Null); Assert.That(DuaThu.TO, Does.Contain(to));
                Assert.That(g.DuaThuWhy(da), Does.Contain("Đang cầm thư"), "cầm thư thì chưa nhận tiếp");
                At(to); Assert.That(g.TalkWaiting(to)); Assert.That(g.NpcMark(to), Is.EqualTo("?"));
                double xp0 = c.Xp, lv0 = c.Lvl, fm0 = c.Fame; Assert.That(g.Talk(to), Is.Not.Empty);
                Assert.That(g.DuaThuTo(), Is.Null); Assert.That(g.DuaThuDone(), Is.EqualTo(i));
                // Chủ dự án chốt 29/12/2026: mỗi lá thư 2 danh vọng
                Assert.That(c.Fame - fm0, Is.EqualTo(2), "lần " + i + ": 2 danh vọng");
                if (c.Lvl == lv0) Assert.That(c.Xp - xp0, Is.EqualTo(Js.Round(World.XpNeed(lv0) * DuaThu.XP_K)).Within(1), "2% một cấp");
            }
            Assert.That(c.Money - money0, Is.GreaterThanOrEqualTo(DuaThu.PER_DAY * Js.Round(DuaThu.Money(20))), "mỗi lần 3 lần tiền truy nã cộng 1 bạc × cấp, nhân 30");
            Assert.AreEqual((3 * (40 + 26 * 20) + Economy.Bac(20)) * 30, DuaThu.Money(20));
            Assert.AreEqual(20, DuaThu.PER_DAY);
            Assert.That(g.GoodsHave(DuaThu.CHEST, true), Is.EqualTo(1), "lần thứ 20 được Rương đưa thư");
            Assert.That(g.GoodsHave(NangDong.RUONG_NC, true), Is.EqualTo(2), "lần thứ 10 và 20 mỗi lần một Hộp Mù Ngự Các");
            Assert.That(c.LsT - lst0, Is.EqualTo(2 * DuaThu.BONUS_LST), "lần thứ 10 và 20 mỗi lần 5 linh thạch (cấp 20 không có linh thạch mỗi lá)");
            At(da); Assert.That(g.DuaThuWhy(da), Does.Contain("đủ"), "mỗi ngày 20 lần");
            // Nhiệm vụ ngày: đặt lại lúc 00:00 giờ Việt Nam (GMT+7). 23:59:59 vẫn là hôm nay, 00:00:01 là ngày mới
            double midnight = (Economy.DayOf(c.Epoch) + 1) * 86400e3 - Economy.TZ_OFFSET_H * 3600e3;
            c.Epoch = midnight - 1000; Assert.That(g.DuaThuDone(), Is.EqualTo(DuaThu.PER_DAY), "23:59:59 vẫn tính hôm nay");
            c.Epoch = midnight + 1000; Assert.That(g.DuaThuDone(), Is.EqualTo(0), "00:00 đặt lại"); Assert.That(g.DuaThuWhy(da), Is.Null);
            // Trên cấp 60: 1% một cấp và 1 linh thạch thay tiền truy nã; cấp nào cũng thêm 1 bạc × cấp (25/12/2026)
            c.Lvl = 70; g.Refresh(); Assert.That(g.DuaThuTake(da)); var t2 = g.DuaThuTo(); At(t2);
            double m1 = c.Money, s1 = c.LsT, x1 = c.Xp, f1 = c.Fame; g.Talk(t2);
            Assert.That(c.Money, Is.EqualTo(m1 + Economy.Bac(70) * DuaThu.MONEY_MUL)); Assert.That(c.LsT, Is.EqualTo(s1 + 1));
            Assert.That(c.Fame, Is.EqualTo(f1 + 2), "trên cấp 60 vẫn 2 danh vọng");
            Assert.That(c.Xp - x1, Is.EqualTo(Js.Round(World.XpNeed(70) * DuaThu.XP_K_HIGH)).Within(1));
            // Mở rương: đúng năm loại thưởng, tỉ lệ gần bảng đã chốt
            string ck = Shops.MatKey(DuaThu.CHEST, true); c.Mats[ck] = 2000; int lst10 = 0, lst100 = 0, pill = 0, seed = 0, xp = 0;
            for (int i = 0; i < 2000; i++)
            {
                double s0 = c.LsT, p0 = g.GoodsHave(Economy.PILL, true), d0 = g.GoodsHave("hat_bo_de_binh_dan", true), e0 = c.Xp, l0 = c.Lvl;
                Assert.That(g.UseGoods(DuaThu.CHEST));
                if (c.LsT - s0 == 10) lst10++; else if (c.LsT - s0 == 100) lst100++; else if (g.GoodsHave(Economy.PILL, true) > p0) pill++;
                else if (g.GoodsHave("hat_bo_de_binh_dan", true) > d0) seed++; else if (c.Xp != e0 || c.Lvl != l0) xp++;
            }
            Assert.That(lst10 + lst100 + pill + seed + xp, Is.EqualTo(2000));
            Assert.That(lst10, Is.InRange(700, 900)); Assert.That(pill, Is.InRange(400, 600)); Assert.That(seed, Is.InRange(300, 500));
            Assert.That(xp, Is.InRange(200, 370)); Assert.That(lst100, Is.InRange(5, 40));
        }

        [Test]
        public void XuatPhatVaSaveCu()
        {
            var c = Chars.NewChar("Thử", new NewLook { Species = "cao" }, LacKiem.Bot.BotConfig.DefaultBot(), Economy.SIM_EPOCH);
            Assert.That(c.Map, Is.EqualTo(Jx2Maps.START), "nhân vật mới ở thành JX2");
            var g = new Game(c, 3);
            Assert.That(g.Map.Def.Id, Is.EqualTo(Jx2Maps.START)); Assert.That(g.Town);
            Assert.That(World.NpcOfRole(Jx2Maps.START, "sect"), Is.Not.Null, "thành xuất phát có sứ giả bái sư");
            foreach (var role in new[] { "doctor", "merchant", "smith", "xaphu", "bounty" })
                Assert.That(World.NpcOfRole(Jx2Maps.START, role), Is.Not.Null, "thành xuất phát có NPC " + role);
            // Thần hành chỉ tới map JX2; nhiệm vụ của thế giới cũ không nhận được
            Assert.That(g.CanTravel("hacphong"), Is.False); Assert.That(g.CanTravel("lacha"), Is.False);
            Assert.That(g.CanTravel("jx105"), Is.True);
            Assert.That(g.Available().Select(q => q.Id).ToArray(), Is.EqualTo(new[] { QuestsJx2.FIRST }), "chỉ nhận được việc Tân thủ đầu tiên của Dã Tẩu, việc của thế giới cũ thì không");
            // Save cũ đứng ở map thế giới cũ: về thành JX2 hợp cấp, ở điểm vào của thành
            foreach (var (map, lvl) in new[] { ("hacphong", 15.0), ("lacha", 3.0), ("huyetlien", 55.0), ("bienkinh", 30.0) })
            {
                var s = JObject.Parse(SaveFile.Serialize(c)); s["map"] = map; s["lvl"] = lvl; s["x"] = 20.5; s["y"] = 20.5;
                var c2 = SaveFile.Parse(s.ToString(Newtonsoft.Json.Formatting.None), Economy.SIM_EPOCH);
                var g2 = new Game(c2, 3);
                Assert.That(Jx2Maps.Has(g2.Map.Def.Id) && g2.Town, map + ": về thành JX2");
                Assert.That(g2.Map.Def.Id, Is.EqualTo(World.TownFor(lvl)), map + ": thành hợp cấp");
                Assert.That(Free(g2.Map, g2.Player.X, g2.Player.Y), map + ": đứng ở ô đi được");
            }
        }

        [Test]
        public void AutoLuyenCongOMapJx2()
        {
            var c = Chars.SimChar("Thử", LacKiem.Bot.BotConfig.DefaultBot(), "cao"); var g = new Game(c, 5);
            var bot = new LacKiem.Bot.Bot(g); bot.Start();
            var seen = new System.Collections.Generic.HashSet<string>();
            for (int i = 0; i < 20 * 60 * 20; i++) { g.Tick(0.05); bot.Tick(0.05); g.Events.Clear(); seen.Add(g.Map.Def.Id); }
            foreach (var id in seen) Assert.That(Jx2Maps.Has(id), "auto chỉ đi map JX2: " + id);
            Assert.That(c.Lvl, Is.GreaterThan(1), "auto lên cấp ở map JX2");
            Assert.That(seen.Count, Is.GreaterThan(1), "auto rời thành ra bãi");
        }
    }
}
