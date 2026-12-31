// Nhiệm vụ hằng ngày Võ Lâm Sứ Giả và chuỗi việc Thương Hội (Data/SuGia.cs, Data/ThuongHoi.cs, Sim/Game.SuGia.cs, Sim/Game.ThuongHoi.cs;
// docs/thiet-ke/su-gia-thuong-hoi.md)
using System;
using System.Linq;
using System.Reflection;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class SuGiaTests
    {
        bool jx2Was;
        [SetUp] public void Jx2() { jx2Was = World.JX2_ONLY; World.JX2_ONLY = true; }
        [TearDown] public void Restore() => World.JX2_ONLY = jx2Was;

        const double DT = 0.05;
        static Game NewGame(double lvl = 80)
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
        /// <summary>Tới bãi `mob` ở map rồi hạ quái đúng loại (máu quái ép còn 1) tới khi done() đúng</summary>
        static void Hunt(Game g, string map, string mob, Func<bool> done, int max = 60000)
        {
            var rt = Game.GetMap(map); var cp = rt.Camps.Find(x => x.Mob == mob); Assert.IsNotNull(cp, "map " + map + " không có bãi " + mob);
            g.Enter(map, new Pt(cp.X, cp.Y));
            for (int i = 0; i < max && !done(); i++)
            {
                if (g.Order == null)
                {
                    Actor best = null; double bd = 1e9;
                    foreach (var m in g.Mobs) { if (m.Hp <= 0 || m.Def?.Id != mob) continue; double d = Math.Abs(m.X - g.Player.X) + Math.Abs(m.Y - g.Player.Y); if (d < bd) { bd = d; best = m; } }
                    if (best != null) g.Attack(best.Id);
                }
                foreach (var m in g.Mobs) if (m.Hp > 1 && m.Def?.Id == mob) m.Hp = 1;
                g.Player.St.HpMax = 1e9; g.Player.Hp = 1e9; g.Tick(DT); g.Events.Clear();
            }
            Assert.IsTrue(done(), "hạ quái mãi chưa xong việc");
        }
        static void NextDay(Game g) { g.C.Epoch += 86400e3; }

        /// <summary>Thần Nông Đơn (chủ dự án chốt 31/12/2026): dùng ở Túi đồ, mỗi viên 700 nguyên khí Tiểu Thế Giới, viên khóa dùng trước; chưa mở Tiểu Thế Giới thì không dùng được</summary>
        [Test]
        public void ThanNongDonChoNguyenKhi()
        {
            var g = NewGame(); var c = g.C; string id = SuGia.THAN_NONG; c.TheLuc = null;
            c.Mats[Shops.MatKey(id, false)] = 3; c.Mats[Shops.MatKey(id, true)] = 1;
            Assert.IsTrue(Shops.Usable(id)); StringAssert.Contains("700 nguyên khí", Shops.UseLine(id, false) ?? "");
            Assert.AreEqual("Mở tiểu thế giới thì là Thần Nông, chưa mở thì là Thần Đằng :3", ItemLooks.Goods(id).Desc, "lời dẫn chủ dự án đặt");
            StringAssert.Contains("Tiểu Thế Giới", g.UseGoodsWhy(id) ?? ""); Assert.AreEqual(0, g.UseGoodsN(id, 1));
            typeof(Game).GetMethod("TlInit", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(g, null);
            Assert.IsNotNull(g.TL); double lt = g.TL.Lt;
            Assert.IsNull(g.UseGoodsWhy(id));
            Assert.AreEqual(3, g.UseGoodsN(id, 3));
            Assert.AreEqual(lt + 3 * 700, g.TL.Lt, 1e-9, "mỗi viên 700 nguyên khí");
            Assert.AreEqual(0, g.GoodsHave(id, true), 1e-9, "viên khóa dùng trước"); Assert.AreEqual(1, g.GoodsHave(id, false), 1e-9);
        }

        [Test]
        public void DuLieu()
        {
            // Bảy Võ Lâm Sứ Giả: mỗi thành một người, đứng ô đi được, không chung ô, đi bộ tới được
            Assert.AreEqual(7, SuGia.NPCS.Count); Assert.AreEqual(7, SuGia.NPCS.Select(n => n.Map).Distinct().Count());
            var g = NewGame();
            foreach (var n in SuGia.NPCS)
            {
                Assert.AreSame(n, World.Npc(n.Id)); Assert.IsTrue(SuGia.IsNpc(n.Id)); Assert.AreEqual(SuGia.ROLE, n.Role);
                var m = Jx2Maps.ALL[n.Map]; var blk = m.Block();
                Assert.AreEqual(0, blk[(int)n.Y * m.N + (int)n.X], n.Id + " đứng trên ô chặn");
                Assert.AreEqual(1, World.NpcsOf(n.Map).Count(o => (int)o.X == (int)n.X && (int)o.Y == (int)n.Y), n.Id + " chung ô");
                g.Enter(n.Map); g.Events.Clear(); g.GoNpc(n.Id);
                for (int i = 0; i < 20 * 180 && !g.NearNpc(n.Id); i++) { g.Tick(DT); g.Events.Clear(); }
                Assert.IsTrue(g.NearNpc(n.Id), "đi bộ tới " + n.Id);
            }
            // Bảy Chủ thương hội có thật trong bảng NPC client
            foreach (var id in ThuongHoi.NPCS) Assert.AreEqual("Chủ thương hội", World.Npc(id)?.Name, id);
            // Việc cá nhân: mọi việc trừ Phượng Hoàng có bãi ngoài; mọi việc có mẫu quái Thái Hư của loài (khóa có trong ThaiHuGen.MOBS, tên "Kinh
            // nghiệm" + loài như server); nên việc nào cũng có chỗ đếm và đủ sáu việc, kể cả Phượng Hoàng, trong một năm
            for (int i = 0; i < SuGia.PERSONAL.Length; i++)
            {
                var sp = SuGia.PERSONAL[i]; Assert.AreEqual(i != 0, Game.CampsNamed(sp.Mobs).Count > 0, sp.Name);
                Assert.IsNotEmpty(sp.ThuMobs, sp.Name); foreach (var key in sp.ThuMobs) { Assert.IsTrue(ThaiHuGen.MOBS.ContainsKey(key), key); CollectionAssert.Contains(ThaiHu.MOBS, key); StringAssert.StartsWith("Kinh nghiệm ", key); }
                Assert.IsTrue(Game.SgHasPlace(sp), sp.Name);
            }
            var days = Enumerable.Range(20000, 365).Select(d => SuGia.PersonalOf(d, Game.SgHasPlace)).ToList();
            CollectionAssert.DoesNotContain(days, -1); Assert.AreEqual(6, days.Distinct().Count());
            var teams = Enumerable.Range(20000, 365).Select(d => SuGia.TeamOf(d)).ToList();
            Assert.IsTrue(teams.All(t => t >= 3 && SuGia.TEAM[t].Boss != null && TangKiem.MOBS.ContainsKey(SuGia.TEAM[t].Boss)), "việc tổ đội phải có trùm Tàng Kiếm");
            Assert.AreEqual(5, teams.Distinct().Count());
            // Thưởng: tỉ trọng 1.000 như server, món hàng có thật
            Assert.AreEqual(1000, SuGia.AWARDS.Sum(a => a.W));
            foreach (var a in SuGia.AWARDS) if (a.Id != null) Assert.IsNotNull(ItemLooks.Goods(a.Id), a.Id);
            foreach (var id in SuGia.LOOKS.Keys) StringAssert.StartsWith("jx2goods:", ItemLooks.Goods(id).Art);
            // Thương Hội: bảng sinh từ server, độ khó theo cấp, tiền theo cấp
            Assert.AreEqual(15, ThuongHoi.Diff(73)); Assert.AreEqual(17, ThuongHoi.Diff(80)); Assert.AreEqual(20, ThuongHoi.Diff(120)); Assert.AreEqual(0, ThuongHoi.Col(73)); Assert.AreEqual(5, ThuongHoi.Col(99));
            Assert.AreEqual(7155 + 15000, ThuongHoi.MoneyJx2(80)); Assert.AreEqual(6928 + 10000, ThuongHoi.MoneyJx2(75)); Assert.AreEqual(7959 + 20000, ThuongHoi.MoneyJx2(110));
            // Chủ dự án chốt 29/12/2026: tiền nhân 3 so với server (cả cột Money lẫn phần cộng theo bậc cấp), thêm 2 linh thạch, 2 Hộp Quà Sự Kiện
            Assert.AreEqual(3, ThuongHoi.MONEY_MUL); Assert.AreEqual(2, ThuongHoi.LST); Assert.AreEqual(2, ThuongHoi.SK_BOX);
            Assert.AreEqual(Js.Round((7155 + 15000) * 3 * HanhCuoc.JX), ThuongHoi.MoneyOf(80)); Assert.AreEqual(Js.Round((6835 + 10000) * 3 * HanhCuoc.JX), ThuongHoi.MoneyOf(73));
            // Đủ 22 việc hạ quái của độ khó 15–20 như server: bãi tìm theo mẫu NPC engine đếm (event_killnpc.txt), không theo tên hiển thị
            for (int i = 0; i < ThuongHoiGen.KILLS.Length; i++) Assert.IsNotNull(Game.ThCampOf(i), "việc hạ quái " + ThuongHoiGen.KILLS[i].Id + " " + ThuongHoiGen.KILLS[i].Mob + " không có bãi");
            Assert.AreEqual(22, ThuongHoiGen.KILLS.Length);
            string campOf(string id) => Game.ThCampOf(Array.FindIndex(ThuongHoiGen.KILLS, x => x.Id == id))?.Mob;
            Assert.AreEqual("jxm_173", campOf("20150011"), "Đông Hải Thủy Tộc là Ngư Quái (东海水族)");
            Assert.AreEqual("jxm_127", campOf("20120004"), "Hắc Phong Kiếm Khách là Thương Tà (黑风剑客)");
            Assert.AreEqual("jxm_103", campOf("20150013"), "Oa Quốc Lãng Nhân là Oa Khấu 倭国浪人");
            Assert.AreEqual("jxm_102", campOf("20150014"), "Hải Tặc là Oa Khấu 倭国海盗");
            Assert.AreEqual("jxm_1119", campOf("20150036"), "Khôi Lỗi Độc nhân là Hình nhân (傀儡毒人)");
            // Mỗi độ khó có đủ việc game giao được
            for (int col = 0; col < 6; col++)
            {
                int k = Enumerable.Range(0, ThuongHoiGen.KILLS.Length).Count(i => ThuongHoiGen.KILLS[i].W[col] > 0 && Game.ThCampOf(i) != null);
                int t = Enumerable.Range(0, ThuongHoiGen.TALKS.Length).Count(i => ThuongHoiGen.TALKS[i].W[col] > 0 && Game.ThNpcOf(i) != null);
                Assert.GreaterOrEqual(k, 8, "độ khó " + (15 + col) + " ít việc hạ quái"); Assert.GreaterOrEqual(t, 100, "độ khó " + (15 + col) + " ít việc báo tin");
            }
            // Người nhận tin đứng đúng map của bảng server, ở mọi map (thành, map phái, map ngoài thành), không phải Chủ thương hội hay Sứ Giả
            int field = 0, sect = 0; var sectMaps = new[] { "jx204", "jx209", "jx303", "jx305", "jx312", "jx404", "jx407" };
            for (int i = 0; i < ThuongHoiGen.TALKS.Length; i++)
            {
                var id = Game.ThNpcOf(i); if (id == null) continue; var n = World.Npc(id);
                Assert.IsTrue(n.Map == ThuongHoiGen.TALKS[i].Map && !ThuongHoi.IsNpc(id) && !SuGia.IsNpc(id), ThuongHoiGen.TALKS[i].Id);
                if (!World.IsTown(n.Map)) field++; if (Array.IndexOf(sectMaps, n.Map) >= 0) sect++;
            }
            TestContext.WriteLine($"Việc báo tin giao được: ngoài thành {field}, ở map phái {sect}");
            Assert.GreaterOrEqual(sect, 20, "mở việc báo tin cho người ở map phái"); Assert.Greater(field, sect);
        }

        [Test]
        public void SuGiaCaNhan()
        {
            var g = NewGame(69); var c = g.C; var sg = SuGia.NPCS[0]; Stand(g, sg.Id);
            StringAssert.Contains("Cấp 70", g.SgAcceptWhy(false)); Assert.IsFalse(g.SgAccept(false));
            c.Lvl = 70; g.Refresh(); Assert.IsNull(g.SgAcceptWhy(false)); Assert.AreEqual("!", g.NpcMark(sg.Id));
            Assert.IsTrue(g.SgAccept(false)); Assert.AreEqual(1, g.SgState(false)); Assert.AreEqual(1, g.SgCount(false));
            StringAssert.Contains("đã nhận", g.SgAcceptWhy(false)); StringAssert.Contains("chưa hoàn thành", g.SgTurnInWhy(false, false));
            // Hạ đúng loài tới khi xong (đủ 60 con)
            var (m, cp) = g.SgCamp(); Assert.IsNotNull(m); Assert.IsNotNull(g.SgWhere(false)?.Map); Assert.AreEqual(0, g.SgProg());
            Hunt(g, m.Id, cp.Mob, () => g.SgState(false) == 2);
            Assert.AreEqual(SuGia.PERSONAL_N, g.SgProg());
            Stand(g, sg.Id); Assert.AreEqual("?", g.NpcMark(sg.Id));
            double hk0 = g.GoodsHave(SuGia.HKL, true), lv0 = c.Lvl, x0 = c.Xp;
            Assert.IsTrue(g.SgTurnIn(false)); Assert.AreEqual(0, g.SgState(false)); Assert.AreEqual(hk0 + 1, g.GoodsHave(SuGia.HKL, true));
            Assert.IsTrue(c.Lvl > lv0 || c.Xp > x0, "không có kinh nghiệm");
            // Trả bằng 2 Xu: thiếu Xu thì không trả được; đủ thì Hoàng Kim Lệnh gấp đôi, kinh nghiệm nhân 1,3
            Assert.AreEqual(Math.Round(g.SgXp(false) * 1.3), g.SgXp(true), 1);
            Assert.IsTrue(g.SgAccept(false)); c.Mats[SuGia.K_P] = 2;
            StringAssert.Contains("Xu không đủ", g.SgTurnInWhy(false, true)); Assert.IsFalse(g.SgTurnIn(false, true));
            c.Mats[Shops.MatKey(TrangBiBoCt.XU, false)] = 2; hk0 = g.GoodsHave(SuGia.HKL, true);
            Assert.IsTrue(g.SgTurnIn(false, true)); Assert.AreEqual(hk0 + 2, g.GoodsHave(SuGia.HKL, true)); Assert.AreEqual(0, g.GoodsHave(TrangBiBoCt.XU, false));
            // Hủy không trả lượt; đủ 5 lượt thì hết; qua ngày thì tính lại
            Assert.IsTrue(g.SgAccept(false)); Assert.IsTrue(g.SgCancel(false)); Assert.AreEqual(3, g.SgCount(false));
            Assert.IsTrue(g.SgAccept(false)); Assert.IsTrue(g.SgCancel(false)); Assert.IsTrue(g.SgAccept(false)); Assert.IsTrue(g.SgCancel(false));
            Assert.AreEqual(5, g.SgCount(false)); StringAssert.Contains("giới hạn", g.SgAcceptWhy(false));
            NextDay(g); Assert.AreEqual(0, g.SgCount(false)); Assert.IsNull(g.SgAcceptWhy(false));
            // Đang làm dở mà qua ngày thì mất việc
            Assert.IsTrue(g.SgAccept(false)); NextDay(g); Assert.AreEqual(0, g.SgState(false));
        }

        /// <summary>
        /// Việc cá nhân hạ đủ số con cố định (chủ dự án chốt 28/12/2026): quái Thái Hư đúng loài và quái bãi ngoài cộng chung, con thứ 59 chưa xong,
        /// con thứ 60 xong; quái khác loài (bãi ngoài hay Thái Hư) không tính; nhận lại việc, hủy, qua ngày thì đếm từ 0; save cũ đang làm dở không
        /// có khóa đếm thì đếm từ 0; tên việc ghi cả Thái Hư Huyễn Cảnh lẫn map thật của bãi
        /// </summary>
        [Test]
        public void SuGiaCaNhanDemCon()
        {
            var g = NewGame(80); var c = g.C; var sg = SuGia.NPCS[0]; Stand(g, sg.Id);
            var kill = typeof(Game).GetMethod("SgKill", BindingFlags.NonPublic | BindingFlags.Instance);
            // Ngày có bãi ngoài (Phượng Hoàng chỉ có trong Thái Hư)
            for (int i = 0; i < 30 && g.SgPersonalNow() < 1; i++) NextDay(g);
            int p = g.SgPersonalNow(); Assert.GreaterOrEqual(p, 1); Stand(g, sg.Id);
            var (m, cp) = g.SgCamp(); Assert.IsNotNull(m); var mob = World.MOBS[cp.Mob]; Assert.IsNotNull(mob);
            // Tên việc và câu mở đầu ghi cả hai chỗ đếm: Thái Hư Huyễn Cảnh và map thật của bãi ngoài
            string name = g.SgTaskName(false);
            StringAssert.StartsWith(SuGia.PERSONAL[p].Name + " ở " + ThaiHu.NAME, name); StringAssert.Contains(m.Name, name); StringAssert.Contains(" hoặc ", name);
            StringAssert.DoesNotContain("Thái Hư ảo cảnh", name); Assert.IsTrue(g.SgThu());
            StringAssert.Contains(m.Name, g.SgMaps()); StringAssert.Contains(m.Name, g.SgTaskLabel(false)); StringAssert.Contains(ThaiHu.NAME, g.SgTaskLabel(false));
            StringAssert.Contains(mob.Name, g.SgMobName()); StringAssert.Contains(SuGia.PERSONAL[p].ThuMobs[0], g.SgMobName());
            foreach (var x in SuGia.PERSONAL) StringAssert.DoesNotContain("Thái Hư", x.Name);
            // Quái Thái Hư dựng như Game.ThaiHu dựng (DunDef, tiền tố THU_IDP): đúng loài và khác loài
            var dunDef = typeof(Game).GetMethod("DunDef", BindingFlags.NonPublic | BindingFlags.Instance);
            MobDef Thu(string key) => (MobDef)dunDef.Invoke(g, new object[] { new System.Collections.Generic.Dictionary<string, MobDef>(), Game.THU_IDP, ThaiHuGen.MOBS[key], key, false });
            var thuMob = Thu(SuGia.PERSONAL[p].ThuMobs[0]); var thuOther = Thu(SuGia.PERSONAL[p == 1 ? 2 : 1].ThuMobs[0]); var thuPhi = Thu("Phi Thiên3");
            Assert.AreEqual(Game.ThuMobId(SuGia.PERSONAL[p].ThuMobs[0]), thuMob.Id);
            Assert.AreEqual(60, SuGia.PERSONAL_N); Assert.AreEqual(SuGia.PERSONAL_N, g.SgNeed()); Assert.AreEqual(0, g.SgProg());
            // Chưa nhận việc thì hạ quái không đếm
            kill.Invoke(g, new object[] { mob }); Assert.AreEqual(0, g.SgProg()); Assert.AreEqual(0, c.Mats[SuGia.K_PK]);
            Assert.IsTrue(g.SgAccept(false));
            // Quái khác loài (loài của việc cá nhân khác) không tính
            var other = World.MOBS[Game.CampsNamed(SuGia.PERSONAL[p == 1 ? 2 : 1].Mobs)[0].cp.Mob];
            for (int i = 0; i < 70; i++) { kill.Invoke(g, new object[] { other }); kill.Invoke(g, new object[] { thuOther }); kill.Invoke(g, new object[] { thuPhi }); }
            Assert.AreEqual(0, g.SgProg()); Assert.AreEqual(1, g.SgState(false));
            // Quái Thái Hư đúng loài cũng tính, cộng chung với bãi ngoài: con thứ 59 chưa xong, con thứ 60 xong
            for (int i = 0; i < 20; i++) kill.Invoke(g, new object[] { thuMob });
            Assert.AreEqual(20, g.SgProg());
            for (int i = 0; i < 39; i++) kill.Invoke(g, new object[] { mob });
            Assert.AreEqual(59, g.SgProg()); Assert.AreEqual(1, g.SgState(false));
            kill.Invoke(g, new object[] { mob }); Assert.AreEqual(2, g.SgState(false)); Assert.AreEqual(60, g.SgProg());
            kill.Invoke(g, new object[] { mob }); Assert.AreEqual(60, g.SgProg());
            // Nộp xong nhận lại thì đếm từ 0
            Assert.IsTrue(g.SgTurnIn(false)); Assert.AreEqual(0, g.SgProg());
            Assert.IsTrue(g.SgAccept(false)); Assert.AreEqual(0, g.SgProg());
            for (int i = 0; i < 12; i++) kill.Invoke(g, new object[] { mob });
            Assert.AreEqual(12, g.SgProg());
            // Hủy rồi nhận lại thì đếm từ 0
            Assert.IsTrue(g.SgCancel(false)); Assert.AreEqual(0, g.SgProg()); Assert.IsTrue(g.SgAccept(false)); Assert.AreEqual(0, g.SgProg());
            // Save cũ đang làm dở (chưa có khóa đếm): đếm từ 0, không lỗi
            c.Mats.Delete(SuGia.K_PK); Assert.AreEqual(0, g.SgProg()); kill.Invoke(g, new object[] { mob }); Assert.AreEqual(1, g.SgProg());
            // Qua ngày thì mất việc dở, nhận việc của ngày mới đếm từ 0
            for (int i = 0; i < 5; i++) kill.Invoke(g, new object[] { mob });
            Assert.AreEqual(6, g.SgProg()); NextDay(g); Assert.AreEqual(0, g.SgState(false)); Assert.AreEqual(0, g.SgProg());
            Stand(g, sg.Id); Assert.IsTrue(g.SgAccept(false)); Assert.AreEqual(0, g.SgProg()); Assert.AreEqual(0, c.Mats[SuGia.K_PK]);
        }

        /// <summary>Phượng Hoàng không có bãi ngoài: vẫn là việc của ngày, chỉ đếm quái Thái Hư, tên việc chỉ ghi Thái Hư, Tới nơi là Thần Du Chân Nhân</summary>
        [Test]
        public void SuGiaPhuongHoangThaiHu()
        {
            var g = NewGame(80); var c = g.C; var sg = SuGia.NPCS[0];
            for (int i = 0; i < 400 && g.SgPersonalNow() != 0; i++) NextDay(g);
            Assert.AreEqual(0, g.SgPersonalNow(), "một năm không có ngày Phượng Hoàng"); Stand(g, sg.Id);
            Assert.AreEqual($"Thu phục Phượng Hoàng ở {ThaiHu.NAME}", g.SgTaskName(false)); Assert.AreEqual("Kinh nghiệm Phụng hoàng", g.SgMobName());
            Assert.IsNull(g.SgCamp().m); Assert.IsTrue(g.SgAccept(false));
            var w = g.SgWhere(false); Assert.AreEqual(ThaiHu.NPC_IN, w?.Npc);
            var dunDef = typeof(Game).GetMethod("DunDef", BindingFlags.NonPublic | BindingFlags.Instance);
            var kill = typeof(Game).GetMethod("SgKill", BindingFlags.NonPublic | BindingFlags.Instance);
            var ph = (MobDef)dunDef.Invoke(g, new object[] { new System.Collections.Generic.Dictionary<string, MobDef>(), Game.THU_IDP, ThaiHuGen.MOBS["Kinh nghiệm Phụng hoàng"], "Kinh nghiệm Phụng hoàng", false });
            for (int i = 0; i < 60; i++) kill.Invoke(g, new object[] { ph });
            Assert.AreEqual(2, g.SgState(false));
        }

        [Test]
        public void SuGiaToDoiVaTanThu()
        {
            var c0 = Chars.SimChar("Tân Thủ", BotConfig.DefaultBot()); var g0 = new Game(c0, 3); c0.Lvl = 80; g0.Refresh(); Stand(g0, SuGia.NPCS[1].Id);
            StringAssert.Contains("Gia nhập môn phái", g0.SgAcceptWhy(true));
            var g = NewGame(); Stand(g, SuGia.NPCS[1].Id);
            Assert.IsTrue(g.SgAccept(true)); Assert.AreEqual(1, g.SgState(true)); Assert.AreEqual(TangKiem.ROLE, World.Npc(g.SgWhere(true).Npc)?.Role);
            var boss = SuGia.TEAM[g.SgTeamNow()].Boss; var kill = typeof(Game).GetMethod("SgKill", BindingFlags.NonPublic | BindingFlags.Instance);
            // Trùm khác không tính; đúng trùm thì xong
            var other = SuGia.TEAM.First(t => t.Boss != null && t.Boss != boss).Boss;
            kill.Invoke(g, new object[] { TangKiem.MOBS[other] }); Assert.AreEqual(1, g.SgState(true));
            kill.Invoke(g, new object[] { TangKiem.MOBS[boss] }); Assert.AreEqual(2, g.SgState(true));
            double f0 = g.C.Fame; Assert.IsTrue(g.SgTurnIn(true)); Assert.AreEqual(1, g.SgCount(true)); Assert.GreaterOrEqual(g.C.Fame, f0);
        }

        [Test]
        public void ThuongHoiLamViec()
        {
            var g = NewGame(80); var c = g.C; var th = ThuongHoi.NPCS[2]; Stand(g, th);
            c.Fame = 2999; g.Sumon.Pts = 4000; Assert.AreEqual(ThuongHoi.SAY_WEAK, g.ThAcceptWhy());
            c.Fame = 3000; g.Sumon.Pts = 3999; Assert.AreEqual(ThuongHoi.SAY_WEAK, g.ThAcceptWhy());
            // Không thu Nữ Oa Bảo Hạp (chủ dự án chốt 29/12/2026): không có hộp nào vẫn nhận được, hộp có sẵn giữ nguyên
            g.Sumon.Pts = 4000; Assert.AreEqual(0, g.GoodsHave(NgoiSao.NU_OA, false) + g.GoodsHave(NgoiSao.NU_OA, true)); Assert.IsNull(g.ThAcceptWhy()); Assert.AreEqual("!", g.NpcMark(th));
            Assert.IsTrue(g.ThAccept()); c.Fame = 100000; Assert.IsTrue(g.ThCancel());
            c.Mats[Shops.MatKey(NgoiSao.NU_OA, true)] = 10; Stand(g, th); Assert.IsTrue(g.ThAccept()); Assert.AreEqual(10, g.GoodsHave(NgoiSao.NU_OA, true)); Assert.IsTrue(g.ThCancel());
            // Gieo nhiều lần (hủy rồi nhận lại, mỗi lần mất 5 danh vọng và một lượt): đủ hai loại việc, việc nào cũng có nơi tới
            c.Fame = 100000; int kills = 0, talks = 0;
            for (int i = 0; i < 40; i++)
            {
                Assert.IsTrue(g.ThAccept(), "lần " + i + ": " + g.ThAcceptWhy()); Assert.IsNotNull(g.ThWhere()); Assert.IsFalse(string.IsNullOrEmpty(g.ThTaskLabel()));
                if (g.ThKind() == ThuongHoi.KILL) { kills++; Assert.IsNotNull(g.ThMob()); } else talks++;
                double f0 = c.Fame; Assert.IsTrue(g.ThCancel()); Assert.AreEqual(f0 - 5, c.Fame);
            }
            Assert.AreEqual(42, g.ThDone()); Assert.AreEqual(10, g.GoodsHave(NgoiSao.NU_OA, true)); Assert.Greater(kills, 5); Assert.Greater(talks, 5);
            NextDay(g); Assert.AreEqual(0, g.ThDone());
            // Việc báo tin: tới người nhận, nói chuyện là xong, về Chủ thương hội trả
            for (int i = 0; i < 100 && !(g.ThKind() == ThuongHoi.TALK); i++) { if (g.ThKind() != 0) g.ThCancel(); Stand(g, th); g.ThAccept(); }
            Assert.AreEqual(ThuongHoi.TALK, g.ThKind()); var w = g.ThWhere(); Assert.IsNotNull(w.Npc); Assert.AreEqual("?", g.NpcMark(w.Npc));
            Stand(g, w.Npc); Assert.IsTrue(g.TalkWaiting(w.Npc)); Assert.AreNotEqual("", g.Talk(w.Npc)); Assert.IsTrue(g.ThReady());
            // Thưởng mỗi lần trả: tiền nhân 3, 2 linh thạch thường, đúng 2 Hộp Quà Sự Kiện (không nhân BOX_MUL), danh vọng +2 −3
            Stand(g, ThuongHoi.NPCS[4]); double money0 = c.Money, fame0 = c.Fame, done0 = g.ThDone(), ls0 = c.LsT, lk0 = c.LsK;
            string hop = Shops.MatKey(SuKienThang.HOP, false); double hop0 = c.Mats[hop];
            var (mo, fa, ls, bx) = g.ThReward(); Assert.AreEqual(Js.Round((7155 + 15000) * 3 * HanhCuoc.JX), mo); Assert.AreEqual(-1, fa); Assert.AreEqual(2, ls); Assert.AreEqual(2, bx);
            Assert.IsTrue(g.ThTurnIn()); Assert.AreEqual(money0 + mo, c.Money); Assert.AreEqual(fame0 - 1, c.Fame); Assert.AreEqual(done0 + 1, g.ThDone());
            Assert.AreEqual(ls0 + 2, c.LsT); Assert.AreEqual(lk0, c.LsK); Assert.AreEqual(hop0 + 2, c.Mats[hop]);
            // Từ lần thứ 41 trong ngày trừ 5, cộng 2 của cột Honor
            c.Mats[ThuongHoi.K_N] = 40; Assert.AreEqual(-3, g.ThReward().fame);
            // Việc hạ quái: hạ đủ số con của đúng bãi
            c.Mats[ThuongHoi.K_N] = 0;
            for (int i = 0; i < 100 && !(g.ThKind() == ThuongHoi.KILL); i++) { if (g.ThKind() != 0) g.ThCancel(); Stand(g, th); g.ThAccept(); }
            Assert.AreEqual(ThuongHoi.KILL, g.ThKind()); var kw = g.ThWhere(); string mob = g.ThMob();
            Hunt(g, kw.Map, mob, () => g.ThReady());
            Assert.AreEqual(g.ThNeed(), g.ThProg()); Stand(g, th); Assert.AreEqual("?", g.NpcMark(th)); Assert.IsTrue(g.ThTurnIn());
            // Danh vọng dưới 5 thì không hủy được; 60 lần trong ngày là hết
            Assert.IsTrue(g.ThAccept()); c.Fame = 4; Assert.AreEqual(ThuongHoi.SAY_LOWFAME, g.ThCancelWhy()); Assert.IsFalse(g.ThCancel());
            c.Fame = 100000; Assert.IsTrue(g.ThCancel()); c.Mats[ThuongHoi.K_N] = ThuongHoi.PER_DAY; Assert.AreEqual(ThuongHoi.SAY_FULL, g.ThAcceptWhy());
        }

        /// <summary>Chỉ số việc báo tin đầu tiên giao được có người nhận đứng ở map phái (Thiếu Lâm, Võ Đang…)</summary>
        static int SectTalk()
        {
            var maps = new[] { "jx204", "jx312", "jx209", "jx305", "jx407", "jx303", "jx404" };
            foreach (var mp in maps) for (int i = 0; i < ThuongHoiGen.TALKS.Length; i++) { var id = Game.ThNpcOf(i); if (id != null && World.Npc(id).Map == mp) return i; }
            return -1;
        }
        /// <summary>Giữ sẵn việc Thương Hội loại kind, chỉ số idx (như vừa nhận ở Chủ thương hội)</summary>
        static void GiveTh(Game g, int kind, int idx) { var m = g.C.Mats; m[ThuongHoi.K_KIND] = kind; m[ThuongHoi.K_ID] = idx + 1; m[ThuongHoi.K_PROG] = 0; g.Rev++; }

        /// <summary>Năm việc hạ quái mở lại đếm đúng mẫu quái của server; việc báo tin cho người ở map phái làm được, Tới nơi chỉ đúng người đó</summary>
        [Test]
        public void ThuongHoiViecMoi()
        {
            var g = NewGame(80); var c = g.C; c.Fame = 100000; g.Sumon.Pts = 5000;
            var kill = typeof(Game).GetMethod("ThKill", BindingFlags.NonPublic | BindingFlags.Instance);
            // Oa Quốc Lãng Nhân (mẫu Oa Khấu4) ở Đông Hải Hải Tân 2: hạ Oa Khấu của bãi kia (Hải Tặc) không tính, hạ đúng bãi đủ 10 con là xong
            int lang = Array.FindIndex(ThuongHoiGen.KILLS, x => x.Id == "20150013"); GiveTh(g, ThuongHoi.KILL, lang);
            Assert.AreEqual("jxm_103", g.ThMob()); StringAssert.Contains("cấp", g.ThTaskLabel()); Assert.AreEqual("jx104", g.ThWhere().Map);
            kill.Invoke(g, new object[] { World.MOBS["jxm_102"] }); Assert.AreEqual(0, g.ThProg());
            for (int i = 0; i < 10; i++) kill.Invoke(g, new object[] { World.MOBS["jxm_103"] });
            Assert.IsTrue(g.ThReady()); Stand(g, ThuongHoi.NPCS[0]); Assert.IsTrue(g.ThTurnIn());
            // Ba việc còn lại có bãi và mô tả đúng tên bãi của game
            foreach (var (id, mob) in new[] { ("20150011", "jxm_173"), ("20120004", "jxm_127"), ("20150036", "jxm_1119") })
            {
                GiveTh(g, ThuongHoi.KILL, Array.FindIndex(ThuongHoiGen.KILLS, x => x.Id == id)); Assert.AreEqual(mob, g.ThMob(), id);
                StringAssert.Contains(World.MOBS[mob].Name, g.ThTaskLabel()); Assert.IsTrue(g.ThCancel());
            }
            // Báo tin cho người ở map phái: Tới nơi chỉ tới đúng người, đứng sát nói chuyện là xong, về thành trả
            int t = SectTalk(); Assert.GreaterOrEqual(t, 0, "không có việc báo tin ở map phái"); GiveTh(g, ThuongHoi.TALK, t);
            var w = g.ThWhere(); var n = World.Npc(w.Npc); Assert.IsFalse(World.IsTown(n.Map)); Assert.AreEqual(ThuongHoiGen.TALKS[t].Map, w.Map);
            StringAssert.Contains(n.Name, g.ThTaskLabel()); Assert.AreEqual("?", g.NpcMark(n.Id));
            Stand(g, n.Id); Assert.AreNotEqual("", g.Talk(n.Id)); Assert.IsTrue(g.ThReady());
            Stand(g, ThuongHoi.NPCS[2]); Assert.IsTrue(g.ThTurnIn());
        }

        /// <summary>Auto làm việc báo tin cho người ở map phái: thần hành tới map, đi bộ tới người nhận, nói chuyện, về thành trả</summary>
        [Test]
        public void AutoBaoTinMapPhai()
        {
            var g = NewGame(80); var c = g.C; c.Bot.SideQuests = false; c.Bot.SectJobs = false; c.Bot.DvJobs = false; c.Bot.DailyJobs = true;
            c.Fame = 100000; g.Sumon.Pts = 5000; c.Mats[ThuongHoi.K_DAY] = Economy.DayOf(c.Epoch); c.Mats[ThuongHoi.K_N] = ThuongHoi.PER_DAY - 1;
            Stand(g, ThuongHoi.NPCS[2]); int t = SectTalk(); Assert.GreaterOrEqual(t, 0); GiveTh(g, ThuongHoi.TALK, t);
            var npc = World.Npc(g.ThWhere().Npc); bool met = false;
            var b = new LacKiem.Bot.Bot(g); b.Start();
            for (int i = 0; i < 72000 && g.ThDone() < ThuongHoi.PER_DAY; i++)
            {
                g.Tick(DT); b.Tick(DT); foreach (var e in g.Events) b.OnEvent(e); g.Events.Clear();
                if (!g.Dead) g.Player.Hp = g.Player.St.HpMax;
                if (g.ThReady()) met = true;
            }
            Assert.IsTrue(met, "auto chưa báo tin cho " + npc.Name + " ở " + World.MAP[npc.Map].Name + " (đang: " + b.Status + ")");
            Assert.AreEqual(ThuongHoi.PER_DAY, g.ThDone(), "auto chưa về trả việc (đang: " + b.Status + ")");
        }

        /// <summary>Auto (AutoQuest như sim) với DailyJobs: tự nhận, làm, trả việc Thương Hội và việc cá nhân Võ Lâm Sứ Giả; tắt công tắc thì không đụng tới</summary>
        [Test]
        public void AutoLamViecHangNgay()
        {
            var g = NewGame(80); var c = g.C; c.Bot.SideQuests = false; c.Bot.SectJobs = false; c.Bot.DvJobs = false; c.Bot.DailyJobs = true;
            c.Fame = 100000; g.Sumon.Pts = 5000;
            Stand(g, ThuongHoi.NPCS[2]); var b = new LacKiem.Bot.Bot(g); b.Start(); int stuck = 0;
            for (int i = 0; i < 72000 * 2 && !(g.ThDone() >= 2 && g.SgCount(false) >= 1 && g.SgState(false) == 0); i++)
            {
                g.Tick(DT); b.Tick(DT);
                foreach (var e in g.Events) { b.OnEvent(e); if (e is LogEvent l && l.Text.StartsWith("Bị kẹt", StringComparison.Ordinal)) stuck++; }
                g.Events.Clear();
                if (!g.Dead) g.Player.Hp = g.Player.St.HpMax;
                if (i % 1200 == 0) c.Mats[SatKhi.K_SK] = SatKhi.MAX;
            }
            Assert.GreaterOrEqual(g.ThDone(), 2, "auto chưa làm đủ việc Thương Hội (đang: " + b.Status + ")");
            Assert.IsTrue(g.SgCount(false) >= 1 && g.SgState(false) == 0, "auto chưa làm xong việc cá nhân Võ Lâm Sứ Giả (đang: " + b.Status + ", trạng thái " + g.SgState(false) + ")");
            Assert.AreEqual(0, g.SgCount(true), "auto không nhận việc tổ đội");
            Assert.AreEqual(0, stuck, "auto bị kẹt");
            var g2 = NewGame(80); g2.C.Bot.SideQuests = false; g2.C.Bot.SectJobs = false; g2.C.Bot.DvJobs = false; g2.C.Bot.DailyJobs = false; g2.C.Fame = 100000; g2.Sumon.Pts = 5000;
            Stand(g2, ThuongHoi.NPCS[2]); var b2 = new LacKiem.Bot.Bot(g2); b2.Start();
            for (int i = 0; i < 72000 / 6; i++) { g2.Tick(DT); b2.Tick(DT); foreach (var e in g2.Events) b2.OnEvent(e); g2.Events.Clear(); }
            Assert.AreEqual(0, g2.ThKind()); Assert.AreEqual(0, g2.ThDone()); Assert.AreEqual(0, g2.SgCount(false), "tắt công tắc mà auto vẫn làm việc hằng ngày");
        }
    }
}
