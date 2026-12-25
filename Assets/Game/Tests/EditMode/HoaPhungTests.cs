// Chuỗi nhiệm vụ Hỏa Phụng và Vạn Linh Đài (Data/HoaPhung.cs, Sim/Game.HoaPhung.cs; research/van-linh-dai/vld_rules.md; docs/thiet-ke/hoa-phung.md)
using System;
using System.Collections.Generic;
using System.Linq;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Save;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class HoaPhungTests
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
        /// <summary>Nhân vật đủ điều kiện nhận chuỗi: trùng sinh 7 cấp 90, công trạng 800.000, mang 1 Hoang Hỏa Lưu Kim; đứng cạnh Hỏa Phụng Tử</summary>
        static Game Hero()
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 3);
            Assert.IsTrue(g.TestBoost("vodang")); c.Lvl = 90; c.Rebirth = 7; c.Merit = HoaPhung.MERIT; c.Stat.Time = 3600 * 1000; g.Refresh();
            c.Mats[ThaiNhatThap.HHLJ] = 1;
            At(g, HoaPhung.HPT); return g;
        }
        static void At(Game g, string npc)
        {
            var n = World.Npc(npc); if (g.Map.Def.Id != n.Map) g.Enter(n.Map, new Pt(n.X + 1, n.Y)); else { var p = g.Player; p.X = p.Px = n.X + 1; p.Y = p.Py = n.Y; p.Path.Clear(); }
            Step(g);
            var q = g.Player; q.X = q.Px = n.X + 1; q.Y = q.Py = n.Y; q.Path.Clear();
        }
        static void Hit(Game g, Actor m)
        {
            var p = g.Player; p.X = p.Px = m.X + 1; p.Y = p.Py = m.Y; p.Path.Clear();
            m.Hp = 1; g.Attack(m.Id);
            for (int i = 0; i < 400 && m.Hp > 0; i++) Step(g);
            Assert.LessOrEqual(m.Hp, 0, m.Name); g.Stop(); Step(g);
        }
        static void Take(Game g, string role) { Assert.IsTrue(g.HpTake(role), g.HpTakeWhy(role)); }
        static void Claim(Game g, string role) { Assert.IsTrue(g.HpClaim(role), g.HpClaimWhy(role)); }

        [Test]
        public void DuLieu()
        {
            foreach (var (id, role, map) in new[] { (HoaPhung.DTCL, HoaPhung.R_DTCL, "jx329"), (HoaPhung.HLD, HoaPhung.R_HLD, "jx329"), (HoaPhung.YH, HoaPhung.R_YH, "jx509"), (HoaPhung.VLD_HPT, HoaPhung.R_VLD, "jx8011"), (HoaPhung.HPT, HoaPhung.R_HPT, "jx100") })
            {
                var n = World.Npc(id); Assert.IsNotNull(n, id); Assert.AreEqual(role, n.Role, id); Assert.AreEqual(map, n.Map, id); Assert.IsNotNull(n.Look.Model, id);
            }
            Assert.AreEqual(3, World.NPCS.Count(n => n.Role == HoaPhung.R_DTCL), "ba Đệ Tử Côn Lôn");
            Assert.AreEqual(5, World.NpcsOf("jx509").Count(n => n.Name == "Thiên Nguyên Pháp Trận Thạch Trụ"), "năm thạch trụ quanh Yêu Hồ");
            var vm = World.MAP["jx8011"]; Assert.IsNotNull(vm); Assert.AreEqual("Vạn Linh Đài", vm.Name); Assert.AreEqual("jx509", vm.Hub); Assert.AreEqual(0, vm.Camps.Count);
            Assert.AreEqual(6067, Jx2Maps.ALL["jx8011"].Jx, "dùng chung tranh Hoa Sơn Điện");
            for (int i = 0; i < HoaPhung.STEPS.Length; i++) Assert.AreEqual(HoaPhung.FIRST + i, HoaPhung.STEPS[i].Id);
            foreach (var s in HoaPhung.STEPS)
            {
                Assert.IsTrue(s.Get.Length > 0 && s.Done.Length > 0, s.Name);
                if (s.Item != null) Assert.IsNotNull(ItemLooks.Goods(s.Item), s.Item);
                if (s.Kind == "kill" && s.Mob.StartsWith("jxm_")) Assert.IsNotNull(World.MOBS[s.Mob], s.Mob);
            }
            foreach (var k in HoaPhung.CHAU.Concat(new[] { HoaPhung.HHCT, HoaPhung.HDT })) Assert.IsNotNull(ItemLooks.Goods(k), k);
            Assert.AreEqual(2015, LuongSonGen.MOBS["Báo Tử Đầu Lâm Xung"].Row, "Hàn Tinh Thiết rơi từ ls_2015");
            Assert.AreEqual(2841, DiaHuyenCungGen.MOBS["Địa Huyền Cung Cung Chủ Địa"].Row, "Thiên Ma Tà Tinh rơi từ dhc_2841");
            Assert.AreEqual(2527, VanKiemTrungGen.MOBS["Vạn Kiếm Ma Kiếm Nô"].Row, "Ma Kiếm Tinh Phách rơi từ vkt_2527");
            Assert.AreEqual(8000000, HoaPhungGen.MOBS["Trấn mộ lãnh quân"].Hp);
            CollectionAssert.AreEqual(WorldBoss.BOSSES.Select(b => b.Id).ToArray(), HoaPhung.CHAU_BOSS);
            Assert.IsTrue(TrangBiBoCtGen.COSTS.Any(c => c.Recipe == "39b") && TrangBiBoCtGen.COSTS.Any(c => c.Recipe == "40"));
            Assert.IsFalse(TrangBiBoCt.AT_HPT.Contains("39"), "39 ở Vạn Linh Đài như server");
        }

        [Test]
        public void DieuKienNhan()
        {
            var g = Hero(); var c = g.C;
            c.Rebirth = 6; StringAssert.Contains("trùng sinh 7", g.HpTakeWhy(HoaPhung.R_HPT)); c.Rebirth = 7;
            c.Merit = 1; StringAssert.Contains("công trạng", g.HpTakeWhy(HoaPhung.R_HPT)); c.Merit = HoaPhung.MERIT;
            c.Mats[ThaiNhatThap.HHLJ] = 0; StringAssert.Contains("Hoang Hỏa Lưu Kim", g.HpTakeWhy(HoaPhung.R_HPT)); c.Mats[ThaiNhatThap.HHLJ] = 1;
            StringAssert.Contains("Hỏa Phụng Tử", g.HpTakeWhy(HoaPhung.R_DTCL), "bước 258 do Hỏa Phụng Tử giao");
            Assert.IsNull(g.HpTakeWhy(HoaPhung.R_HPT));
            Take(g, HoaPhung.R_HPT); Assert.AreEqual(258, g.HpHeld); Assert.AreEqual(1, g.C.Mats[ThaiNhatThap.HHLJ], 1e-9, "chỉ kiểm, không xóa");
        }

        [Test]
        public void CaChuoi()
        {
            var g = Hero(); var c = g.C;
            // 258: hạ Kẻ đào mộ ở Tần Lăng (đếm qua KillMob)
            Take(g, HoaPhung.R_HPT);
            g.Enter("jx503"); Step(g); c.Mats[HoaPhung.K_N] = 99;
            Hit(g, g.Mobs.First(m => m.Def?.Id == "jxm_1424" && m.Hp > 0));
            Assert.AreEqual(100, g.HpN, 1e-9); Assert.IsTrue(g.HpMet());
            At(g, HoaPhung.HPT); double xp = c.Xp, lv = c.Lvl; Claim(g, HoaPhung.R_HPT); Assert.IsTrue(c.Lvl > lv || c.Xp > xp); Assert.AreEqual(258, g.HpDone);
            // 259: 6 Hàn Tinh Thiết, trả lại khi trả việc
            Take(g, HoaPhung.R_HPT); StringAssert.Contains("Chưa xong", g.HpClaimWhy(HoaPhung.R_HPT));
            c.Mats[Shops.MatKey(HoaPhung.HTT, true)] = 6; Claim(g, HoaPhung.R_HPT); Assert.AreEqual(6, c.Mats[Shops.MatKey(HoaPhung.HTT, true)], 1e-9);
            // 260: Đông Trấn mộ Tướng quân đứng ở Hoàng Lăng mộ thất tầng 2, hạ thì hồi sinh sau 30 phút
            Take(g, HoaPhung.R_HPT);
            g.Enter(HoaPhungGen.DTMTQ_MAP); Step(g, 2);
            var dt = g.Mobs.First(m => m.Name == HoaPhung.DTMTQ_NAME && m.Hp > 0); Assert.AreEqual(8000000, dt.St.HpMax, 1e-6);
            Hit(g, dt); Assert.IsTrue(g.HpMet()); Step(g, 40); Assert.IsFalse(g.Mobs.Exists(m => m.Name == HoaPhung.DTMTQ_NAME && m.Hp > 0), "chưa hồi sinh");
            At(g, HoaPhung.HPT); Claim(g, HoaPhung.R_HPT);
            // 261: Thiên Ma Tà Tinh, trả lại
            Take(g, HoaPhung.R_HPT); c.Mats[Shops.MatKey(HoaPhung.TMTT, true)] = 6; Claim(g, HoaPhung.R_HPT);
            // 262: gặp Đệ Tử Côn Lôn ở Thiên sư bí cảnh
            Take(g, HoaPhung.R_HPT); StringAssert.Contains("người khác", g.HpClaimWhy(HoaPhung.R_HPT));
            At(g, HoaPhung.DTCL); Claim(g, HoaPhung.R_DTCL); Assert.AreEqual(262, g.HpDone);
            // 263: Huyết Hồn rơi từ Huyết Cô Lâu khi đang làm, cần thêm 1.000 vàng
            Take(g, HoaPhung.R_DTCL);
            for (int i = 0; i < 24 && g.Mobs.Exists(m => m.Def?.Id == "jxm_203" && m.Hp > 0) && c.Mats[Shops.MatKey(HoaPhung.HUYET_HON, true)] < 1; i++)
                Hit(g, g.Mobs.Where(m => m.Def?.Id == "jxm_203" && m.Hp > 0).OrderBy(m => Math.Abs(m.X - g.Player.X) + Math.Abs(m.Y - g.Player.Y)).First());
            Assert.GreaterOrEqual(c.Mats[Shops.MatKey(HoaPhung.HUYET_HON, true)], 1, "25% mỗi con");
            c.Mats[Shops.MatKey(HoaPhung.HUYET_HON, true)] = 100; At(g, HoaPhung.DTCL);
            c.Money = 0; StringAssert.Contains("1.000 vàng", g.HpClaimWhy(HoaPhung.R_DTCL).Replace("1000", "1.000"));
            c.Money = TrangBiBo.Money(1000); Claim(g, HoaPhung.R_DTCL); Assert.AreEqual(0, c.Money, 1e-6); Assert.AreEqual(0, c.Mats[Shops.MatKey(HoaPhung.HUYET_HON, true)], 1e-9);
            // 264: nhận Hỏa Diệm Thạch, nâng vũ khí Hỏa Phụng sơ cấp +7 đang mặc ở Hỏa Long Đỉnh (39b), về Hỏa Phụng Tử
            Take(g, HoaPhung.R_DTCL); Assert.AreEqual(1, g.C.Mats[Shops.MatKey(HoaPhung.HDT, true)], 1e-9);
            var pair = TrangBiBoCtGen.PAIRS.Select(s => s.Split('|')).First(a => a[0] == "39b" && TrangBiBoCt.BranchOfRoute(a[5]) == c.Branch && Jx2Items.Get(a[2]) != null);
            var w = Items.FromTpl(Jx2Items.Get(pair[2]), c.NextId++, c.Sect); w.Plus = 7; c.Equip["weapon"] = w; g.Refresh();
            c.Mats[TrangBiBo.CANG] = 10; c.Mats[TrangBiBo.KIM] = 20;
            At(g, HoaPhung.HLD); var up = g.CtUp(w, HoaPhung.HLD); Assert.IsNotNull(up, g.CtUpWhy(w, HoaPhung.HLD));
            Assert.AreEqual(pair[3], up.T); Assert.AreEqual(0, g.C.Mats[Shops.MatKey(HoaPhung.HDT, true)], 1e-9, "Hỏa Diệm Thạch bị thu"); Assert.IsTrue(g.HpMet());
            Assert.AreEqual(0, c.Mats[Shops.MatKey(HoaPhung.HTT, true)], 1e-9);
            At(g, HoaPhung.HPT); Claim(g, HoaPhung.R_HPT);
            // 265: bỏ qua bằng 100 Thiên Kiêu Lệnh
            Take(g, HoaPhung.R_HPT); StringAssert.Contains("100 Thiên Kiêu Lệnh", g.HpSkipWhy());
            c.Mats[ThuongHai.TKL] = 100; Assert.IsTrue(g.HpSkip(), g.HpSkipWhy()); Assert.AreEqual(0, g.TklHave(), 1e-9); Assert.AreEqual(265, g.HpDone);
            // 266: Cầm Tiên Tử, Kiếm tiên Tử
            Take(g, HoaPhung.R_HPT); c.Mats[HoaPhung.K_N] = 100; Assert.IsFalse(g.HpMet()); c.Mats[HoaPhung.K_N2] = 100; Claim(g, HoaPhung.R_HPT);
            // 267: Ma Kiếm Tinh Phách bị thu
            Take(g, HoaPhung.R_HPT); c.Mats[Shops.MatKey(HoaPhung.MKTP, true)] = 6; Claim(g, HoaPhung.R_HPT); Assert.AreEqual(0, c.Mats[Shops.MatKey(HoaPhung.MKTP, true)], 1e-9);
            // 268: cờ đặt khi hạ Hoang Hỏa Lưu Kim bản Anh Hùng (Game.TntBossDown)
            Take(g, HoaPhung.R_HPT); Assert.IsFalse(g.HpMet()); c.Mats[HoaPhung.K_MET] = 1; Claim(g, HoaPhung.R_HPT);
            // 269: bỏ qua bằng 250 Thiên Kiêu Lệnh
            Take(g, HoaPhung.R_HPT); c.Mats[ThuongHai.TKL] = 250; Assert.IsTrue(g.HpSkip(), g.HpSkipWhy());
            // 270: Tứ Linh Châu giao cho Yêu Hồ ở Côn Lôn
            Take(g, HoaPhung.R_HPT); foreach (var k in HoaPhung.CHAU.Take(3)) c.Mats[Shops.MatKey(k, true)] = 1;
            At(g, HoaPhung.YH); StringAssert.Contains("3/4", g.HpClaimWhy(HoaPhung.R_YH));
            c.Mats[Shops.MatKey(HoaPhung.CHAU[3], true)] = 1; Claim(g, HoaPhung.R_YH);
            Assert.IsTrue(g.HpFinished); Assert.AreEqual(0, g.HpNext); foreach (var k in HoaPhung.CHAU) Assert.AreEqual(0, c.Mats[Shops.MatKey(k, true)], 1e-9);
            // Lưu giữa chừng giữ trạng thái (c.Mats)
            var c2 = SaveFile.Parse(SaveFile.Serialize(c), c.Epoch); Assert.AreEqual(HoaPhung.LAST, c2.Mats[HoaPhung.K_DONE], 1e-9);
        }

        [Test]
        public void VanLinhDaiVaBoss()
        {
            var g = Hero(); var c = g.C; c.Mats[HoaPhung.K_DONE] = HoaPhung.LAST; c.Mats[ThaiNhatThap.HHLJ] = 2;
            g.FormParty(1); At(g, HoaPhung.YH);
            StringAssert.Contains("2 Thiên Kiêu Lệnh", g.VldWhy(), "mỗi người trong đội 1 lệnh");
            c.Mats[ThuongHai.TKL] = 2; Assert.IsTrue(g.EnterVld(), g.VldWhy()); Assert.AreEqual(HoaPhungGen.VLD_MAP, g.Map.Def.Id); Assert.AreEqual(0, g.TklHave(), 1e-9);
            Step(g);
            // Gọi boss bằng Hoang Hỏa Lưu Kim (nút Dùng ở Túi đồ)
            Assert.IsNull(g.UseGoodsWhy(ThaiNhatThap.HHLJ)); Assert.IsTrue(g.UseGoods(ThaiNhatThap.HHLJ));
            Assert.AreEqual(1, c.Mats[ThaiNhatThap.HHLJ], 1e-9);
            var b = g.Mobs.First(m => m.Name == HoaPhung.BOSS_NAME); Assert.AreEqual(45000000, b.St.HpMax, 1e-6);
            StringAssert.Contains("đang ở trên đài", g.HpSummonWhy(), "một con mỗi lần");
            Hit(g, b);
            Assert.AreEqual(1, g.C.Mats[Shops.MatKey(HoaPhung.HHCT, true)], 1e-9, "1 Hoang Hỏa Chi Tâm");
            StringAssert.Contains("Tuần này", g.HpSummonWhy());
            // Hết 5 phút chưa chết thì biến mất, mất món nhưng không mất lượt tuần
            c.Mats[HoaPhung.K_WEEK_N] = 0; Assert.IsTrue(g.HpSummon());
            var b2 = g.Mobs.First(m => m.Name == HoaPhung.BOSS_NAME && m.Hp > 0); b2.Buffs.Add(new Buff { Id = "t", T = 999, Dur = 999, Inv = true });
            var p = g.Player; p.X = p.Px = b2.X + 30; p.Y = p.Py = b2.Y;
            for (int i = 0; i < (int)(HoaPhung.BOSS_LIFE / DT) + 4; i++) { g.Tick(DT); g.Events.Clear(); g.Player.Hp = g.Player.St.HpMax; }
            Assert.IsFalse(g.Mobs.Exists(m => m.Name == HoaPhung.BOSS_NAME && m.Hp > 0)); Assert.AreEqual(0, c.Mats[ThaiNhatThap.HHLJ], 1e-9);
            Assert.AreEqual(0, c.Mats[HoaPhung.K_WEEK_N], 1e-9);
            // Hỏa Phụng Tử Vạn Linh Đài: nâng vũ khí Hỏa Phụng trung cấp lên cao cấp (40); rời về Côn Lôn
            var pair = TrangBiBoCtGen.PAIRS.Select(s => s.Split('|')).First(a => a[0] == "40" && TrangBiBoCt.BranchOfRoute(a[5]) == c.Branch && Jx2Items.Get(a[2]) != null);
            var w = Items.FromTpl(Jx2Items.Get(pair[2]), c.NextId++, c.Sect); w.Plus = 7; c.Equip["weapon"] = w; g.Refresh();
            At(g, HoaPhung.VLD_HPT); Assert.AreEqual("40", g.CtPairOf(w, HoaPhung.VLD_HPT)?.Recipe);
            StringAssert.Contains("Hoang Hỏa Chi Tâm", g.CtCostText(g.CtPairOf(w, HoaPhung.VLD_HPT), w), "giá có Hoang Hỏa Chi Tâm");
            c.Mats[TrangBiBo.CANG] = 40; c.Mats[TrangBiBo.KIM] = 60; c.Mats[TrangBiBo.THAI_NHAT] = 400; c.Mats[Shops.MatKey(HoaPhung.HHCT, true)] = 6;
            var hi = g.CtUp(w, HoaPhung.VLD_HPT); Assert.IsNotNull(hi, g.CtUpWhy(w, HoaPhung.VLD_HPT)); Assert.AreEqual(pair[3], hi.T); Assert.AreEqual(true, hi.Bind);
            Assert.IsTrue(g.LeaveVld()); Assert.AreEqual(HoaPhungGen.KL_MAP, g.Map.Def.Id);
            // Chưa xong chuỗi thì 39, 40 ở Vạn Linh Đài bị khóa
            c.Mats[HoaPhung.K_DONE] = 265; StringAssert.Contains("chuỗi nhiệm vụ Hỏa Phụng", g.HpSummonWhy());
        }
    }
}
