// Hoạt động thế lực ngoài thành của Thế Lực Ba Phe (Data/BaPheHd.cs, Sim/Game.BaPheHd.cs; docs/thiet-ke/the-luc-ba-phe.md mục 10): Trí Đoạt Kinh
// Thư (dqh_npc.lua, cdz_npc.lua), độ cống hiến và thưởng tuần (dhf_npc.lua), tách Linh Đồ ra Linh Thiết (equip_recycle.txt)
using System;
using System.Linq;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class BaPheHdTests
    {
        bool jx2Was;
        [SetUp] public void Jx2() { jx2Was = World.JX2_ONLY; World.JX2_ONLY = true; }
        [TearDown] public void Restore() => World.JX2_ONLY = jx2Was;

        const double DT = 0.05;
        /// <summary>Nhân vật Võ Đang trùng sinh 5 cấp 90 (đủ gia nhập thế lực), đầy tinh lực</summary>
        static Game Hero()
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 3);
            Assert.IsTrue(g.TestBoost("vodang")); c.Lvl = 90; c.Rebirth = 5; c.Stat.Time = 3600 * 1000; c.Bag.Clear(); g.Refresh();
            return g;
        }
        static void At(Game g, string npc)
        {
            var n = World.Npc(npc); Assert.IsNotNull(n, npc);
            if (g.Map.Def.Id != n.Map) g.Enter(n.Map, new Pt(n.X, n.Y + 1));
            var p = g.Player; p.X = p.Px = n.X; p.Y = p.Py = n.Y + 1; p.Path.Clear(); g.Events.Clear();
            Assert.IsTrue(g.NearNpc(npc), "đứng cạnh " + npc);
        }
        static Game Joined(int f)
        {
            var g = Hero(); At(g, BaPhe.CAMPS[f].Npc); Assert.IsTrue(g.BpJoin(f), g.BpJoinWhy(f)); return g;
        }
        static void Give(Game g, string id, double n, bool bind = false) { var k = Shops.MatKey(id, bind); g.C.Mats[k] = Math.Max(0, g.C.Mats[k]) + n; }
        static double Have(Game g, string id) => Math.Max(0, g.GoodsHave(id, false)) + Math.Max(0, g.GoodsHave(id, true));
        static bool HasBook(Game g, int i) => (((long)g.C.Mats[BaPheHd.K_KT_BOOK]) & (1L << i)) != 0;

        [Test]
        public void DuLieu()
        {
            CollectionAssert.AreEqual(new[] { "jx6000", "jx6100", "jx6200" }, BaPheHd.MAPS);
            for (int f = 0; f < 3; f++)
            {
                var m = World.MAP[BaPheHd.MAPS[f]]; Assert.IsNotNull(m, BaPheHd.MAPS[f]);
                Assert.AreEqual(BaPheHd.MAP_NAMES[f], m.Name);
                var ns = World.NpcsOf(BaPheHd.MAPS[f]);
                Assert.AreEqual(9, ns.Count(n => n.Role == BaPheHd.R_TD), "chín Người Truyền Đạo");
                Assert.AreEqual(1, ns.Count(n => n.Role == BaPheHd.R_KT)); Assert.AreEqual(1, ns.Count(n => n.Role == BaPheHd.R_GX));
                for (int i = 1; i <= 9; i++) { var (ff, ii) = BaPheHd.TdOf(BaPheHd.TdId(f, i)); Assert.AreEqual((f, i), (ff, ii)); }
                CollectionAssert.DoesNotContain(BaPheHd.KtTargets(f), f, "đoạt kinh thư ở bản đồ của hai phe kia");
                Assert.AreEqual(2, BaPheHd.KtTargets(f).Length);
            }
            Assert.AreEqual((-1, 0), BaPheHd.TdOf("jx6000_bp_td10"));
            // Người kề bên theo find_neighbor của server
            CollectionAssert.AreEqual(new[] { 4, 2 }, BaPheHd.KtNear(1));
            CollectionAssert.AreEqual(new[] { 5, 3, 1 }, BaPheHd.KtNear(2));
            CollectionAssert.AreEqual(new[] { 8, 2, 6, 4 }, BaPheHd.KtNear(5));
            CollectionAssert.AreEqual(new[] { 4, 8 }, BaPheHd.KtNear(7));
            CollectionAssert.AreEqual(new[] { 6, 8 }, BaPheHd.KtNear(9));
            // Thưởng StealingBooks_a…g
            CollectionAssert.AreEqual(new[] { 20.0, 20, 20, 20, 10, 10, 10 }, BaPheHd.KT_AWARD.Select(a => a.Dv));
            CollectionAssert.AreEqual(new[] { 4.0, 4, 3, 3, 2, 2, 1 }, BaPheHd.KT_AWARD.Select(a => a.LoiViem));
            CollectionAssert.AreEqual(new[] { 40.0, 40, 30, 30, 20, 0, 0 }, BaPheHd.KT_AWARD.Select(a => a.Gxd));
            Assert.AreSame(BaPheHd.KT_AWARD[6], BaPheHd.KtAward(9), "hỏi nhầm từ 6 lần là mức g");
            // Thưởng tuần
            Assert.AreEqual(0, BaPheHd.GxTier(5000)); Assert.AreEqual(1, BaPheHd.GxTier(4999)); Assert.AreEqual(4, BaPheHd.GxTier(900)); Assert.AreEqual(-1, BaPheHd.GxTier(899));
            CollectionAssert.AreEqual(new[] { 50.0, 20, 0, 10, 0 }, BaPheHd.GX_AWARD.Select(a => a.LoiViem));
            // Kim Cang Kinh: icon client ở ô 379
            var l = ItemLooks.Goods(BaPheHd.KIM_CANG); Assert.IsNotNull(l); Assert.AreEqual("jx2goods:379", l.Art); Assert.AreEqual("Kim Cang Kinh", l.Name);
            Assert.IsNotNull(Shops.UseLine(BaPheHd.KIM_CANG, false));
            Assert.AreEqual(BaPheHd.QdCampOf(20000), BaPheHd.QdCampOf(20000), "cùng ngày cùng bản đồ");
            // Model theo kiểu hiển thị của mẫu server: phó tướng 蚩火大长老, 恶僧, 野利霸岩 (Look.Scale giữ như cũ), Đại Lý Truyền Đạo 中年男,
            // Đoạn Khinh Hầu 大理三皇子, Đạt Tây Ông Tắc 藏剑阁总管30, Lý Kế Minh 金骑兵
            CollectionAssert.AreEqual(new[] { Jx2Npcs.BP_QDPHO_DL, Jx2Npcs.BP_QDPHO_TP, Jx2Npcs.BP_QDPHO_TH }, BaPheHd.QD_AIDE.Select(x => x.Look.Model));
            CollectionAssert.AreEqual(new[] { 1.3, 1.23, 1.55 }, BaPheHd.QD_AIDE.Select(x => x.Look.Scale));
            StringAssert.Contains("enemy_173_173b_173b", Jx2Npcs.BP_QDPHO_DL); StringAssert.Contains("enemy_028_028_028b", Jx2Npcs.BP_QDPHO_TP);
            StringAssert.Contains("enemy_041_041_041b", Jx2Npcs.BP_QDPHO_TH);
            Assert.AreEqual(Jx2Npcs.BP_TD_DL, World.Npc(BaPheHd.TdId(0, 1)).Look.Model); StringAssert.Contains("passby_010_010_010g", Jx2Npcs.BP_TD_DL);
            Assert.AreEqual(Jx2Npcs.BP_KT_DL, World.Npc(BaPheHd.KtGiverId(0)).Look.Model); StringAssert.Contains("enemy_170_170_170b", Jx2Npcs.BP_KT_DL);
            Assert.AreEqual(Jx2Npcs.BP_KT_TP, World.Npc(BaPheHd.KtGiverId(1)).Look.Model); StringAssert.Contains("enemy_140_140_140b", Jx2Npcs.BP_KT_TP);
            Assert.AreEqual(Jx2Npcs.BP_GX_TH, World.Npc(BaPheHd.GxId(2)).Look.Model); StringAssert.Contains("enemy_064_064b_064b", Jx2Npcs.BP_GX_TH);
        }

        [Test]
        public void ChoDungDiDuocTuDiemVao()
        {
            // Mọi NPC của hoạt động đứng ở ô đi được và đi tới được từ điểm vào của bản đồ
            var g = Hero();
            foreach (var n in BaPheHd.NPCS)
            {
                if (g.Map.Def.Id != n.Map) g.Enter(n.Map);
                var path = PathFind.FindPath(g.Map, g.Map.Entry, new Pt(n.X, n.Y));
                Assert.Greater(path.Count, 0, n.Id + " đi tới được");
                var last = path[path.Count - 1]; Assert.Less(Math.Abs(last.X - n.X) + Math.Abs(last.Y - n.Y), 1.5, n.Id + " tới sát chỗ đứng");
            }
        }

        [Test]
        public void TriDoatKinhThu()
        {
            var g = Joined(0); var c = g.C;
            // Chưa ở bản đồ thế lực: người giao việc ở Thiên Long Tự
            StringAssert.Contains("Đoạn Khinh Hầu", g.KtTakeWhy());
            At(g, BaPheHd.KtGiverId(0));
            double tl = g.TinhLucNow; Assert.GreaterOrEqual(tl, 5);
            Assert.IsNull(g.KtTakeWhy()); Assert.IsTrue(g.KtTake());
            Assert.AreEqual(tl - 5, g.TinhLucNow, 1e-9, "tiêu hao 5 tinh lực");
            Assert.IsTrue(g.KtHeld); Assert.Contains(g.KtTo, BaPheHd.KtTargets(0));
            Assert.AreEqual(3, Enumerable.Range(1, 9).Count(i => HasBook(g, i)), "ba người giữ sách");
            Assert.IsNotNull(g.KtTakeWhy(), "đang làm thì không nhận nữa"); StringAssert.Contains(BaPheHd.MAP_NAMES[g.KtTo], g.KtTakeWhy());
            Assert.AreEqual(BaPheHd.KT_NOT_DONE, g.KtClaimWhy());
            // Người Truyền Đạo ở bản đồ của mình chỉ nhắc sang phe địch
            Assert.AreEqual(BaPheHd.KT_TD_OWN, g.KtTdSay(BaPheHd.TdId(0, 1)));
            int to = g.KtTo, other = BaPheHd.KtTargets(0).First(x => x != to);
            Assert.AreEqual(BaPheHd.KT_TD_HI[other], g.KtTdSay(BaPheHd.TdId(other, 1)), "bản đồ không phải đích thì chỉ chào");
            // Hỏi nhầm: mất nửa sinh lực, hai quân sĩ hiện ra, gợi ý số sách của người kề bên
            int wrong = Enumerable.Range(1, 9).First(i => !HasBook(g, i));
            At(g, BaPheHd.TdId(to, wrong)); var p = g.Player; p.Hp = p.St.HpMax; double hp = p.Hp; int mobs0 = g.Mobs.Count;
            Assert.IsNull(g.KtTdSay(BaPheHd.TdId(to, wrong))); Assert.IsNull(g.KtStealWhy(BaPheHd.TdId(to, wrong)));
            var say = g.KtSteal(BaPheHd.TdId(to, wrong));
            int near = BaPheHd.KtNear(wrong).Count(j => HasBook(g, j));
            Assert.AreEqual(BaPheHd.KtTdHint(string.Join(", ", BaPheHd.KtNear(wrong).Select(j => BaPheHd.KT_ORD[j - 1])), near), say);
            Assert.AreEqual(Math.Floor(hp / 2), p.Hp, 1e-9, "mất nửa sinh lực");
            Assert.AreEqual(mobs0 + 2, g.Mobs.Count, "hai quân sĩ");
            var guards = g.Mobs.Skip(mobs0).ToList();
            Assert.IsTrue(guards.All(x => x.Name == "Tây Hạ Quân Sĩ" || x.Name == "Thổ Phồn Phiên Tăng"));
            Assert.IsTrue(guards.All(x => x.St.HpMax == 60000 && x.Lvl == 85));
            Assert.AreEqual(1, g.KtMiss); Assert.AreEqual(BaPheHd.KT_TD_EMPTY, g.KtTdSay(BaPheHd.TdId(to, wrong)), "hỏi lại thì báo hết sách");
            // Quân sĩ tan sau 5 phút
            c.Clock += BaPheHd.KT_GUARD_LIFE + 1; g.Tick(DT);
            Assert.IsFalse(g.Mobs.Any(x => guards.Contains(x)), "quân sĩ biến mất sau 5 phút");
            // Hỏi đúng ba người: đủ 3 Kim Cang Kinh (khóa), người khác báo đã đủ
            foreach (int i in Enumerable.Range(1, 9).Where(i => HasBook(g, i)))
            {
                At(g, BaPheHd.TdId(to, i)); Assert.AreEqual(BaPheHd.KT_TD_GIVE[to], g.KtSteal(BaPheHd.TdId(to, i)));
            }
            Assert.AreEqual(3, g.KtBooks); Assert.AreEqual(3, g.GoodsHave(BaPheHd.KIM_CANG, true), 1e-9);
            int rest = Enumerable.Range(1, 9).First(i => !HasBook(g, i) && i != wrong);
            Assert.AreEqual(BaPheHd.KT_TD_FULL, g.KtTdSay(BaPheHd.TdId(to, rest)));
            // Trả việc: hỏi nhầm 1 lần là mức b (20 danh vọng, 4 Lôi Viêm Thạch, 3 Hào Hiệp Lệnh, 40 cống hiến, 5.000.000 kinh nghiệm JX2)
            At(g, BaPheHd.KtGiverId(0)); double xp0 = c.Xp, lv0 = c.Lvl, hh0 = Have(g, VanSuc.HAO_HIEP);
            Assert.IsNull(g.KtClaimWhy()); Assert.IsTrue(g.KtClaim());
            Assert.AreEqual(20, g.BpPoints(0), 1e-9); Assert.AreEqual(4, g.GoodsHave(BaPhe.LOI_VIEM, false), 1e-9, "Lôi Viêm Thạch không khóa");
            Assert.AreEqual(hh0 + 3, Have(g, VanSuc.HAO_HIEP), 1e-9); Assert.AreEqual(40, g.BpGxd, 1e-9);
            Assert.AreEqual(0, g.KtBooks); Assert.IsFalse(g.KtHeld); Assert.AreEqual(0, g.KtMiss);
            if (c.Lvl == lv0) Assert.AreEqual(xp0 + WorldBoss.Xp(5000000, 90, 5), c.Xp, 1);
            // Nhận lại được ngay (chỉ tốn tinh lực)
            Assert.IsNull(g.KtTakeWhy());
        }

        [Test]
        public void HuyVaBoQua()
        {
            var g = Joined(2); At(g, BaPheHd.KtGiverId(2));
            Assert.IsTrue(g.KtTake()); Give(g, BaPheHd.KIM_CANG, 2, true);
            Assert.IsTrue(g.KtCancel()); Assert.IsFalse(g.KtHeld); Assert.AreEqual(0, g.KtBooks, "hủy thì thu Kim Cang Kinh");
            // Bỏ qua: 3 Thiên Kiêu Lệnh và 5 tinh lực, thưởng mức c
            StringAssert.Contains("Thiên Kiêu Lệnh", g.KtSkipWhy());
            Give(g, ThuongHai.TKL, 3); double tl = g.TinhLucNow;
            Assert.IsNull(g.KtSkipWhy()); Assert.IsTrue(g.KtSkip());
            Assert.AreEqual(0, g.TklHave(), 1e-9); Assert.AreEqual(tl - 5, g.TinhLucNow, 1e-9);
            Assert.AreEqual(20, g.BpPoints(2), 1e-9); Assert.AreEqual(3, Have(g, BaPhe.LOI_VIEM), 1e-9); Assert.AreEqual(30, g.BpGxd, 1e-9);
            // Hết tinh lực
            g.C.Mats[TinhLuc.K_POINTS] = 4; Assert.AreEqual(BaPheHd.KT_NO_ENERGY, g.KtTakeWhy());
            // Khác thế lực: chỉ chào
            At(g, BaPheHd.KtGiverId(0)); Assert.AreEqual(BaPheHd.KT_OTHER, g.KtTakeWhy());
        }

        [Test]
        public void CongHienTuan()
        {
            var g = Joined(1); var c = g.C; At(g, BaPheHd.GxId(1));
            Assert.AreEqual(BaPheHd.GX_LOW, g.BpGxdAwardWhy());
            // 2.100 điểm: mức 2.100 (50.000.000 kinh nghiệm JX2, 5 Hào Hiệp Lệnh, 20 Lôi Viêm Thạch)
            double wk = NangDong.WeekOf(Economy.DayOf(c.Epoch));
            c.Mats[BaPheHd.K_GXD] = 2100; c.Mats[BaPheHd.K_GXD_WEEK] = wk; Assert.AreEqual(2100, g.BpGxd);
            Assert.IsNull(g.BpGxdAwardWhy()); Assert.IsTrue(g.BpGxdAward());
            Assert.AreEqual(20, Have(g, BaPhe.LOI_VIEM), 1e-9); Assert.AreEqual(5, Have(g, VanSuc.HAO_HIEP), 1e-9);
            Assert.AreEqual(BaPheHd.GX_GOT, g.BpGxdAwardWhy(), "mỗi tuần một lần");
            // Sang tuần sau: độ cống hiến về 0, nhận lại được khi đủ
            c.Epoch += 7 * 86400e3; Assert.AreEqual(0, g.BpGxd); Assert.AreEqual(BaPheHd.GX_LOW, g.BpGxdAwardWhy());
            // Người phát thưởng của phe khác chỉ chào
            At(g, BaPheHd.GxId(0)); Assert.AreEqual(BaPheHd.KT_OTHER, g.BpGxdAwardWhy());
            At(g, BaPheHd.KtGiverId(1)); StringAssert.Contains(BaPheHd.GX_NPC[1], g.BpGxdAwardWhy());
        }

        [Test]
        public void RoiTheLucXoaCongHienVaViec()
        {
            var g = Joined(0); var c = g.C; At(g, BaPheHd.KtGiverId(0)); Assert.IsTrue(g.KtTake());
            c.Mats[BaPheHd.K_GXD] = 500; c.Mats[BaPheHd.K_GXD_WEEK] = NangDong.WeekOf(Economy.DayOf(c.Epoch));
            c.Mats[BaPhe.K_JOIN] = Economy.DayOf(c.Epoch) - 8; At(g, BaPhe.NPC_DHH);
            Assert.IsTrue(g.BpLeave(), g.BpLeaveWhy());
            Assert.AreEqual(0, g.BpGxd); Assert.IsFalse(g.KtHeld);
        }

        /// <summary>Ngày đầu tiên từ day0 mà Quân Đoàn ra ở bản đồ của phe f</summary>
        static double DayOf(int f, double day0) { for (double d = day0; ; d++) if (BaPheHd.QdCampOf(d) == f) return d; }
        static void StepQd(Game g, int n = 1) { for (int i = 0; i < n; i++) { g.Tick(DT); g.Events.Clear(); if (!g.Dead) g.Player.Hp = g.Player.St.HpMax; } }

        [Test]
        public void QuanDoanBiHa()
        {
            // Người chơi Đại Lý, Quân Đoàn ở Quỳnh Kết (Thổ Phồn) lúc 21:16: hạ chủ tướng thì nhận thưởng và một túi (10 Võ Lâm Minh Tín Vật)
            var g = Joined(0); var c = g.C; g.QdOn = true;
            double day = DayOf(1, Economy.DayOf(c.Epoch) + 1); c.Epoch = BaPheHd.QdStart(day) + 60e3;
            StepQd(g); Assert.IsNotNull(g.Qd); Assert.AreEqual(1, g.Qd.F); Assert.AreEqual(0, g.Qd.LeadId, "chưa ở bản đồ thì chưa có thân");
            g.Enter(BaPheHd.MAPS[1]); StepQd(g);
            var lead = g.Mobs.Find(m => m.Id == g.Qd.LeadId); Assert.IsNotNull(lead); Assert.AreEqual(BaPheHd.QD_HP, lead.St.HpMax);
            Assert.AreEqual(2, g.Mobs.Count(m => m.Def == BaPheHd.QD_AIDE[1]), "hai phó tướng");
            Assert.Greater(g.QdLeft, 0); Assert.LessOrEqual(g.QdLeft, BaPheHd.QD_LIFE);
            // Rời bản đồ giữ máu
            lead.Hp = 1234567; StepQd(g); g.Enter("jx400"); StepQd(g); Assert.AreEqual(0, g.Qd.LeadId); Assert.AreEqual(1234567, g.Qd.LeadHp);
            g.Enter(BaPheHd.MAPS[1]); StepQd(g); lead = g.Mobs.Find(m => m.Id == g.Qd.LeadId); Assert.AreEqual(1234567, lead.Hp);
            double tin0 = Have(g, BaPhe.TIN_VAT), hh0 = Have(g, VanSuc.HAO_HIEP), tk0 = g.TklHave(), gx0 = g.BpGxd;
            var p = g.Player; p.X = p.Px = lead.X + 1.2; p.Y = p.Py = lead.Y; p.Path.Clear(); lead.Hp = 1; g.Attack(lead.Id);
            for (int i = 0; i < 400 && g.Qd.Status == "live"; i++) StepQd(g);
            Assert.AreEqual("dead", g.Qd.Status); Assert.AreEqual(day, c.Mats[BaPheHd.K_QD_DONE]);
            Assert.AreEqual(tin0 + 10, Have(g, BaPhe.TIN_VAT), 1e-9); Assert.AreEqual(tk0 + 3, g.TklHave(), 1e-9);
            Assert.AreEqual(hh0 + 6, Have(g, VanSuc.HAO_HIEP), 1e-9, "1 Hào Hiệp Lệnh của thưởng, 5 của túi"); Assert.AreEqual(gx0 + 20, g.BpGxd, 1e-9);
            Assert.AreEqual(day, c.Mats[BaPheHd.K_QD_PICK], "mỗi ngày một túi");
            // Không ra lại trong ngày dù mở lại game
            g.Qd = null; StepQd(g); Assert.IsNull(g.Qd);
        }

        [Test]
        public void QuanDoanTanChoTheLucMinh()
        {
            // Người chơi Tây Hạ đứng ở Hưng Khánh khi Quân Đoàn Tây Hạ tan sau 15 phút: nhận thưởng và túi quà tặng; người phe khác đứng đó thì không
            var g = Joined(2); var c = g.C; g.QdOn = true;
            double day = DayOf(2, Economy.DayOf(c.Epoch) + 1); c.Epoch = BaPheHd.QdStart(day) + 60e3;
            g.Enter(BaPheHd.MAPS[2]); StepQd(g); Assert.IsNotNull(g.Qd); Assert.AreNotEqual(0, g.Qd.LeadId);
            double tin0 = Have(g, BaPhe.TIN_VAT);
            c.Epoch = g.Qd.End + 1; StepQd(g);
            Assert.AreEqual("gone", g.Qd.Status); Assert.IsFalse(g.Mobs.Any(m => m.Def == BaPheHd.QD_LEAD[2]), "tan thì bỏ thân");
            Assert.AreEqual(tin0 + 10, Have(g, BaPhe.TIN_VAT), 1e-9);
            var h = Joined(0); var hc = h.C; h.QdOn = true; hc.Epoch = BaPheHd.QdStart(day) + 60e3;
            h.Enter(BaPheHd.MAPS[2]); StepQd(h); double t1 = Have(h, BaPhe.TIN_VAT);
            hc.Epoch = h.Qd.End + 1; StepQd(h); Assert.AreEqual("gone", h.Qd.Status); Assert.AreEqual(t1, Have(h, BaPhe.TIN_VAT), 1e-9, "phe khác không có quà tặng");
            // Ngoài khung giờ thì không có
            var k = Joined(1); k.QdOn = true; k.C.Epoch = BaPheHd.QdStart(day) - 60e3; StepQd(k); Assert.IsNull(k.Qd);
            k.C.Epoch = BaPheHd.QdStart(day) + BaPheHd.QD_LIFE * 1000 + 60e3; StepQd(k); Assert.IsNull(k.Qd, "khung 21:15 đã qua 15 phút thì không ra");
        }

        [Test]
        public void TachLinhDo()
        {
            if (!Jx2Items.LoadDefault()) Assert.Ignore("chưa có Jx2Data/items.tsv");
            // Mẫu Linh Đồ có trong items.tsv đều tách được; món khác thì không
            foreach (var t in BaPheHd.LD_WEAPON) { var tp = Jx2Items.Get(t); if (tp != null) Assert.IsTrue(BaPheHd.LdOk(Items.FromTpl(tp, 1, "vodang")), t); }
            foreach (var t in new[] { "102_30221", "102_30222", "100_30235", "103_30237", "101_30245" }) { var tp = Jx2Items.Get(t); Assert.IsNotNull(tp, t); Assert.IsTrue(BaPheHd.LdOk(Items.FromTpl(tp, 1, "vodang")), t); }
            Assert.IsFalse(BaPheHd.LdOk(Items.FromTpl(Jx2Items.Get("102_30207"), 1, "vodang")), "Liêu Lôi Hổ Soái Phù không phải Linh Đồ");
            var g = Hero(); var c = g.C;
            var it = Items.FromTpl(Jx2Items.Get("102_30221"), c.NextId++, c.Sect); c.Bag.Add(it);
            StringAssert.Contains("Chủ tiệm vũ khí", g.LdRecycleWhy(it));
            var n = World.NpcOfRole(VanSuc.NPC_MAP, VanSuc.RECYCLE_ROLE); g.Enter(n.Map, new Pt(n.X, n.Y)); g.Player.X = n.X; g.Player.Y = n.Y + 1;
            Assert.IsNull(g.LdRecycleWhy(it)); Assert.IsTrue(g.LdRecycle(it));
            Assert.IsFalse(c.Bag.Contains(it)); Assert.AreEqual(1, g.GoodsHave(BaPhe.LINH_THIET, false), 1e-9, "1 Linh Thiết không khóa");
            var other = Items.FromTpl(Jx2Items.Get("102_30207"), c.NextId++, c.Sect); c.Bag.Add(other);
            Assert.IsNotNull(g.LdRecycleWhy(other)); Assert.IsFalse(g.LdRecycle(other)); Assert.IsTrue(c.Bag.Contains(other));
        }
    }
}
