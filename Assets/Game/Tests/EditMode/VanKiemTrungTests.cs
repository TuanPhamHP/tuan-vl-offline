// Vạn Kiếm Trũng (Data/VanKiemTrung.cs, Sim/Game.VanKiemTrung.cs; research/van-kiem-trung/vkt_rules.md; docs/thiet-ke/van-kiem-trung.md)
using System;
using System.Collections.Generic;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Save;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class VanKiemTrungTests
    {
        // Thế giới JX2 như game thật: Phượng Tường jx500, map 6020
        bool jx2Was;
        [SetUp] public void Jx2() { jx2Was = World.JX2_ONLY; World.JX2_ONLY = true; }
        [TearDown] public void Restore() => World.JX2_ONLY = jx2Was;

        const double DT = 0.05;
        /// <summary>Chạy n nhịp; giữ người chơi, đồng đội đầy máu để kịch bản ải không bị gục làm lệch</summary>
        static void Step(Game g, int n = 1)
        {
            for (int i = 0; i < n; i++)
            {
                g.Tick(DT); g.Events.Clear();
                if (!g.Dead) g.Player.Hp = g.Player.St.HpMax;
                foreach (var a in g.Allies) if (a.Hp > 0) a.Hp = a.St.HpMax;
            }
        }
        static int Ticks(double s) => (int)Math.Ceiling(s / DT) + 2;

        /// <summary>Nhân vật Võ Đang cấp lvl đứng cạnh Hắc Tổng Quản ở Phượng Tường; allies: số đồng đội bot khác phái</summary>
        static Game AtHtq(double lvl = 80, int allies = 4)
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 3);
            Assert.IsTrue(g.TestBoost("vodang")); c.Lvl = lvl; c.Stat.Time = 3600 * 1000; g.Refresh();
            g.Enter(VanKiemTrungGen.TOWN, new Pt(VanKiemTrungGen.HTQ[0] + 1, VanKiemTrungGen.HTQ[1]));
            if (allies > 0) g.FormParty(allies, VanKiemTrung.ROLE);
            g.Tick(DT); g.Events.Clear(); return g;
        }
        static Game Entered(int mode = VanKiemTrung.NORMAL)
        {
            var g = AtHtq(); if (mode == VanKiemTrung.THIEN_KIEU) g.C.Mats[ThuongHai.TKL] = VanKiemTrungCards.ENTER_TKL;
            Assert.IsTrue(g.EnterVkt(mode), g.VktWhy(mode)); g.Events.Clear(); return g;
        }
        static Actor Mob(Game g, double id) => g.Mobs.Find(m => m.Id == id && m.Hp > 0);
        static void Near(Game g, Actor m) { var p = g.Player; p.X = p.Px = m.X + 0.8; p.Y = p.Py = m.Y; p.Path.Clear(); }
        static void Die(Game g) { g.Player.Hp = 0; g.Player.State = "dead"; g.Player.StateT = 0; }
        /// <summary>Mở ải đang chuẩn bị (đứng cạnh Giang Biệt Hạc) và bỏ qua giây phá phong ấn</summary>
        static VktState Open(Game g)
        {
            var v = g.Dungeon.Vkt; Near(g, Mob(g, v.GuideId)); Assert.IsNull(g.VktOpenWhy()); Assert.IsTrue(g.VktOpen());
            Assert.AreEqual("fight", v.Phase); v.T = VanKiemTrung.SEAL_T[g.Dungeon.Stage]; Step(g); Assert.IsTrue(v.Sealed || g.Dungeon.Stage == 4);
            return v;
        }
        /// <summary>Hạ mọi quái giết được của ải (không đụng vật, rương, quái không giết được)</summary>
        static void KillAll(Game g)
        {
            foreach (var m in g.Mobs) if (m.Hp > 0 && !g.IsProp(m)) m.Hp = 0;
        }

        [Test]
        public void HacTongQuanOPhuongTuong()
        {
            var n = World.Npc(VanKiemTrung.NPC_ID); Assert.IsNotNull(n);
            Assert.AreEqual(VanKiemTrungGen.TOWN, n.Map); Assert.AreEqual(VanKiemTrung.ROLE, n.Role); Assert.AreEqual("Hắc Tổng Quản", n.Name);
            Assert.AreEqual(VanKiemTrungGen.HTQ[0], n.X, 1e-9); Assert.AreEqual(VanKiemTrungGen.HTQ[1], n.Y, 1e-9);
            Assert.AreEqual(19, VanKiemTrungGen.MOBS.Count);
            foreach (var t in VanKiemTrungGen.MOBS.Values) Assert.IsNotNull(t.Model, t.Row.ToString());
        }

        [Test]
        public void DieuKienVao()
        {
            var g = AtHtq(80, 0);
            StringAssert.Contains("5 người", g.VktWhy(VanKiemTrung.NORMAL));
            g.FormParty(4, VanKiemTrung.ROLE);
            Assert.AreEqual(5, g.Allies.Count + 1); Assert.GreaterOrEqual(g.VktRoutes(), 5, "năm lưu phái");
            foreach (var a in g.Allies) Assert.GreaterOrEqual(a.Lvl, VanKiemTrungCards.ENTER_LVL, "đồng đội bot từ cấp 70");
            Assert.AreEqual(80, g.TinhLucNow); Assert.IsNull(g.VktWhy(VanKiemTrung.NORMAL));
            StringAssert.Contains("Thiên Kiêu Lệnh", g.VktWhy(VanKiemTrung.THIEN_KIEU));
            g.C.Mats[ThuongHai.TKL] = 3; Assert.IsNull(g.VktWhy(VanKiemTrung.THIEN_KIEU));
            // Đứng xa, thiếu tinh lực, người chơi hay đồng đội dưới cấp 70
            g.Player.X = g.Player.Px = VanKiemTrungGen.HTQ[0] + 20; StringAssert.Contains("Hắc Tổng Quản", g.VktWhy(VanKiemTrung.NORMAL));
            g.Player.X = g.Player.Px = VanKiemTrungGen.HTQ[0] + 1;
            Assert.IsTrue(g.TinhLucUse(70)); StringAssert.Contains("Tinh Lực", g.VktWhy(VanKiemTrung.NORMAL)); Assert.IsNull(g.VktWhy(VanKiemTrung.THIEN_KIEU));
            g.Allies[0].Lvl = 60; StringAssert.Contains("cấp 70", g.VktWhy(VanKiemTrung.THIEN_KIEU));
        }

        [Test]
        public void VaoPhoBanTraVe()
        {
            var g = Entered();
            Assert.IsTrue(g.InVkt); Assert.AreEqual(VanKiemTrungGen.MAP, g.Map.Def.Id); Assert.AreEqual(1, g.Dungeon.Stage);
            Assert.AreEqual(80 - VanKiemTrungCards.ENTER_ENERGY, g.TinhLucNow, "bản Thường tốn 15 tinh lực của người chơi");
            Assert.AreEqual(4, g.Allies.Count, "cả đội vào");
            var v = g.Dungeon.Vkt; Assert.AreEqual("prep", v.Phase); Assert.AreEqual(5, v.Routes);
            var gbh = Mob(g, v.GuideId); Assert.AreEqual("Giang Biệt Hạc", gbh.Name); Assert.IsTrue(g.IsProp(gbh), "NPC phe ta là vật");
            Assert.IsNotNull(Mob(g, v.TranLinhId)); Assert.IsNotNull(Mob(g, v.NddId)); Assert.IsNotNull(Mob(g, v.NnhId));
            Assert.AreEqual(gbh.X, g.DungeonGoal().X, 1e-9, "auto tới Giang Biệt Hạc");
            // Thiên Kiêu: đội trưởng trả 3 Thiên Kiêu Lệnh, không tốn tinh lực
            var g2 = Entered(VanKiemTrung.THIEN_KIEU);
            Assert.AreEqual(0, g2.TklHave()); Assert.AreEqual(80, g2.TinhLucNow);
            // Lưu trong phó bản: lần sau đứng ở Phượng Tường
            var c3 = SaveFile.Parse(SaveFile.Serialize(g.C), g.C.Epoch); var g3 = new Game(c3, 4);
            Assert.AreEqual(VanKiemTrungGen.TOWN, g3.Map.Def.Id);
        }

        [Test]
        public void ChuanBiQuaGioHayHetGioPhoBanThiVeThanh()
        {
            var g = Entered(); g.Dungeon.Vkt.PhaseLeft = 0.08; Step(g, 3);
            Assert.IsNull(g.Dungeon); Assert.AreEqual(VanKiemTrungGen.TOWN, g.Map.Def.Id);
            g = Entered(); Open(g); g.Dungeon.Vkt.MissionLeft = 0.08; Step(g, 3);
            Assert.IsNull(g.Dungeon, "hết 150 phút");
        }

        [Test]
        public void Ai1BaDotQuaiRoiBossPhanThan()
        {
            var g = Entered(); var v = Open(g);
            int[] n = { 6, 12, 20 };
            for (int w = 0; w < 3; w++)
            {
                Assert.AreEqual(w, v.Wave); Assert.AreEqual(n[w], v.WaveIds.Count, "đợt " + (w + 1));
                KillAll(g); Step(g, Ticks(VanKiemTrung.WAVE_GAP));
            }
            var boss = Mob(g, v.BossId); Assert.IsNotNull(boss, "boss ra 5 giây sau đợt 3");
            Assert.AreEqual(VanKiemTrung.N_THONGLINH, boss.Name); Assert.AreEqual(VanKiemTrungGen.MOBS[VanKiemTrung.M_THONGLINH].Hp, boss.St.HpMax, "máu như server");
            boss.Hp = boss.St.HpMax * 0.7; Step(g);
            Assert.AreEqual(1, v.Mark); Assert.AreEqual(1, v.AddLife.Count, "một phân thân");
            var clone = Mob(g, new List<double>(v.AddLife.Keys)[0]); Assert.AreEqual(VanKiemTrung.N_PHANTHAN, clone.Name);
            Assert.AreEqual(0.7, clone.Hp / clone.St.HpMax, 0.02, "máu theo phần trăm của boss");
            Assert.AreEqual(VanKiemTrung.CLONE_LIFE, v.AddLife[clone.Id], 0.06); v.AddLife[clone.Id] = 0.04; Step(g); Assert.IsNull(Mob(g, clone.Id), "phân thân hết 30 giây thì biến mất");
            double xp = g.C.Xp, lv = g.C.Lvl; boss.Hp = 0; Step(g, 2);
            Assert.AreEqual(2, g.Dungeon.Stage); Assert.AreEqual("prep", v.Phase);
            Assert.IsTrue(g.C.Lvl > lv || g.C.Xp > xp, "thưởng kinh nghiệm");
            Assert.AreEqual(1 + VanKiemTrungCards.YIN_PER_STAGE, v.Chests.Count, "1 Rương Đồng, 4 Rương Bạc");
        }

        [Test]
        public void RuongQuaAi()
        {
            var g = Entered(); var v = Open(g); var d = g.Dungeon;
            v.Wave = 2; v.WaveIds.Clear(); KillAll(g); Step(g, Ticks(VanKiemTrung.WAVE_GAP));
            Mob(g, v.BossId).Hp = 0; Step(g, 2); Assert.AreEqual(2, d.Stage);
            var tong = v.Chests.ConvertAll(id => Mob(g, id)).Find(m => m.Name == "Rương Đồng"); Near(g, tong);
            Assert.IsNotNull(g.VktNearChest()); Assert.IsNull(g.VktChestWhy(tong.Id));
            Assert.IsTrue(g.VktChest(tong.Id)); Assert.AreEqual(4, v.Chests.Count); Assert.IsNull(Mob(g, tong.Id));
            var yin = Mob(g, v.Chests[0]); Assert.AreEqual("Rương Bạc", yin.Name); Near(g, yin);
            StringAssert.Contains("không đủ", g.VktChestWhy(yin.Id));
            g.C.Mats[ThuongHai.TKL] = 2; Assert.IsTrue(g.VktChest(yin.Id)); Assert.AreEqual(1, g.TklHave(), "Rương Bạc 1 Thiên Kiêu Lệnh");
            // Mở ải kế thì rương còn lại biến mất
            Open(g); Assert.AreEqual(0, v.Chests.Count);
            Assert.IsFalse(g.Mobs.Exists(m => m.Hp > 0 && m.Name == "Rương Bạc"));
        }

        [Test]
        public void Ai2BanLongTruGoiHoaDiem()
        {
            var g = Entered(); g.Dungeon.Stage = 2; var v = Open(g);
            Assert.AreEqual(8, v.WaveIds.Count, "đợt đầu 8 Thạch Nhân");
            v.Wave = 2; KillAll(g); Step(g, Ticks(VanKiemTrung.WAVE_GAP));
            var boss = Mob(g, v.BossId); Assert.AreEqual("Cơ Quan Bàn Long Trụ", boss.Name);
            double bx = boss.X; Step(g, 40); Assert.AreEqual(bx, boss.X, 1e-9, "trụ đứng yên");
            boss.Hp = boss.St.HpMax * 0.45; Step(g);
            Assert.AreEqual(2, v.Mark, "qua hai mốc máu cùng lúc");
            Assert.AreEqual(2 * VanKiemTrung.HOADIEM_N, g.Mobs.FindAll(m => m.Hp > 0 && m.Name == VanKiemTrung.N_HOADIEM_ADD).Count);
            KillAll(g); Step(g, 2); Assert.AreEqual(3, g.Dungeon.Stage);
        }

        [Test]
        public void Ai3BaKiemRoiBoBaTuVong()
        {
            var g = Entered(); g.Dungeon.Stage = 3; var v = Open(g);
            foreach (var key in VanKiemTrung.DIEP)
            {
                var m = Mob(g, v.BossId); Assert.IsNotNull(m, key); Assert.AreEqual(key, m.Name);
                m.Hp = 0; Step(g, Ticks(VanKiemTrung.DIEP_GAP));
            }
            Step(g, Ticks(VanKiemTrung.TRIO_GAP - VanKiemTrung.DIEP_GAP));
            Assert.AreEqual(3, v.Trio.Count, "bộ ba cùng ra"); Assert.AreEqual(3, v.Kills);
            var trio = v.Trio.ConvertAll(id => Mob(g, id));
            var phong = trio.Find(m => m.Name == VanKiemTrung.M_THIEN); var bang = trio.Find(m => m.Name == VanKiemTrung.M_DIA);
            bang.Hp = bang.St.HpMax * 0.5; phong.Hp = phong.St.HpMax * 0.05; Step(g);
            Assert.IsTrue(v.TuVong.Contains(phong.Id)); Assert.AreEqual(bang.St.HpMax, bang.Hp, 1e-6, "Tử Vong hồi đầy người khác");
            Assert.IsTrue(bang.Buffs.Exists(b => b.Id == "vkt_tuvong_phong"), "Diệp Phong Tử Vong tăng tốc");
            foreach (var m in trio) m.Hp = 0;
            Step(g, 2); Assert.AreEqual(4, g.Dungeon.Stage); Assert.AreEqual("prep", v.Phase);
        }

        [Test]
        public void Ai4MaKiemNoKimRuongLatBai()
        {
            var g = Entered(); g.Dungeon.Stage = 4; var v = Open(g);
            v.T = VanKiemTrung.ST4_KIEMMA; Step(g); Assert.AreEqual(0, v.GuideId, "Giang Biệt Hạc phản bội");
            v.T = VanKiemTrung.ST4_FIGHT; Step(g);
            var mkn = Mob(g, v.BossId); Assert.AreEqual("Ma Kiếm Nô", mkn.Name); Assert.IsTrue(v.Unkill.Contains(v.KiemMaId));
            mkn.Hp = mkn.St.HpMax * 0.7; Step(g);
            Assert.AreEqual(VanKiemTrung.KIEMHON_N[0] + 1, v.Unkill.Count, "4 Kiếm Hồn cộng Kiếm Ma");
            var km = Mob(g, v.KiemMaId); km.Hp = km.St.HpMax * 0.5; Step(g); Assert.AreEqual(km.St.HpMax, km.Hp, "Kiếm Ma không giết được");
            Assert.IsTrue(g.IsProp(km), "auto không nhắm quái không giết được");
            mkn.Hp = 0; Step(g, 2); Assert.AreEqual(0, v.Unkill.Count); double left = v.PhaseLeft;
            Step(g, 20); Assert.AreEqual(left, v.PhaseLeft, 1e-9, "thoại kết không làm hết giờ");
            Step(g, Ticks(VanKiemTrung.END_TALK));
            Assert.AreEqual("end", v.Phase); var kim = Mob(g, v.KimId); Assert.IsNotNull(kim);
            StringAssert.Contains("Bảo Rương", g.VktLeaveWhy());
            Near(g, kim); Assert.IsTrue(g.VktChest(kim.Id)); Assert.IsTrue(v.KimOpened); Assert.IsNull(g.VktNearChest());
            // Một lá miễn phí, lá trả phí 1 Thiên Kiêu Lệnh mỗi lá, tối đa 8
            Assert.IsTrue(g.VktFlip(false)); Assert.AreEqual(0, v.FreeLeft); Assert.IsNotNull(g.VktFlipWhy(false));
            StringAssert.Contains("không đủ", g.VktFlipWhy(true));
            g.C.Mats[ThuongHai.TKL] = 10;
            for (int i = 0; i < VanKiemTrungCards.CARDS; i++) Assert.IsTrue(g.VktFlip(true), g.VktFlipWhy(true));
            Assert.AreEqual(8, v.PaidUsed); StringAssert.Contains("8 lá", g.VktFlipWhy(true));
            // Rời ải ở Nhậm Doanh Doanh
            StringAssert.Contains("Nhậm Doanh Doanh", g.VktLeaveWhy());
            Near(g, Mob(g, v.ExitId)); Assert.IsTrue(g.VktLeave()); Assert.IsNull(g.Dungeon); Assert.AreEqual(VanKiemTrungGen.TOWN, g.Map.Def.Id);
        }

        [Test]
        public void LaMienPhiRaCoLinhThach()
        {
            // Nhóm đại tệ của bảng gốc: 45% lá miễn phí ra Cổ Linh Thạch khóa thay món tạp vật, trần 30 viên mỗi ngày
            var g = Entered(); var c = g.C; g.Dungeon.Stage = 4; var v = g.Dungeon.Vkt; v.Phase = "end"; v.KimOpened = true;
            string k = Shops.MatKey(TrangBiBo.CO_LINH, true); int cl = 0, other = 0;
            for (int i = 0; i < 60; i++)
            {
                v.FreeLeft = 1; c.Bag.Clear(); double before = Math.Max(0, c.Mats[k]);
                Assert.IsTrue(g.VktFlip(false), g.VktFlipWhy(false));
                if (c.Mats[k] > before) cl++; else other++;
            }
            Assert.AreEqual(TrangBiBo.CL_DAY_MAX, c.Mats[k], 1e-9, "đủ 30 viên trong ngày");
            Assert.Greater(cl, 0); Assert.Greater(other, 0, "đủ trần thì lá ra món tạp vật");
        }

        [Test]
        public void NhiemVuNgayTuan()
        {
            var g = AtHtq(); var c = g.C;
            Assert.IsNotNull(g.VktTaskClaimWhy(0), "chưa nhận");
            for (int i = 0; i < VanKiemTrungCards.TASKS.Length; i++) Assert.IsTrue(g.VktTaskTake(i), g.VktTaskWhy(i));
            StringAssert.Contains("Đang làm", g.VktTaskWhy(0));
            // Đếm như server: hạ Ma Kiếm Nô cho hai nhiệm vụ thông quan, lá trả phí cho hai nhiệm vụ lật bài
            Assert.IsTrue(g.EnterVkt(VanKiemTrung.NORMAL)); g.Dungeon.Stage = 4; var v = Open(g);
            v.T = VanKiemTrung.ST4_FIGHT; Step(g); Mob(g, v.BossId).Hp = 0; Step(g, 2);
            Assert.AreEqual(1, g.VktTaskN(0)); Assert.AreEqual(1, g.VktTaskN(2)); Assert.AreEqual(0, g.VktTaskN(1)); Assert.AreEqual(1, g.VktTaskN(4), "nhiệm vụ Cổ Linh Ngọc đếm lần thông quan");
            v.EndWait = 0.04; Step(g, 2); Near(g, Mob(g, v.KimId)); g.VktChest(v.KimId);
            c.Mats[ThuongHai.TKL] = 2; Assert.IsTrue(g.VktFlip(true)); Assert.IsTrue(g.VktFlip(false));
            Assert.AreEqual(1, g.VktTaskN(1), "lá miễn phí không đếm"); Assert.AreEqual(1, g.VktTaskN(3));
            Near(g, Mob(g, v.ExitId)); Assert.IsTrue(g.VktLeave());
            // Trả ở Hắc Tổng Quản: nhiệm vụ ngày xong ngay, nhiệm vụ tuần chưa đủ 7 và 15 lần
            g.Player.X = g.Player.Px = VanKiemTrungGen.HTQ[0] + 1; g.Player.Y = g.Player.Py = VanKiemTrungGen.HTQ[1];
            double hc = c.Mats[VanSuc.HUAN_CHUONG], money = c.Money;
            Assert.IsTrue(g.VktTaskClaim(0)); Assert.IsTrue(g.VktTaskClaim(1));
            Assert.AreEqual(Math.Max(0, hc) + 5, c.Mats[VanSuc.HUAN_CHUONG], 1e-9, "2 + 3 Huân chương anh hùng");
            Assert.AreEqual(money + TrangBiBo.Money(30), c.Money, 1e-6, "30 vàng");
            StringAssert.Contains("1/7", g.VktTaskClaimWhy(2)); StringAssert.Contains("1/15", g.VktTaskClaimWhy(3)); StringAssert.Contains("1/4", g.VktTaskClaimWhy(4));
            // [Đ] gtask 84 (Thông Thiên Huyễn Cảnh 4 lần mỗi tuần) đếm lần thông quan Vạn Kiếm Trũng: đủ 4 lần thì trả được 2 Cổ Linh Ngọc không khóa
            Assert.IsTrue(VanKiemTrungCards.TaskWeekly(4)); Assert.IsFalse(VanKiemTrungCards.TaskFlip(4)); Assert.AreEqual(2, VanKiemTrungCards.TASKS[4].Ngoc);
            c.Mats["vkt_nv4_n"] = 4; double hc4 = c.Mats[VanSuc.HUAN_CHUONG];
            Assert.IsTrue(g.VktTaskClaim(4)); Assert.AreEqual(2, g.GoodsHave(ThoiTrang.CO_LINH_NGOC, false)); Assert.AreEqual(hc4, c.Mats[VanSuc.HUAN_CHUONG], 1e-9, "không có Huân chương");
            StringAssert.Contains("Tuần này", g.VktTaskWhy(4));
            StringAssert.Contains("Hôm nay", g.VktTaskWhy(0));
            // Ngày mới nhận lại được; nhiệm vụ đang giữ qua ngày vẫn giữ tiến độ
            c.Epoch += 86400e3; Assert.IsNull(g.VktTaskWhy(0)); Assert.AreEqual(1, g.VktTaskN(2));
            c.Lvl = 69; StringAssert.Contains("Cấp 70", g.VktTaskWhy(0));
        }

        [Test]
        public void GucVeMatThatQuayLaiTonLenh()
        {
            var g = Entered(); var v = Open(g);
            Die(g); g.Tick(DT); g.Events.Clear(); Assert.IsTrue(g.Dead);
            g.Revive(false); Assert.IsFalse(g.Dead); Assert.IsTrue(g.InVkt, "về thành cũng là hồi sinh ở mật thất");
            Assert.IsTrue(v.InDeath); Assert.IsTrue(g.VktAtDeath); Assert.IsNull(g.DungeonGoal(), "auto không chạy khỏi mật thất");
            Near(g, Mob(g, v.TranLinhId)); StringAssert.Contains("không đủ", g.VktBackWhy());
            g.C.Mats[ThuongHai.TKL] = 1; Assert.IsTrue(g.VktBack());
            Assert.AreEqual(0, g.TklHave()); Assert.IsFalse(v.InDeath); Assert.IsFalse(g.VktAtDeath);
        }

        [Test]
        public void ThuaThiDanhLaiAiDo()
        {
            var g = Entered(); var v = Open(g);
            v.PhaseLeft = 0.05; Step(g, 2);
            Assert.AreEqual("prep", v.Phase); Assert.AreEqual(1, g.Dungeon.Stage); Assert.AreEqual(1, v.Fails);
            Assert.AreEqual(0, v.WaveIds.Count); Assert.IsFalse(g.Mobs.Exists(m => m.Hp > 0 && m.Name == "Binh Mã Dũng"), "quái bị dọn");
            // Cả đội gục cũng là thua
            Open(g);
            foreach (var a in g.Allies) a.Hp = 0;
            Die(g); g.Tick(DT); g.Tick(DT); g.Events.Clear();
            Assert.AreEqual("prep", v.Phase); Assert.AreEqual(2, v.Fails);
            Assert.IsFalse(g.Dead, "thua thì cả đội đứng dậy ở đầu ải");
            foreach (var a in g.Allies) Assert.Greater(a.Hp, 0);
        }
    }
}
