// Phó bản Tàng Kiếm Sơn Trang ải 1 đến 3, lượt mỗi ngày (Data/TangKiem.cs, Sim/Game.Dungeon.cs; chủ dự án 22/12/2026)
using System.Linq;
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
            // Nội lực chiêu đúng bảng JX2 (chủ dự án 23/12/2026, thanh nội lực giữ nguyên): cấp 60 phải mang thuốc nội lực như người chơi thật
            for (int t = 0; t < c.Pots["mp"].Count; t++) c.Pots["mp"][t] = 200;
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
            // Quái theo cấp người chơi khi cao hơn mức (chủ dự án 23/12/2026: người cấp cao vào mức thấp không đánh dễ); thưởng vẫn theo mức
            Assert.AreEqual(45, d.MobLvl);
            foreach (var m in g.Mobs) Assert.AreEqual(45, m.Lvl, "quái theo cấp người chơi khi cao hơn mức");
            g.Chat("ra");
            g.C.Lvl = 40; g.Refresh(); g.Chat("pt đi tàng kiếm 40");
            foreach (var m in g.Mobs) Assert.AreEqual(40, m.Lvl, "cùng cấp thì quái đúng cấp mức");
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
            // Chủ dự án 26/12/2026: trùm Tàng Kiếm tốc đánh gấp đôi (Haste cộng thêm), phòng thủ, máu, công nhân thêm (TangKiem.BOSS_*_X)
            Assert.GreaterOrEqual(boss.St.Haste, TangKiem.BOSS_SPD_X - 1 - 1e-9, "tốc đánh trùm gấp đôi");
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

        /// <summary>
        /// Rơi đồ Tàng Kiếm (chủ dự án 27/12/2026): quái và trùm không rơi tiền, đồ thường, thuốc, linh thạch khóa xuống đất; trùm chắc chắn một món
        /// thần binh hay bộ Tàng Kiếm vào túi và linh thạch theo ải một lần (ải 1: 1, ải 2: 3, ải 3: 5, ải 4, 5: 7)
        /// </summary>
        [Test]
        public void RoiDoChiThanBinhVaLinhThach()
        {
            CollectionAssert.AreEqual(new double[] { 1, 3, 5, 7, 7 }, Enumerable.Range(1, 5).Select(s => TangKiem.STAGE_LST[s]).ToArray());
            Assert.IsTrue(TangKiem.MOB_ITEM_P == 0.02 && TangKiem.ELITE_ITEM_P == 0.10 && TangKiem.BOSS_HK_P == 0.05 && TangKiem.BOSS_HK_STAGE == 3 && TangKiem.TB_Q == 4);
            var g = Hero(); var c = g.C; g.Chat("pt đi tàng kiếm"); var d = g.Dungeon; Assert.IsNotNull(d);
            double money0 = c.Money, lsk0 = c.LsK, lst0 = c.LsT; int bag0 = c.Bag.Count;
            for (int k = 0; k < 40 && !d.BossUp; k++)
            {
                foreach (var m in g.Mobs) if (m.Hp > 0 && m.Def.Id == "tk_giadinh") m.Hp = 0;
                Run(g, TangKiem.CYCLE * 2 + 1);
                Assert.AreEqual(0, g.Drops.Count, "quái Tàng Kiếm không rơi gì xuống đất");
            }
            Assert.IsTrue(d.BossUp); Assert.AreEqual(money0, c.Money, "không rơi tiền"); Assert.AreEqual(lsk0, c.LsK, "không rơi linh thạch khóa");
            Assert.AreEqual(lst0, c.LsT, "quái thường không cho linh thạch");
            // Đồ rơi chỉ là thần binh, bộ Tàng Kiếm (bộ theo lưu phái, bộ tím của trùm) hay Tàng Kiếm vàng
            bool Tk(Item it) => it.T != null && TangKiem.IsTkTpl(Jx2Items.Get(it.T));
            bool Ok(Item it) => it.Q == TangKiem.TB_Q || it.Q == TangKiem.HK_Q || (it.Q == TangKiem.RUONG_Q || it.Q == TangKiem.GOOD_Q) && Tk(it);
            for (int i = bag0; i < c.Bag.Count; i++) Assert.IsTrue(Ok(c.Bag[i]), "món quái rơi " + Items.ItemName(c.Bag[i]));
            int bag1 = c.Bag.Count;
            var boss = g.Mobs.Find(m => m.Id == d.BossId); boss.Hp = 0; g.Tick(DT); g.Events.Clear();
            Assert.IsTrue(d.Done); Assert.AreEqual(0, g.Drops.Count, "trùm không rơi gì xuống đất");
            Assert.AreEqual(money0, c.Money); Assert.AreEqual(lsk0, c.LsK);
            Assert.AreEqual(lst0 + 1, c.LsT, "trùm ải 1 cho 1 linh thạch");
            Assert.GreaterOrEqual(c.Bag.Count, bag1 + 1, "trùm chắc chắn một món");
            for (int i = bag1; i < c.Bag.Count; i++) Assert.IsTrue(Ok(c.Bag[i]), "món trùm rơi " + Items.ItemName(c.Bag[i]));
            Run(g, 1); Assert.AreEqual(lst0 + 1, c.LsT, "linh thạch chỉ một lần mỗi trùm");
        }

        // Sàn trúng 66% cho mọi phe (chủ dự án chốt 30/12/2026): quái, trùm Tàng Kiếm có chính xác thấp hơn né của người chơi nên trúng 50% → 66%,
        // đội auto gục liên tục, trùm hồi đầy máu; hạt 5, 7, 11 đều chưa qua ải 1 sau 15 phút (người chơi gục 12, 16, 25 lần). Cùng code với sàn 50%
        // thì qua. Không tự hạ độ khó hay nới khung thời gian, chờ chủ dự án chốt
        [Test, Ignore("chờ chủ dự án chốt độ khó Tàng Kiếm sau sàn trúng 66% (30/12/2026): auto chưa qua ải 1 trong 15 phút")]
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
            // Đồng đội có thể đã phá sẵn vài cái trong lúc chờ: phá nốt những cái còn đứng
            for (int i = 0; i < 9; i++) if (d.CenserColor[i] == 2) { var cm = g.Mobs.Find(m => m.Id == d.CenserIds[i]); if (cm != null) cm.Hp = 0; g.Tick(DT); }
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
            // Chủ dự án 27/12/2026: ba lượt đầu mỗi ngày miễn phí, từ lượt thứ tư mới cần thiếp
            Assert.AreEqual(3, TangKiem.FREE_DAILY); Assert.IsNull(g.TangKiemWhy(), "lượt hai vẫn miễn phí");
            g.C.Daily.Tk = TangKiem.FREE_DAILY;
            StringAssert.Contains("Anh Hùng Thiếp", g.TangKiemWhy(), "lượt bốn cần thiếp");
            g.C.LsT = 1000; Assert.IsTrue(g.BuyGoods(Shops.NGU_CAC, TangKiem.TICKET, 3)); Assert.AreEqual(3, g.TicketCount());
            g.Chat("đi tàng kiếm"); Assert.IsNotNull(g.Dungeon, "có thiếp thì vào"); Assert.AreEqual(2, g.TicketCount(), "nộp một thiếp"); g.Chat("ra");
            g.C.Daily.Tk = TangKiem.DAILY_MAX; StringAssert.Contains("7 lượt", g.TangKiemWhy(), "hết lượt trong ngày");
            // Sang ngày mới thì đếm lại
            g.C.Epoch += 24 * 3600 * 1000; g.Tick(DT); Assert.AreEqual(0, g.TangKiemToday);
        }

        // Sàn trúng 66% (30/12/2026, xem AutoQuaAi1KhongBoAi): hạt 5 không qua ải 1, hết 30 phút của ải bị đưa ra khỏi phó bản ở giây 1792,
        // người chơi gục 57 lần. Chờ chủ dự án chốt
        [Test, Ignore("chờ chủ dự án chốt độ khó Tàng Kiếm sau sàn trúng 66% (30/12/2026): auto hết giờ ở ải 1")]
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

        /// <summary>Gọi trùm ải 1 ngay (đủ Gia đinh), trả về trùm</summary>
        static Actor St1Boss(Game g, DungeonState d)
        {
            d.GiaDinh = TangKiem.ST1_KILLS - 1; g.Mobs.Find(m => m.Hp > 0 && m.Def.Id == "tk_giadinh").Hp = 0; g.Tick(DT); g.Events.Clear();
            Assert.IsTrue(d.BossUp); return g.Mobs.Find(m => m.Id == d.BossId);
        }

        /// <summary>
        /// Độ cứng (chủ dự án 23/12/2026): một mình không hạ được trùm, kể cả cấp 60 vào mức 30 (cả đội gục thì trùm hồi đầy máu); đội 5
        /// người cùng cấp hạ trùm ải 1 trong khoảng 1–3 phút
        /// </summary>
        [Test]
        public void TrumKhongDanhMotMinhDuoc()
        {
            var g = Hero(); var bot = new LacKiem.Bot.Bot(g) { On = true };
            g.Chat("pt đi tàng kiếm 30"); var d = g.Dungeon; var boss = St1Boss(g, d);
            Assert.AreEqual(g.C.Lvl, boss.Lvl, "trùm theo cấp người chơi");
            foreach (var a in g.Allies.ToArray()) a.Hp = -1e9;
            g.Disband();
            bool reset = false;
            for (int i = 0; i < 300 / DT && boss.Hp > 0; i++)
            {
                g.Tick(DT); bot.Tick(DT);
                foreach (var e in g.Events) if (e is LogEvent le && le.Text.StartsWith("Cả đội gục")) reset = true;
                g.Events.Clear();
            }
            Assert.Greater(boss.Hp, 0, "một mình cấp 60 không hạ được trùm ải 1 mức 30 trong 5 phút");
            Assert.IsTrue(reset, "gục thì trùm về chỗ, hồi đầy máu");
        }

        // Luật trúng trượt mới (29/12/2026): đo cùng hạt giống, luật cũ hạ trùm sau 217 giây; mọi người trượt theo né thì 657 giây, cả đội gục 3 lần
        // (trùm hồi đầy máu), né của trùm bằng 0 vẫn 486 giây, gục 1 lần. Không tự nới khung thời gian, chờ chủ dự án chốt.
        // Đo lại 30/12/2026 (UseAR theo engine, sàn trúng 66%, cấp + 1): hạt 5 của test này 289 giây (người chơi gục 3 lần), hạt 7 là 298 giây,
        // hạt 11 là 234 giây; vẫn trên khoảng 3 phút nên giữ Ignore
        [Test, Ignore("chờ chủ dự án chốt nhịp trận: đo 30/12/2026 hạ trùm ải 1 mất 289 giây (29/12 là 657 giây), mục tiêu khoảng 3 phút")]
        public void DoiHaTrumAi1TrongMotDenBaPhut()
        {
            var g = Hero(); var bot = new LacKiem.Bot.Bot(g) { On = true };
            g.Chat("pt đi tàng kiếm"); var d = g.Dungeon; var boss = St1Boss(g, d);
            double t = 0;
            for (; t < 420 && boss.Hp > 0; t += DT) { g.Tick(DT); bot.Tick(DT); g.Events.Clear(); }
            Assert.LessOrEqual(boss.Hp, 0, "đội 5 người cùng cấp hạ được trùm ải 1");
            // Chủ dự án 26/12/2026 tăng sức trùm Tàng Kiếm (máu × 3, phòng thủ × 2, công × 2, tốc đánh × 2): khoảng 2–7 phút thay vì 1–3 phút
            Assert.That(t, Is.InRange(90, 420), "hạ trùm ải 1 mất khoảng 2–7 phút");
        }

        /// <summary>Đồng đội tự xông vào quái gây hấn quanh đội (không chờ bị đánh); buff của nhánh hỗ trợ phủ cả người chơi</summary>
        [Test]
        public void DongDoiTuDanhVaBuffCaDoi()
        {
            var g = Hero(); g.Chat("pt đi tàng kiếm"); var d = g.Dungeon;
            var p = g.Player; var near = g.Mobs.Find(m => m.Hp > 0 && m.Def.Atk > 0 && m.Def.Aggro > 0);
            Assert.IsNotNull(near);
            foreach (var m in g.Mobs) if (m != near && m.Def.Atk > 0) { m.X = m.Px = 1; m.Y = m.Py = 1; m.Home = new Pt(1, 1); }
            // Cả đội ra khoảng sân rộng chỗ trùm ải 1; quái đứng cách 5 ô, chưa nhắm ai, người chơi đứng yên không đánh
            var bp = TangKiemGen.BOSS[1]; p.X = p.Px = bp[0]; p.Y = p.Py = bp[1];
            foreach (var a in g.Allies) { var q = PathFind.NearestFree(g.Map, new Pt(p.X - 1.5, p.Y + 1)); a.X = a.Px = q.X; a.Y = a.Py = q.Y; a.Path.Clear(); }
            var at = PathFind.NearestFree(g.Map, new Pt(p.X + 5, p.Y));
            near.X = near.Px = at.X; near.Y = near.Py = at.Y; near.Home = at; near.Target = 0; double hp0 = near.Hp;
            p.St.Speed = 0;
            for (int i = 0; i < 8 / DT; i++) { g.Tick(DT); g.Events.Clear(); }
            Assert.Less(near.Hp, hp0, "đồng đội tự đánh quái gần đội");
            // Nhánh hỗ trợ trong đội (Bots.SUPPORT) buff cho cả người chơi: người chơi có buff từ chiêu của phái khác
            bool support = g.Allies.Exists(a => Bots.SUPPORT.Contains(g.AllyChar(a).Branch));
            if (support) Assert.IsTrue(p.Buffs.Exists(b => Skills.SKILL[b.Id] != null && Skills.SKILL[b.Id].Sect != g.C.Sect), "người chơi nhận buff của đồng đội hỗ trợ");
        }

        [Test]
        public void RoiPhoBanBangChat()
        {
            var g = Hero(); string town = g.Map.Def.Id;
            g.Chat("pt đi tàng kiếm"); Assert.IsNotNull(g.Dungeon);
            g.Chat("ra"); Assert.IsNull(g.Dungeon); Assert.AreEqual(town, g.Map.Def.Id);
        }

        /// <summary>Tàng Kiếm vàng (chủ dự án 26/12/2026 tăng tỉ lệ): trùm ải 5, mức 60, người chơi từ cấp 80; tỉ lệ server nhân HK_MUL, mẫu đúng giới</summary>
        [Test]
        public void TangKiemVang()
        {
            Assert.IsTrue(TangKiem.HkOn(5, 60, 80)); Assert.IsFalse(TangKiem.HkOn(4, 60, 90)); Assert.IsFalse(TangKiem.HkOn(5, 50, 90)); Assert.IsFalse(TangKiem.HkOn(5, 60, 79));
            Assert.AreEqual(0, TangKiem.HkTotal(79), 1e-12);
            Assert.AreEqual(0.0315 * TangKiem.HK_MUL, TangKiem.HkTotal(80), 1e-9); Assert.AreEqual(0.0335 * TangKiem.HK_MUL, TangKiem.HkTotal(95), 1e-9);
            Assert.Greater(TangKiem.HK_MUL, 1, "tỉ lệ đã tăng so với server");
            // Một lần quay ra đủ sáu món, ngoài tổng tỉ lệ thì không trúng
            var seen = new System.Collections.Generic.HashSet<string>(); double tot = TangKiem.HkTotal(80);
            for (double r = 0; r < tot; r += 0.0001) seen.Add(TangKiem.HkRoll(r, 80));
            Assert.AreEqual(6, seen.Count); Assert.IsNull(TangKiem.HkRoll(tot, 80)); Assert.IsNull(TangKiem.HkRoll(0, 70));
            Assert.AreEqual("100_97", TangKiem.HkTpl("100_95", "nu")); Assert.AreEqual("100_95", TangKiem.HkTpl("100_95", "nam")); Assert.AreEqual("102_38", TangKiem.HkTpl("102_38", "nu"));
            if (!Jx2Items.LoadDefault()) Assert.Ignore("chưa có Jx2Data/items.tsv");
            foreach (var d in TangKiem.HK_DROP)
                foreach (var sx in new[] { "nam", "nu" })
                {
                    var t = Jx2Items.Get(TangKiem.HkTpl(d.Tpl, sx)); Assert.IsNotNull(t, d.Tpl); Assert.AreEqual(80, t.Lvl, 1e-9, t.Id);
                    StringAssert.Contains("Tàng Kiếm", t.Name + " " + t.Desc, t.Id); Assert.IsTrue(t.Sex == 0 || t.Sex == (sx == "nu" ? 2 : 1), t.Id);
                }
        }

        /// <summary>Đồ Tàng Kiếm đúng mẫu server: đồ quý bộ tím (mức 60, từ cấp 70), rương tinh chế ra bộ 5x/7x của lưu phái, không còn rơi ngẫu nhiên</summary>
        [Test]
        public void DoTangKiemDungMau()
        {
            Assert.IsTrue(TangKiem.GoodOn(60, 70)); Assert.IsFalse(TangKiem.GoodOn(60, 69)); Assert.IsFalse(TangKiem.GoodOn(50, 90));
            Assert.AreEqual("100_93", TangKiem.GoodTpl(2, "nu")); Assert.AreEqual("102_36", TangKiem.GoodTpl(3, "nu")); Assert.AreEqual("103_91", TangKiem.GoodTpl(4, "nam"));
            Assert.AreEqual(250101, TangKiem.TkSet(2, 5, 1), 1e-9); Assert.AreEqual(2170301, TangKiem.TkSet(21, 7, 3), 1e-9);
            Assert.AreEqual(14, TangKiem.TkRoute("daogia")); Assert.AreEqual(4, TangKiem.TkRoute("votong")); Assert.AreEqual(0, TangKiem.TkRoute(""));
            if (!Jx2Items.LoadDefault()) Assert.Ignore("chưa có Jx2Data/items.tsv");
            // Bộ tím: đúng tên server, cấp 70
            var names = new[] { null, "Tổng Quản khố", "Tổng Quản Ngoại trang", "Tiểu Thư Giới Chỉ", "Trang Chủ mão", "Trưởng Lão Chỉ Hoàn" };
            for (int st = 1; st <= 5; st++) foreach (var sx in new[] { "nam", "nu" })
                {
                    var t = Jx2Items.Get(TangKiem.GoodTpl(st, sx)); Assert.IsNotNull(t, st + sx); Assert.AreEqual(names[st], t.Name); Assert.AreEqual(70, t.Lvl, 1e-9);
                    Assert.IsTrue(TangKiem.IsTkTpl(t), t.Id);
                }
            // Bộ 5x, 7x của mọi lưu phái cũ đủ năm ô, cấp 50, 70; Thiếu Lâm nữ vẫn ra dáng nam, Nga Mi nam ra dáng nữ
            foreach (var r in TangKiem.TK_ROUTES)
                foreach (var bac in new[] { 5, 7 })
                {
                    var ps = TangKiem.TkPieces(r, bac, "nu"); var slots = new System.Collections.Generic.HashSet<string>();
                    foreach (var t in ps) { slots.Add(t.Slot); Assert.AreEqual(bac * 10, t.Lvl, 1e-9, t.Id); Assert.IsTrue(TangKiem.IsTkTpl(t), t.Id); }
                    CollectionAssert.AreEquivalent(new[] { "helm", "armor", "pants", "ring", "weapon" }, slots.ToArray(), $"lưu phái {r} bậc {bac}");
                    Assert.IsNotNull(Jx2Books.BranchOf(r));
                }
            // Không món Tàng Kiếm nào vào bể rơi ngẫu nhiên, ở mọi ô, mọi cấp; món thường vẫn còn
            foreach (var sl in new[] { "helm", "armor", "pants", "ring", "weapon" })
                foreach (var lv in new[] { 50.0, 70, 80, 90 })
                {
                    var c = Jx2Items.Candidates(sl, lv, null, "nam", null); Assert.Greater(c.Count, 0, sl + lv);
                    foreach (var t in c) Assert.IsFalse(TangKiem.IsTkTpl(t), t.Id + " " + t.Name);
                }
            Assert.IsFalse(TangKiem.IsTkTpl(Jx2Items.Get("100_8055")), "Thiên Chi Viêm Đế không phải đồ Tàng Kiếm");
        }

        /// <summary>Điểm tích lũy theo TB_StoreScore (chỉ điểm boss), đổi Bội 5x 100.000 điểm, 7x 500.000 ở Sứ giả</summary>
        [Test]
        public void DiemTichLuyDoiBoi()
        {
            // Mức 60 ải 1: 500 điểm đội / 5 người × 0,7 × 1,65 = 115,5; ải 5 gom 4.580 điểm đội
            // Chủ dự án 28/12/2026: điểm mỗi ải nhân 50
            Assert.AreEqual(116 * 50, TangKiem.StageScore(60, 1), 1e-9); Assert.AreEqual(Js.Round(4580 / 25.0 * 0.7 * 2.25) * 50, TangKiem.StageScore(60, 5), 1e-9);
            Assert.Greater(TangKiem.StageScore(60, 5), TangKiem.StageScore(50, 5)); Assert.AreEqual(0, TangKiem.StageScore(60, 6), 1e-9);
            var g = Hero(); var c = g.C;
            StringAssert.Contains("Sứ giả", g.TkBoiWhy(5));
            var n = World.NpcOfRole(World.TownWith(g.Map.Def.Id, TangKiem.ROLE), TangKiem.ROLE); Assert.IsNotNull(n);
            g.Enter(n.Map, new Pt(n.X, n.Y)); g.Player.X = g.Player.Px = n.X; g.Player.Y = g.Player.Py = n.Y + 1;
            if (!Jx2Items.LoadDefault()) Assert.Ignore("chưa có Jx2Data/items.tsv");
            c.Mats[TangKiem.K_DIEM] = 99999; StringAssert.Contains("không đủ", g.TkBoiWhy(5));
            c.Mats[TangKiem.K_DIEM] = 650000; Assert.IsNull(g.TkBoiWhy(5), g.TkBoiWhy(5));
            Assert.AreEqual("102_1451", g.TkBoiTpl(5).Id); Assert.AreEqual("102_1471", g.TkBoiTpl(7).Id);
            Assert.IsTrue(g.TkBoi(7)); Assert.AreEqual(150000, g.TkScore, 1e-9); Assert.IsTrue(c.Bag.Exists(x => x.T == "102_1471"));
            Assert.IsTrue(g.TkBoi(5)); Assert.AreEqual(50000, g.TkScore, 1e-9); Assert.IsNotNull(g.TkBoiWhy(5));
        }
    }
}
