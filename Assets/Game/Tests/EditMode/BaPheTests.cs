// Thế Lực Ba Phe và trang sức Hào Hiệp (Data/BaPhe.cs, Data/HaoHiep.cs, Sim/Game.BaPhe.cs, Sim/Game.HaoHiep.cs; docs/thiet-ke/the-luc-ba-phe.md)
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
    public class BaPheTests
    {
        bool jx2Was;
        [SetUp] public void Jx2() { jx2Was = World.JX2_ONLY; World.JX2_ONLY = true; }
        [TearDown] public void Restore() => World.JX2_ONLY = jx2Was;

        const double DT = 0.05;
        static void Step(Game g, int n = 1)
        {
            for (int i = 0; i < n; i++)
            {
                g.Tick(DT); g.Events.Clear();
                if (!g.Dead) g.Player.Hp = g.Player.St.HpMax;
                foreach (var a in g.Allies) if (a.Hp > 0) a.Hp = a.St.HpMax;
            }
        }
        /// <summary>Nhân vật Võ Đang trùng sinh rb cấp lvl ở Đại Lý phủ</summary>
        static Game Hero(double rb = 8, double lvl = 90)
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 3);
            Assert.IsTrue(g.TestBoost("vodang")); c.Lvl = lvl; c.Rebirth = rb; c.Stat.Time = 3600 * 1000; g.Refresh();
            return g;
        }
        static void At(Game g, string npc)
        {
            var n = World.Npc(npc); Assert.IsNotNull(n, npc);
            if (g.Map.Def.Id != n.Map) g.Enter(n.Map, new Pt(n.X, n.Y + 1));
            var p = g.Player; p.X = p.Px = n.X; p.Y = p.Py = n.Y + 1; p.Path.Clear(); g.Events.Clear();
            Assert.IsTrue(g.NearNpc(npc), "đứng cạnh " + npc);
        }
        static void Give(Game g, string id, double n, bool bind = false) { var k = Shops.MatKey(id, bind); g.C.Mats[k] = Math.Max(0, g.C.Mats[k]) + n; }
        static double Have(Game g, string id) => Math.Max(0, g.GoodsHave(id, false)) + Math.Max(0, g.GoodsHave(id, true));

        [Test]
        public void DuLieu()
        {
            Assert.AreEqual(new[] { 3324.0, 3325, 3326 }, BaPhe.CAMPS.Select(x => x.Task).ToArray(), "pop 0 Đại Lý, 1 Thổ Phồn, 2 Tây Hạ");
            Assert.AreEqual(new[] { 3064, 3066, 3065 }, BaPhe.CAMPS.Select(x => x.Shop).ToArray());
            Assert.AreEqual(new[] { 1, 2, 3 }, BaPhe.CAMPS.Select(x => x.Camp).ToArray());
            Assert.AreEqual(new[] { 0.0, 2000, 8000, 20000, 40000, 80000 }, BaPhe.TIERS);
            Assert.AreEqual("Cựu phụ thịnh danh", BaPhe.TierName(40000)); Assert.AreEqual("Công danh lớn lao", BaPhe.TierName(39999));
            for (int f = 0; f < 3; f++)
            {
                Assert.AreEqual("dv_" + Js.Num(BaPhe.CAMPS[f].Task), BaPhe.Key(f));
                Assert.AreEqual(f, BaPhe.CampOfNpc(BaPhe.CAMPS[f].Npc));
                Assert.IsNotNull(Mounts.Get(BaPhe.CAMPS[f].Mount), BaPhe.CAMPS[f].Mount);
                foreach (var w in BaPhe.Wares(f))
                {
                    if (w.Id != null) Assert.IsNotNull(ItemLooks.Goods(w.Id), w.Id);
                    foreach (var (id, _) in w.Cost) Assert.IsNotNull(ItemLooks.Goods(id), id);
                    CollectionAssert.Contains(BaPhe.TIERS, w.Pop);
                }
                Assert.IsFalse(BaPhe.Wares(f).Any(w => w.Id == BaPhe.LINH_THIET), "server không bán Linh Thiết ở tiệm thế lực");
            }
            // Món hàng mới: icon client ở ô 370 tới 378 của atlas goods-icons
            for (int i = 0; i < BaPhe.GOODS.Length; i++)
            {
                var l = ItemLooks.Goods(BaPhe.GOODS[i]); Assert.IsNotNull(l, BaPhe.GOODS[i]); Assert.AreEqual("jx2goods:" + (370 + i), l.Art, BaPhe.GOODS[i]);
            }
            Assert.IsTrue(Shops.Usable(BaPhe.TIN_VAT) && Shops.Usable(BaPhe.BIEU_DUONG)); Assert.IsFalse(Shops.Usable(BaPhe.LUU_LI_KIM));
            // Năm mốc thưởng, Linh Thiết khóa ở mốc 40.000
            Assert.AreEqual(5, BaPhe.AWARDS.Length);
            Assert.IsTrue(BaPhe.AWARDS[3].Any(x => x.Id == BaPhe.LINH_THIET && x.N == 10 && x.Bind));
            // Sáu NPC ở Đại Lý phủ, đứng ô đi được, không chung ô, đi bộ tới được
            var m = Jx2Maps.ALL[BaPhe.NPC_MAP]; var blk = m.Block(); var g = Hero(); g.Enter(BaPhe.NPC_MAP); g.Events.Clear();
            foreach (var n in BaPhe.NPCS)
            {
                Assert.AreSame(n, World.Npc(n.Id), n.Id); Assert.AreEqual(BaPhe.NPC_MAP, n.Map);
                Assert.AreEqual(0, blk[(int)n.Y * m.N + (int)n.X], n.Id + " đứng trên ô chặn");
                Assert.AreEqual(1, World.NpcsOf(n.Map).Count(o => (int)o.X == (int)n.X && (int)o.Y == (int)n.Y), n.Id + " chung ô");
                g.GoNpc(n.Id); for (int i = 0; i < 20 * 120 && !g.NearNpc(n.Id); i++) { g.Tick(DT); g.Events.Clear(); }
                Assert.IsTrue(g.NearNpc(n.Id), "đi bộ tới " + n.Id);
            }
            // Model theo kiểu hiển thị của mẫu server: Đoạn Hòa Huyền 张择端, Lý Đức Dực 大理二皇子, Lý Nguyên Trân 西洋贵妇
            Assert.AreEqual(Jx2Npcs.BP_DHH, World.Npc(BaPhe.NPC_DHH).Look.Model); StringAssert.Contains("passby_010_010_010a", Jx2Npcs.BP_DHH);
            Assert.AreEqual(Jx2Npcs.BP_LDD, World.Npc(BaPhe.NPC_LDD).Look.Model); StringAssert.Contains("enemy_170_170_170a", Jx2Npcs.BP_LDD);
            Assert.AreEqual(Jx2Npcs.BP_LNT, World.Npc(BaPhe.NPC_LNT).Look.Model); StringAssert.Contains("passby_107_107_107a", Jx2Npcs.BP_LNT);
            // Chuỗi 313–317: bước liền nhau, kinh nghiệm theo gtask_prize 30486–30490, quái và bãi có thật
            Assert.AreEqual(new[] { 313, 314, 315, 316, 317 }, BaPhe.STEPS.Select(s => s.Id).ToArray());
            Assert.AreEqual(new[] { 2e6, 4.5e6, 7e6, 9.5e6, 12e6 }, BaPhe.STEPS.Select(s => s.Xp).ToArray());
            Assert.AreEqual(new[] { 0.0, 1, 2, 4, 0 }, BaPhe.STEPS.Select(s => s.Skip).ToArray());
            Assert.IsTrue(World.MAP["jx6100"].Camps.Exists(x => x.Mob == BaPhe.MOB_PHAN_LOAN), "Bộ tộc phản loạn ở Quỳnh Kết");
            Assert.AreEqual(2351, VanKiemTrungGen.MOBS[VanKiemTrung.M_NHAN].Row);
            foreach (var s in BaPhe.STEPS) { Assert.IsNotNull(World.Npc(BaPhe.NpcOfRole(s.Giver)), s.Id + " người giao"); Assert.IsNotNull(World.Npc(BaPhe.NpcOfRole(s.To)), s.Id + " người nhận"); }
            // Hào Hiệp: hai món dưỡng thành theo bảng 41, 39, 12, đeo từ trùng sinh 8 cấp 90
            foreach (var t in HaoHiep.OUT)
            {
                var p = KimXa.Piece(t); Assert.IsNotNull(p, t); Assert.IsTrue(KimXa.IsHaoHiep(p)); Assert.AreEqual("ring", p.Slot);
                Assert.AreEqual(890, p.Lvl); Assert.AreEqual(41, p.Grow); Assert.AreEqual(39, p.Unlock); Assert.AreEqual(12, p.Exp);
            }
            Assert.AreEqual(63, KimXa.PIECES.Length, "bảng Kim Xà giữ nguyên");
        }

        [Test]
        public void GiaNhapDanhVongRoi()
        {
            var g = Hero(4, 99); var c = g.C;
            At(g, BaPhe.NPC_DHH); Assert.AreEqual(BaPhe.SAY_LVL, g.BpJoinWhy(0), "dưới trùng sinh 5 cấp 90");
            c.Rebirth = 5; c.Lvl = 90; Assert.IsNull(g.BpJoinWhy(0));
            StringAssert.Contains("Cát Khâm Xích Ba", g.BpJoinWhy(1), "phải đứng gần NPC của thế lực đó");
            Give(g, BaPhe.TIN_VAT, 3); Assert.AreEqual(BaPhe.SAY_NO_CAMP, g.UseGoodsWhy(BaPhe.TIN_VAT), "chưa vào thế lực thì không dùng");
            Assert.IsTrue(g.BpJoin(0)); Assert.AreEqual(1, g.BpCamp);
            At(g, BaPhe.NPC_CKXB); Assert.AreEqual(BaPhe.SAY_OTHER, g.BpJoinWhy(1));
            // Vật phẩm cộng vào thế lực đang ở
            Assert.IsTrue(g.UseGoods(BaPhe.TIN_VAT)); Assert.AreEqual(5, g.BpPoints(0), 1e-9); Assert.AreEqual(0, g.BpPoints(1), 1e-9);
            Give(g, BaPhe.BIEU_DUONG, 2); Assert.AreEqual(2, g.UseGoodsN(BaPhe.BIEU_DUONG, 5), 1e-9); Assert.AreEqual(25, g.BpPoints(0), 1e-9);
            c.Mats[BaPhe.Key(0)] = BaPhe.CAP - 1; Give(g, BaPhe.BIEU_DUONG, 1); g.UseGoods(BaPhe.BIEU_DUONG); Assert.AreEqual(BaPhe.CAP, g.BpPoints(0), 1e-9, "trần 80.000");
            // Rời: phải đủ 7 ngày
            At(g, BaPhe.NPC_DHH); StringAssert.Contains("hãy đợi", g.BpLeaveWhy());
            c.Mats[BaPhe.K_JOIN] -= 7; Assert.IsNull(g.BpLeaveWhy()); Assert.IsTrue(g.BpLeave()); Assert.AreEqual(0, g.BpCamp);
            Assert.AreEqual(BaPhe.CAP, g.BpPoints(0), 1e-9, "danh vọng cũ giữ nguyên");
            Assert.AreEqual(BaPhe.SAY_NO_CAMP, g.UseGoodsWhy(BaPhe.TIN_VAT));
            // Lưu, nạp giữ nguyên (mọi số ở c.Mats)
            At(g, BaPhe.NPC_LKT); Assert.IsTrue(g.BpJoin(2));
            var c2 = SaveFile.Parse(SaveFile.Serialize(c), c.Epoch); Assert.AreEqual(3, c2.Mats[BaPhe.K_CAMP], 1e-9); Assert.AreEqual(BaPhe.CAP, c2.Mats[BaPhe.Key(0)], 1e-9);
        }

        [Test]
        public void TiemDanhVongVaThuongMoc()
        {
            var g = Hero(); var c = g.C; At(g, BaPhe.NPC_CKXB); Assert.IsTrue(g.BpJoin(1));
            int ln = Array.FindIndex(BaPhe.Wares(1), w => w.Id == BaPhe.LINH_NGOC), pp = Array.FindIndex(BaPhe.Wares(1), w => w.Id == BaPhe.PHOI_PHUONG),
                lk = Array.FindIndex(BaPhe.Wares(1), w => w.Id == BaPhe.LUU_LI_KIM), ng = Array.FindIndex(BaPhe.Wares(1), w => w.Mount != null);
            StringAssert.Contains("Bộc lộ tài năng", g.BpBuyWhy(1, ln));
            c.Mats[BaPhe.Key(1)] = 2000; StringAssert.Contains("Huân chương", g.BpBuyWhy(1, ln));
            Give(g, VanSuc.HUAN_CHUONG, 600); Assert.IsTrue(g.BpBuy(1, ln, 10), g.BpBuyWhy(1, ln, 10)); Assert.IsTrue(g.BpBuy(1, ln, 10));
            Assert.AreEqual(20, g.GoodsHave(BaPhe.LINH_NGOC, false), 1e-9); Assert.AreEqual(200, Have(g, VanSuc.HUAN_CHUONG), 1e-9);
            // Phối phương, Lưu Li Kim, thú cưỡi cần Cựu phụ thịnh danh (40.000); tiệm khác không đổi được dù đứng gần NPC khác
            StringAssert.Contains("Cựu phụ thịnh danh", g.BpBuyWhy(1, pp));
            c.Mats[BaPhe.Key(1)] = 40000; Give(g, VanSuc.HAO_HIEP, 300);
            Assert.IsTrue(g.BpBuy(1, pp), g.BpBuyWhy(1, pp)); Assert.AreEqual(1, g.GoodsHave(BaPhe.PHOI_PHUONG, true), 1e-9, "phối phương khóa");
            Assert.AreEqual(100, Have(g, VanSuc.HUAN_CHUONG), 1e-9); Assert.AreEqual(200, Have(g, VanSuc.HAO_HIEP), 1e-9);
            // Lưu Li Kim theo VNG: 200 Lôi Viêm Thạch, 20 Linh Ngọc, 15 Thái Nhất Lệnh, không cần Tiên Âm Thạch (chủ dự án chốt 27/12/2026)
            Assert.AreEqual(3, BaPhe.Wares(1)[lk].Cost.Length); Assert.IsFalse(Array.Exists(BaPhe.Wares(1)[lk].Cost, x => x.Id == "tien_am_thach"));
            Give(g, BaPhe.LOI_VIEM, 200); Give(g, TrangBiBo.THAI_NHAT, 15);
            Assert.IsTrue(g.BpBuy(1, lk), g.BpBuyWhy(1, lk)); Assert.AreEqual(1, g.GoodsHave(BaPhe.LUU_LI_KIM, false), 1e-9);
            Assert.AreEqual(0, Have(g, BaPhe.LOI_VIEM), 1e-9); Assert.AreEqual(0, Have(g, BaPhe.LINH_NGOC), 1e-9, "20 Linh Ngọc");
            Assert.IsTrue(g.BpBuy(1, ng), g.BpBuyWhy(1, ng)); Assert.IsTrue(g.HasMount("ma108")); StringAssert.Contains("Đã có", g.BpBuyWhy(1, ng));
            At(g, BaPhe.NPC_DHH); StringAssert.Contains("Cát Khâm Xích Ba", g.BpBuyWhy(1, ln), "mua ở NPC của thế lực đó");
            StringAssert.Contains("Bộc lộ tài năng", g.BpBuyWhy(0, 0), "tiệm Đại Lý xét danh vọng Đại Lý");
            // Thưởng mốc: mỗi mốc một lần, mốc 40.000 có 10 Linh Thiết khóa
            At(g, BaPhe.NPC_CKXB); double hh = Have(g, VanSuc.HAO_HIEP);
            for (int i = 0; i < 4; i++) Assert.IsTrue(g.BpAward(i), g.BpAwardWhy(i));
            StringAssert.Contains("80.000", g.BpAwardWhy(4).Replace("80000", "80.000"));
            Assert.AreEqual(10, g.GoodsHave(BaPhe.LINH_THIET, true), 1e-9); Assert.AreEqual(hh + 30, Have(g, VanSuc.HAO_HIEP), 1e-9, "10 + 20 Hào Hiệp Lệnh");
            Assert.IsTrue(g.BpAwarded(3)); StringAssert.Contains("Đã nhận", g.BpAwardWhy(3));
        }

        [Test]
        public void ChuoiNhiemVu313Den317()
        {
            var g = Hero(6, 99); var c = g.C;
            At(g, VanSuc.GUIDE_NPC); StringAssert.Contains("trùng sinh 7", g.BpTakeWhy(BaPhe.R_BHS));
            c.Rebirth = 7; c.Lvl = 90; Assert.IsNull(g.BpTakeWhy(BaPhe.R_BHS));
            Assert.IsTrue(g.BpTake(BaPhe.R_BHS)); Assert.AreEqual(313, g.BpHeld);
            StringAssert.Contains("Tán Phổ Kham Bố", g.BpClaimWhy(BaPhe.R_BHS));
            At(g, BaPhe.NPC_TPKB); double xp = c.Xp, lv = c.Lvl; Assert.IsTrue(g.BpClaim(BaPhe.R_TPKB)); Assert.IsTrue(c.Lvl > lv || c.Xp > xp); Assert.AreEqual(313, g.BpDone);
            // 314: đếm Bộ tộc phản loạn qua KillMob ở Quỳnh Kết
            Assert.IsTrue(g.BpTake(BaPhe.R_TPKB)); Assert.IsFalse(g.BpMet());
            g.Enter("jx6100"); Step(g, 2); c.Mats[BaPhe.K_N] = 99;
            var mob = g.Mobs.Where(m => m.Def?.Id == BaPhe.MOB_PHAN_LOAN && m.Hp > 0).OrderBy(m => Math.Abs(m.X - g.Player.X) + Math.Abs(m.Y - g.Player.Y)).First();
            var p = g.Player; p.X = p.Px = mob.X + 1; p.Y = p.Py = mob.Y; p.Path.Clear(); mob.Hp = 1; g.Attack(mob.Id);
            for (int i = 0; i < 400 && mob.Hp > 0; i++) Step(g);
            Assert.AreEqual(100, g.BpN, 1e-9); Assert.IsTrue(g.BpMet());
            At(g, BaPhe.NPC_TPKB); Assert.IsTrue(g.BpClaim(BaPhe.R_TPKB), g.BpClaimWhy(BaPhe.R_TPKB));
            // 315: trả ở Lý Đức Dực, thu 10 Bích Ngọc Linh Lung
            Assert.IsTrue(g.BpTake(BaPhe.R_TPKB)); StringAssert.Contains("0/10", g.BpProgress());
            Give(g, BaPhe.BICH_NGOC, 10, true); StringAssert.Contains("Lý Đức Dực", g.BpClaimWhy(BaPhe.R_TPKB));
            At(g, BaPhe.NPC_LDD); Assert.IsTrue(g.BpClaim(BaPhe.R_LDD)); Assert.AreEqual(0, Have(g, BaPhe.BICH_NGOC), 1e-9);
            // 316: không có nguồn Tiên Ngọc Linh Hoàn trong game, bỏ qua bằng 4 Thiên Môn Kim Lệnh ở Lý Nguyên Trân
            Assert.IsTrue(g.BpTake(BaPhe.R_LDD)); At(g, BaPhe.NPC_LNT); StringAssert.Contains("4 Thiên Môn Kim Lệnh", g.BpSkipWhy());
            c.Mats[TrangBiBo.KIM] = 4; Assert.IsTrue(g.BpSkip(), g.BpSkipWhy()); Assert.AreEqual(0, Have(g, TrangBiBo.KIM), 1e-9); Assert.AreEqual(316, g.BpDone);
            // 317: Lý Nguyên Trân giao, trả ở Tán Phổ Kham Bố
            Assert.IsTrue(g.BpTake(BaPhe.R_LNT)); At(g, BaPhe.NPC_TPKB); Assert.IsTrue(g.BpClaim(BaPhe.R_TPKB)); Assert.IsTrue(g.BpFinished);
            Assert.AreEqual(0, g.BpNext); StringAssert.Contains("Đã xong", g.BpTakeWhy(BaPhe.R_BHS));
        }

        [Test]
        public void BichNgocRoiTuNhanKiemDiepMong()
        {
            // Đang làm bước 315: hạ Nhân Kiếm Diệp Mộng ở ải 3 Vạn Kiếm Trũng rơi Bích Ngọc Linh Lung 50% (RNG riêng); không làm bước thì không rơi
            int got = 0;
            for (int run = 0; run < 6 && got == 0; run++)
            {
                foreach (bool held in new[] { false, true })
                {
                    var g = Vkt(run); if (held) g.C.Mats[BaPhe.K_HELD] = 315;
                    g.Dungeon.Stage = 3; var v = OpenStage(g);
                    foreach (var key in VanKiemTrung.DIEP)
                    {
                        var m = g.Mobs.Find(x => x.Id == v.BossId && x.Hp > 0); Assert.IsNotNull(m, key);
                        if (key == VanKiemTrung.M_NHAN) Assert.AreEqual(BaPhe.MOB_DIEP_MONG, m.Def.Id);
                        // Hạ bằng đòn của người chơi để đi qua Game.KillMob (đặt Hp = 0 thẳng thì không tính)
                        var p = g.Player; p.X = p.Px = m.X + 1; p.Y = p.Py = m.Y; p.Path.Clear(); m.Hp = 1; g.Attack(m.Id);
                        for (int i = 0; i < 400 && m.Hp > 0; i++) Step(g);
                        Assert.LessOrEqual(m.Hp, 0, key); g.Stop(); Step(g, (int)Math.Ceiling(VanKiemTrung.DIEP_GAP / DT) + 2);
                    }
                    double n = Have(g, BaPhe.BICH_NGOC);
                    if (!held) Assert.AreEqual(0, n, 1e-9, "không làm bước 315 thì không rơi");
                    else { Assert.LessOrEqual(n, 1); got += (int)n; }
                }
            }
            Assert.Greater(got, 0, "50% mỗi lần hạ");
        }
        /// <summary>
        /// Nhân vật trùng sinh 7 cấp 90 vào Vạn Kiếm Trũng thường với đội 4 người. reform lần thay một đồng đội: RNG phụ như BpRng lấy hạt theo số
        /// hiệu đối tượng lúc dùng lần đầu, nên vòng thử lại của test rơi đồ phải có số hiệu khác nhau mới ra kết quả khác nhau
        /// </summary>
        static Game Vkt(int reform = 0)
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 3);
            Assert.IsTrue(g.TestBoost("vodang")); c.Lvl = 90; c.Rebirth = 7; c.Stat.Time = 3600 * 1000; g.Refresh();
            g.Enter(VanKiemTrungGen.TOWN, new Pt(VanKiemTrungGen.HTQ[0] + 1, VanKiemTrungGen.HTQ[1])); g.FormParty(4, VanKiemTrung.ROLE);
            for (int i = 0; i < reform && g.Allies.Count > 0; i++) { g.KickAlly(g.Allies[g.Allies.Count - 1].Id); g.FormParty(4, VanKiemTrung.ROLE); }
            g.Tick(DT); g.Events.Clear();
            Assert.IsTrue(g.EnterVkt(VanKiemTrung.NORMAL), g.VktWhy(VanKiemTrung.NORMAL)); g.Events.Clear(); return g;
        }
        static VktState OpenStage(Game g)
        {
            var v = g.Dungeon.Vkt; var gd = g.Mobs.Find(m => m.Id == v.GuideId && m.Hp > 0);
            var p = g.Player; p.X = p.Px = gd.X + 0.8; p.Y = p.Py = gd.Y; p.Path.Clear();
            Assert.IsTrue(g.VktOpen(), g.VktOpenWhy()); v.T = VanKiemTrung.SEAL_T[g.Dungeon.Stage]; Step(g); return v;
        }

        [Test]
        public void GhepHaoHiepVaDuongThanh()
        {
            var g = Hero(7, 99); var c = g.C;
            StringAssert.Contains("Phối Phương", g.HhCraftWhy(0));
            Give(g, BaPhe.PHOI_PHUONG, 1, true); StringAssert.Contains("Lưu Li Kim", g.HhCraftWhy(0));
            Give(g, BaPhe.LUU_LI_KIM, 10); Give(g, BaPhe.LINH_THIET, 20); Give(g, VanSuc.HAO_HIEP, 200);
            c.Money = TrangBiBo.Money(99); StringAssert.Contains("Vàng không đủ", g.HhCraftWhy(1));
            c.Money = TrangBiBo.Money(100); Assert.IsNull(g.HhCraftWhy(1));
            var it = g.HhCraft(1); Assert.IsNotNull(it); Assert.AreEqual("102_31127", it.T); Assert.IsTrue(it.Bind); Assert.IsTrue(c.Bag.Contains(it));
            Assert.AreEqual(0, c.Money, 1e-6);
            foreach (var id in new[] { BaPhe.PHOI_PHUONG, BaPhe.LUU_LI_KIM, BaPhe.LINH_THIET, VanSuc.HAO_HIEP }) Assert.AreEqual(0, Have(g, id), 1e-9, id);
            // Dòng hiện: Sinh lực (nhóm 99, cấp dòng 3/5/7/9) và tăng sát thương bạo kích (nhóm 100); dòng ẩn rút đủ ba nhóm 113–115
            Assert.AreEqual(2, it.Affix.Count); CollectionAssert.Contains(new[] { 3, 5, 7, 9 }, (int)it.Affix[0].L);
            Assert.AreEqual(Math.Round((30000 + ((it.Affix[0].L ?? 1) - 1) * 5000) / 10.0), it.Affix[0].V, 1e-6, "sinh lực theo cấp dòng");
            Assert.AreEqual(3, it.Hide.Count);
            // Đeo từ trùng sinh 8 cấp 90; bảng kinh nghiệm 12 "Không kinh nghiệm": dừng ở cấp 1, chỉ dòng ẩn đầu mở
            Assert.AreEqual(KimXa.LvlWhy(890), Chars.EquipWhy(c, it)); c.Rebirth = 8; c.Lvl = 90; Assert.IsNull(Chars.EquipWhy(c, it));
            g.Equip(it); Assert.AreSame(it, c.Equip["ring"] == it ? c.Equip["ring"] : c.Equip["pendant"]);
            var kp = KimXa.Piece(it.T); Assert.AreEqual(1, KimXa.MaxLv(kp)); Assert.IsTrue(KimXa.Unlocked(it, 0)); Assert.IsFalse(KimXa.Unlocked(it, 1));
            Assert.AreEqual(0, KimXa.ItemFoodExp(it), "không làm thức ăn được");
            // Kim Xà giữ nguyên số cấp dưỡng thành
            foreach (var p in KimXa.PIECES) Assert.AreEqual(KimXa.EXP[p.Exp].LvUp.Length, KimXa.MaxLv(p), p.Id);
            // Bộ đôi ghép ra cả Giới
            Give(g, BaPhe.PHOI_PHUONG, 1); Give(g, BaPhe.LUU_LI_KIM, 10); Give(g, BaPhe.LINH_THIET, 20); Give(g, VanSuc.HAO_HIEP, 200); c.Money = TrangBiBo.Money(100);
            Assert.AreEqual("102_31126", g.HhCraft(0).T);
        }
    }
}
