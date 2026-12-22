// Phó bản Tàng Kiếm Sơn Trang ải 1 đến 3, lượt mỗi ngày (Data/TangKiem.cs, Sim/Game.Dungeon.cs; chủ dự án 22/12/2026)
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class TangKiemTests
    {
        const double DT = 0.05;
        static void Run(Game g, double sec) { for (int i = 0; i < sec / DT; i++) { g.Tick(DT); g.Events.Clear(); } }

        static Game Hero()
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 5);
            Assert.IsTrue(g.TestBoost("vodang")); c.Stat.Time = 3600 * 40; g.Events.Clear();
            return g;
        }

        [Test]
        public void DieuKienVao()
        {
            var g = Hero();
            Assert.IsNotNull(g.TangKiemWhy(), "chưa có đội");
            g.Chat("pt 2"); Assert.IsNotNull(g.TangKiemWhy(), "đội 3 người chưa đủ");
            g.Chat("giải tán"); g.C.Lvl = 45; g.Refresh();
            g.Chat("pt");
            StringAssert.Contains("cần cấp 50", g.TangKiemWhy(50), "cấp 45 chưa vào được Tàng Kiếm 50");
            Assert.IsNotNull(g.TangKiemWhy(35), "chỉ có bốn mức");
            Assert.AreEqual(40, TangKiem.DefaultTier(45)); Assert.AreEqual(30, TangKiem.DefaultTier(12)); Assert.AreEqual(60, TangKiem.DefaultTier(95));
        }

        /// <summary>Chọn mức: quái đúng cấp mức; người cấp 60 vào mức 30 được, thưởng qua ải theo cấp mức nên ít hơn mức 60</summary>
        [Test]
        public void MucTangKiem()
        {
            var g = Hero(); g.C.Lvl = 45; g.Refresh();
            g.Chat("pt đi tàng kiếm 40");
            var d = g.Dungeon; Assert.IsNotNull(d, "cấp 45 vào Tàng Kiếm 40"); Assert.AreEqual(40, d.Lvl);
            foreach (var a in g.Allies) Assert.GreaterOrEqual(a.Lvl, 40, "đồng đội đủ cấp của mức");
            foreach (var m in g.Mobs) Assert.AreEqual(40, m.Lvl, "quái đúng cấp mức");
            g.Chat("ra");
            double Clear(Game gg, int tier)
            {
                gg.Chat("giải tán"); gg.Chat($"pt đi tàng kiếm {tier}"); var dd = gg.Dungeon; Assert.IsNotNull(dd, $"vào Tàng Kiếm {tier}"); Assert.AreEqual(tier, dd.Lvl);
                dd.GiaDinh = TangKiem.ST1_KILLS - 1; gg.Mobs.Find(m => m.Hp > 0 && m.Def.Id == "tk_giadinh").Hp = 0; gg.Tick(DT); gg.Events.Clear();
                double xp0 = gg.C.Xp; gg.Mobs.Find(m => m.Id == dd.BossId).Hp = 0; gg.Tick(DT); gg.Events.Clear();
                double got = gg.C.Xp - xp0; gg.Chat("ra"); return got;
            }
            var h = Hero(); h.C.LsT = 1000; h.BuyGoods(Shops.NGU_CAC, TangKiem.TICKET, 2);
            double x30 = Clear(h, 30), x60 = Clear(h, 60);
            Assert.Greater(x30, 0); Assert.Greater(x60, x30 * 2, "thưởng theo cấp mức: mức 60 nhiều hơn hẳn mức 30");
        }

        [Test]
        public void VuotAi1SonMon()
        {
            var g = Hero(); double xp0 = g.C.Xp; int lvl0 = (int)g.C.Lvl; string town = g.Map.Def.Id;
            g.Chat("pt đi tàng kiếm");
            Assert.IsNotNull(g.Dungeon, "phải vào được phó bản"); Assert.AreEqual(TangKiemGen.MAP[1], g.Map.Def.Id);
            Assert.GreaterOrEqual(g.Allies.Count, 4); Assert.GreaterOrEqual(g.SectCount(), 5);
            var d = g.Dungeon; Assert.Greater(g.Mobs.Count, 15, "ải có quái đặt sẵn và điểm sinh");
            foreach (var m in g.Mobs) Assert.AreEqual(60, m.Lvl, "cấp 60 chat không nói mức thì vào Tàng Kiếm 60");
            // Hạ Gia đinh cho tới khi đủ 25 (điểm sinh lại mỗi 2 chu kỳ)
            for (int k = 0; k < 40 && !d.BossUp; k++)
            {
                foreach (var m in g.Mobs) if (m.Hp > 0 && m.Def.Id == "tk_giadinh") m.Hp = 0;
                Run(g, TangKiem.CYCLE * 2 + 1);
            }
            Assert.IsTrue(d.BossUp, "đủ 25 Gia đinh thì boss ra"); Assert.GreaterOrEqual(d.GiaDinh, TangKiem.ST1_KILLS);
            var boss = g.Mobs.Find(m => m.Id == d.BossId); Assert.IsNotNull(boss); Assert.IsTrue(boss.Def.Boss);
            // Boss đánh lui ở mốc 95%: người đứng sát bị đẩy ra
            var p = g.Player; p.X = boss.X + 1; p.Y = boss.Y; boss.Target = p.Id; boss.Hp = boss.St.HpMax * 0.94;
            g.Tick(DT); g.Events.Clear();
            Assert.Greater(System.Math.Sqrt((p.X - boss.X) * (p.X - boss.X) + (p.Y - boss.Y) * (p.Y - boss.Y)), 2.5, "đánh lui");
            // Hạ boss: qua ải, có kinh nghiệm, rồi tự về thành
            boss.Hp = 0; g.Tick(DT); g.Events.Clear();
            Assert.IsTrue(d.Done, "hạ boss là qua ải");
            Assert.IsTrue(g.C.Lvl > lvl0 || g.C.Xp > xp0, "có kinh nghiệm qua ải");
            Assert.IsTrue(g.CanNextStage, "còn ải 2 để sang");
            Run(g, TangKiem.NEXT_WAIT + 1);
            Assert.IsNull(g.Dungeon); Assert.AreEqual(town, g.Map.Def.Id, "không chọn sang ải thì về lại thành cũ");
        }

        [Test]
        public void AutoQuaAi1KhongBoAi()
        {
            var g = Hero(); var bot = new LacKiem.Bot.Bot(g) { On = true }; bot.Cfg.AutoQuest = true;
            g.Chat("pt đi tàng kiếm"); var d = g.Dungeon; Assert.IsNotNull(d);
            // Auto bật làm nhiệm vụ vẫn ở lại ải, tìm Gia đinh, đánh trùm (đội 5 người thường qua trong khoảng 5 phút)
            for (int i = 0; i < 15 * 60 / DT && !d.Done; i++)
            {
                g.Tick(DT); bot.Tick(DT); g.Events.Clear();
                Assert.AreEqual(TangKiemGen.MAP[1], g.Map.Def.Id, "auto không được rời ải giữa chừng");
            }
            Assert.IsTrue(d.Done, "auto cùng đội qua được ải 1 trong 15 phút");
        }

        /// <summary>Vào phó bản, qua nhanh ải 1 (đủ Gia đinh, hạ boss) rồi sang ải 2</summary>
        static DungeonState ToStage2(Game g)
        {
            g.Chat("pt đi tàng kiếm"); var d = g.Dungeon; Assert.IsNotNull(d);
            d.GiaDinh = TangKiem.ST1_KILLS - 1; var gd = g.Mobs.Find(m => m.Hp > 0 && m.Def.Id == "tk_giadinh"); gd.Hp = 0; g.Tick(DT); g.Events.Clear();
            Assert.IsTrue(d.BossUp); g.Mobs.Find(m => m.Id == d.BossId).Hp = 0; g.Tick(DT); g.Events.Clear();
            Assert.IsTrue(d.Done); g.Chat("tiếp");
            Assert.AreEqual(2, d.Stage); Assert.AreEqual(TangKiemGen.MAP[2], g.Map.Def.Id); Assert.IsFalse(d.Done);
            return d;
        }

        [Test]
        public void Ai2TimKiemRoiDanhTongQuan()
        {
            var g = Hero(); var d = ToStage2(g);
            Assert.AreEqual("noiquan", d.Ask, "vào ải 2 thì Tổng quản nội viện hỏi"); Assert.IsFalse(d.BossUp);
            Assert.Greater(g.Mobs.FindAll(m => m.Def.Id == "tk_giaodau").Count, 10, "ải 2 có Giáo đầu");
            g.Chat("tìm"); Assert.IsNull(d.Ask); Assert.IsTrue(d.Search);
            for (int k = 0; k < 200 && d.Found == null; k++)
            {
                var m = g.Mobs.Find(x => x.Hp > 0 && x.Def.Id == "tk_giaodau");
                if (m == null) { Run(g, TangKiem.CYCLE * 4 + 1); continue; }
                m.Hp = 0; g.Tick(DT); g.Events.Clear();
            }
            Assert.IsNotNull(d.Found, "hạ đủ Giáo đầu thì tìm được kiếm"); Assert.Greater(d.GiaoDau, d.SearchAt); Assert.LessOrEqual(d.GiaoDau, d.SureAt);
            Assert.IsTrue(d.BossUp, "tìm được kiếm thì Tổng quản nội viện ra đấu");
            var boss = g.Mobs.Find(m => m.Id == d.BossId); Assert.AreEqual("tk_noiquan", boss.Def.Id);
            // Mốc 80% máu: gọi gia nhân
            int n0 = g.Mobs.Count; boss.Target = g.Player.Id; boss.Hp = boss.St.HpMax * 0.79; g.Tick(DT); g.Events.Clear();
            Assert.AreEqual(n0 + (int)TangKiem.SUMMON_N, g.Mobs.Count, "80% máu gọi gia nhân");
            int bag0 = g.C.Bag.Count; boss.Hp = 0; g.Tick(DT); g.Events.Clear();
            Assert.IsTrue(d.Done && g.CanNextStage, "qua ải 2, còn ải 3"); Assert.Greater(g.C.Bag.Count, bag0, "Rương tinh chế cho đồ");
        }

        [Test]
        public void Ai2DanhNgay()
        {
            var g = Hero(); var d = ToStage2(g);
            g.Chat("đánh"); Assert.IsTrue(d.BossUp, "đáp cứng thì đánh ngay"); Assert.IsNull(d.Found);
        }

        [Test]
        public void Ai3LaoBocVaLuongHoa()
        {
            var g = Hero(); var d = ToStage2(g);
            g.Chat("đánh"); g.Mobs.Find(m => m.Id == d.BossId).Hp = 0; g.Tick(DT); g.Events.Clear(); g.Chat("tiếp");
            Assert.AreEqual(3, d.Stage); Assert.AreEqual(TangKiemGen.MAP[3], g.Map.Def.Id);
            // Giẫm ba luống hoa (bước vào rồi bước ra tính một lần)
            var tr = TangKiemGen.TRAP[3]; var p = g.Player;
            for (int k = 0; k < 3; k++)
            {
                int i = k % (tr.Length / 3); p.X = tr[i * 3]; p.Y = tr[i * 3 + 1]; g.Tick(DT); p.X = TangKiemGen.ENTRY[3][0]; p.Y = TangKiemGen.ENTRY[3][1]; g.Tick(DT); g.Events.Clear();
            }
            Assert.AreEqual(3, d.Flower, "ba lần giẫm hoa");
            // Cứ hai Gia đinh gục thì một Lão bộc xuất hiện; hạ đủ 8 thì Đại tiểu thư ra
            var logs = new System.Collections.Generic.List<string>();
            for (int k = 0; k < 400 && !d.BossUp; k++)
            {
                var lb = g.Mobs.Find(x => x.Hp > 0 && x.Def.Id == "tk_laoboc");
                var gd = g.Mobs.Find(x => x.Hp > 0 && x.Def.Id == "tk_giadinh");
                if (lb != null) lb.Hp = 0; else if (gd != null) gd.Hp = 0; else { Run(g, TangKiem.CYCLE * 4 + 1); continue; }
                g.Tick(DT); foreach (var e in g.Events) if (e is LogEvent le) logs.Add(le.Text); g.Events.Clear();
                Assert.LessOrEqual(d.LaoBocCalled, (d.GiaDinh / TangKiem.LAOBOC_PER), "Lão bộc gọi theo số Gia đinh");
            }
            Assert.IsTrue(d.BossUp); Assert.AreEqual(TangKiem.LAOBOC_N, d.LaoBoc);
            var boss = g.Mobs.Find(m => m.Id == d.BossId); Assert.AreEqual("tk_tieuthu", boss.Def.Id);
            Assert.IsTrue(logs.Exists(t => t.Contains("Đại tiểu thư phẫn nộ")), "giẫm hoa 3 lần thì Đại tiểu thư phẫn nộ (máu, công cộng thêm gốc × căn 3)");
            Assert.IsFalse(g.Mobs.Exists(m => m.Hp > 0 && m.Def.Id == "tk_giadinh"), "boss ra thì dọn Gia đinh");
            boss.Hp = 0; g.Tick(DT); g.Events.Clear();
            Assert.IsTrue(d.Done); Assert.IsTrue(g.CanNextStage, "còn ải 4");
        }

        /// <summary>Qua nhanh ải đang đứng (đủ điều kiện gọi trùm, hạ trùm) rồi sang ải kế, tới khi đứng ở ải st</summary>
        static void ToStage(Game g, DungeonState d, int st)
        {
            while (d.Stage < st)
            {
                Actor Alive(string id) => g.Mobs.Find(m => m.Hp > 0 && m.Def.Id == id);
                if (d.Stage == 1) { d.GiaDinh = TangKiem.ST1_KILLS - 1; Alive("tk_giadinh").Hp = 0; }
                else if (d.Stage == 2) g.DungeonChoose("fight");
                else if (d.Stage == 3) { d.GiaDinh = 1; Alive("tk_giadinh").Hp = 0; g.Tick(DT); d.LaoBoc = TangKiem.LAOBOC_N - 1; Alive("tk_laoboc").Hp = 0; }
                else if (d.Stage == 4) for (int i = 0; i < d.CenserIds.Length; i++) if (d.CenserColor[i] == 0) { g.Mobs.Find(m => m.Id == d.CenserIds[i]).Hp = 0; g.Tick(DT); }
                g.Tick(DT); Assert.IsTrue(d.BossUp, $"ải {d.Stage}: trùm phải ra");
                g.Mobs.Find(m => m.Id == d.BossId).Hp = 0; g.Tick(DT); g.Events.Clear();
                Assert.IsTrue(d.Done && g.NextStage(), $"qua ải {d.Stage}");
            }
            g.Events.Clear();
        }

        [Test]
        public void Ai4LuHuongBaMau()
        {
            var g = Hero(); g.Chat("pt đi tàng kiếm"); var d = g.Dungeon; ToStage(g, d, 4);
            Assert.AreEqual(TangKiemGen.MAP[4], g.Map.Def.Id); Assert.AreEqual(9, d.CenserIds.Length);
            for (int c = 0; c < 3; c++) Assert.AreEqual(3, g.CenserLeft(c), "mỗi màu ba lư hương");
            // Phá một cái màu 1: 84 giây không phá nốt thì cả màu hồi sinh
            int i1 = System.Array.IndexOf(d.CenserColor, 1); g.Mobs.Find(m => m.Id == d.CenserIds[i1]).Hp = 0; g.Tick(DT); g.Events.Clear();
            Assert.AreEqual(2, g.CenserLeft(1)); Assert.Greater(d.ColorT[1], 80);
            Run(g, TangKiem.CENSER_LIMIT + 1);
            Assert.AreEqual(3, g.CenserLeft(1), "quá giờ thì lư hương màu đó hồi sinh"); Assert.IsFalse(d.BossUp);
            // Phá đủ ba cái màu 2: màu đó hết hẳn, Đại trang chủ ra
            for (int i = 0; i < 9; i++) if (d.CenserColor[i] == 2) { g.Mobs.Find(m => m.Id == d.CenserIds[i]).Hp = 0; g.Tick(DT); }
            g.Events.Clear();
            Assert.IsTrue(d.ColorDone[2]); Assert.IsTrue(d.BossUp); Assert.AreEqual("tk_trangchu", g.Mobs.Find(m => m.Id == d.BossId).Def.Id);
        }

        [Test]
        public void Ai5RutCamKiemNguHanh()
        {
            var g = Hero(); g.Chat("pt đi tàng kiếm"); var d = g.Dungeon; ToStage(g, d, 5);
            var p = g.Player; Assert.AreEqual(5, d.SwordIds.Length);
            CollectionAssert.AreEquivalent(new[] { 0, 1, 2, 3, 4 }, d.SwordElem, "năm thanh kiếm năm hệ");
            Assert.IsNotNull(g.TkPullWhy(0), "đứng xa thì chưa rút được");
            // Rút đủ năm thanh, mỗi lần một Bảo vệ ngũ hành và mười Đệ tử
            for (int i = 0; i < 5; i++)
            {
                var s = g.Mobs.Find(m => m.Id == d.SwordIds[i]); p.X = s.X + 1; p.Y = s.Y;
                Assert.IsTrue(g.IsProp(s), "kiếm là vật, đồng đội không đánh");
                Assert.IsTrue(g.TkPull(i)); Assert.AreEqual(1, d.Guards);
                foreach (var m in g.Mobs) if (m.Hp > 0 && m.Def.Id.StartsWith("tk_bv")) m.Hp = 0;
                g.Tick(DT); g.Events.Clear();
            }
            Assert.AreEqual(5, d.PullOrder.Count); Assert.AreEqual(0, d.Guards);
            Assert.IsTrue(d.AltarIds[0] != 0, "hạ đủ năm hộ vệ thì kiếm đài hiện ra");
            // Cắm sai: dội lại, đài đó gọi thêm hộ vệ một lần
            int s0 = g.TkNextSword(), wrong = -1;
            for (int j = 0; j < 5 && wrong < 0; j++) { bool ok = false; foreach (var r in TangKiem.RULES) ok |= r[s0] == j; if (!ok) wrong = j; }
            if (wrong >= 0)
            {
                var wa = g.Mobs.Find(m => m.Id == d.AltarIds[wrong]); p.X = wa.X + 1; p.Y = wa.Y;
                Assert.IsFalse(g.TkPlace(wrong)); Assert.AreEqual(1, d.Guards, "cắm sai gọi hộ vệ");
                foreach (var m in g.Mobs) if (m.Hp > 0 && m.Def.Id.StartsWith("tk_bv")) m.Hp = 0;
                g.Tick(DT); g.Events.Clear();
            }
            // Cắm đúng theo Tương Sinh cả năm thanh: lần đầu chốt quy luật, đủ năm thì Trưởng lão ra
            for (int k = 0; k < 5; k++)
            {
                int sw = g.TkNextSword(), j = TangKiem.RULES[1][sw]; var a = g.Mobs.Find(m => m.Id == d.AltarIds[j]); p.X = a.X + 1; p.Y = a.Y;
                Assert.IsTrue(g.TkPlace(j), $"cắm {TangKiem.ELEM_NAME[sw]} kiếm vào đài {TangKiem.ELEM_NAME[j]}"); Assert.AreEqual(1, d.Rule);
            }
            Assert.IsTrue(d.BossUp); Assert.AreEqual("tk_truonglao", g.Mobs.Find(m => m.Id == d.BossId).Def.Id);
            g.Mobs.Find(m => m.Id == d.BossId).Hp = 0; g.Tick(DT); g.Events.Clear();
            Assert.IsTrue(d.Done); Assert.IsFalse(g.CanNextStage, "Tử Trúc Lâm chưa mở");
        }

        [Test]
        public void BaoRuongVaThuongBayLuot()
        {
            var g = Hero(); g.Chat("pt đi tàng kiếm"); var d = g.Dungeon;
            Assert.GreaterOrEqual(g.Mobs.FindAll(m => m.Def.Id == "tk_ruong").Count, 10, "ải có bảo rương");
            var ch = g.Mobs.Find(m => m.Def.Id == "tk_ruong"); ch.Target = g.Player.Id; ch.Hp = 0; bool opened = false;
            g.Tick(DT); foreach (var e in g.Events) opened |= e is LogEvent le && le.Text.Contains("đập vỡ bảo rương"); g.Events.Clear();
            Assert.IsTrue(opened, "đập vỡ rương thì ra hiệu ứng");
            g.Chat("ra");
            g.C.Daily.Tk = TangKiem.DAILY_MAX; Assert.IsTrue(g.CanClaimSeven);
            double xp0 = g.C.Xp + g.C.Lvl * 1e9, lsk0 = g.C.LsK, t0 = g.TicketCount();
            Assert.IsTrue(g.ClaimSeven());
            Assert.Greater(g.C.Xp + g.C.Lvl * 1e9, xp0); Assert.AreEqual(lsk0 + TangKiem.SEVEN_LSK, g.C.LsK); Assert.AreEqual(t0 + 1, g.TicketCount());
            Assert.IsFalse(g.CanClaimSeven, "mỗi ngày nhận một lần"); Assert.IsFalse(g.ClaimSeven());
            Assert.AreEqual(TangKiem.DAILY_MAX, g.TangKiemToday); Assert.IsNotNull(g.TangKiemWhy(), "đã hết lượt trong ngày");
        }

        [Test]
        public void LuotMoiNgayVaAnhHungThiep()
        {
            var g = Hero(); string town = g.Map.Def.Id;
            g.Chat("pt đi tàng kiếm"); Assert.IsNotNull(g.Dungeon, "lượt đầu miễn phí"); Assert.AreEqual(1, g.TangKiemToday);
            g.Chat("ra"); Assert.IsNull(g.Dungeon);
            StringAssert.Contains("Anh Hùng Thiếp", g.TangKiemWhy(), "lượt hai cần thiếp");
            g.C.LsT = 1000; Assert.IsTrue(g.BuyGoods(Shops.NGU_CAC, TangKiem.TICKET, 3)); Assert.AreEqual(3, g.TicketCount());
            g.Chat("đi tàng kiếm"); Assert.IsNotNull(g.Dungeon, "có thiếp thì vào"); Assert.AreEqual(2, g.TicketCount(), "nộp một thiếp"); g.Chat("ra");
            g.C.Daily.Tk = TangKiem.DAILY_MAX; StringAssert.Contains("7 lượt", g.TangKiemWhy(), "hết lượt trong ngày");
            // Sang ngày mới thì đếm lại
            g.C.Epoch += 24 * 3600 * 1000; g.Tick(DT); Assert.AreEqual(0, g.TangKiemToday);
        }

        [Test]
        public void AutoQuaNamAi()
        {
            var g = Hero(); var bot = new LacKiem.Bot.Bot(g) { On = true };
            g.Chat("pt đi tàng kiếm"); var d = g.Dungeon; Assert.IsNotNull(d);
            for (int i = 0; i < 120 * 60 / DT && !(d.Stage == TangKiem.LAST_STAGE && d.Done); i++)
            {
                g.Tick(DT); bot.Tick(DT); g.Events.Clear();
                Assert.IsNotNull(g.Dungeon, $"auto không được rời phó bản giữa chừng (ải {d.Stage})");
            }
            Assert.IsTrue(d.Stage == TangKiem.LAST_STAGE && d.Done, $"auto cùng đội qua năm ải trong 120 phút (đang ở ải {d.Stage})");
        }

        [Test]
        public void RoiPhoBanBangChat()
        {
            var g = Hero(); string town = g.Map.Def.Id;
            g.Chat("pt đi tàng kiếm"); Assert.IsNotNull(g.Dungeon);
            g.Chat("ra"); Assert.IsNull(g.Dungeon); Assert.AreEqual(town, g.Map.Def.Id);
        }
    }
}
