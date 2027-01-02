// Nhiệm vụ sư môn (docs/thiet-ke/nhiem-vu-v2.md mục 6): nhận, tiến độ, trả cho ba loại việc; thưởng vòng; trần mỗi ngày; bỏ việc;
// chỉ dành cho người đã nhập môn; gieo việc tất định; save đi về và migrate bản 11 lên 12; auto chung làm xen việc sư môn và nút tự làm
// việc sư môn (Bot.SectRun).
using System;
using System.Collections.Generic;
using System.Linq;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Save;
using LacKiem.Sim;
using Newtonsoft.Json.Linq;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class SectTaskTests
    {
        const double NOW = 1767229200000;

        static void Run(Game g, int ticks, Func<bool> until)
        {
            for (int i = 0; i < ticks && !until(); i++) { g.Player.Hp = g.Player.St.HpMax; g.Tick(0.05); g.Events.Clear(); }
        }
        /// <summary>Nhân vật cấp `lvl` đã bái sư ở Sứ giả Tịch Phong, đang đứng cạnh sứ giả</summary>
        static Game Joined(double seed, string sect = "thieulam", double lvl = 10)
        {
            var c = Chars.SimChar("Đệ tử", BotConfig.DefaultBot(), "tho"); var g = new Game(c, seed);
            g.GoNpc("sugia"); Run(g, 600, () => g.NearEnvoy());
            Assert.IsTrue(g.NearEnvoy(), "không đi tới được Sứ giả Tịch Phong");
            c.Lvl = Math.Max(lvl, Skills.SECT_JOIN_LVL);
            // Phái tạm đóng (Skills.CLOSED_SECTS) không bái sư mới được: dựng như nhân vật có sẵn của phái đó
            if (Skills.Closed(sect)) { c.Sect = sect; c.Branch = Skills.BranchesOf(sect)[0].Id; c.Skills = new JsMap<double> { [Skills.Basic(sect, c.Branch).Id] = 1 }; g.Refresh(); }
            else Assert.IsTrue(g.JoinSect(sect), "không bái sư được " + sect);
            return g;
        }
        /// <summary>Nhận rồi bỏ cho tới khi gieo ra đúng loại việc (bỏ việc không mất lượt trong ngày)</summary>
        static SectTask Want(Game g, string kind)
        {
            for (int i = 0; i < 300; i++)
            {
                Assert.IsTrue(g.AcceptSectTask(), "không nhận được việc sư môn");
                if (g.SectTaskNow.Kind == kind) return g.SectTaskNow;
                Assert.IsTrue(g.AbandonSectTask(), "không bỏ được việc");
            }
            Assert.Fail("gieo 300 lần không ra việc loại " + kind); return null;
        }
        static void GoEnvoy(Game g)
        {
            var e = g.SectEnvoy(); Assert.IsNotNull(e, "thành không có sứ giả môn phái");
            if (g.Map.Def.Id != e.Map) g.Enter(e.Map);
            g.GoNpc(e.Id); Run(g, 3000, () => g.NearEnvoy());
            Assert.IsTrue(g.NearEnvoy(), "không đi tới được " + e.Name);
        }
        /// <summary>Tới bãi của việc rồi hạ quái đúng loại (máu quái ép còn 1 để mỗi đòn một con) cho tới khi đủ số</summary>
        static void Hunt(Game g)
        {
            var t = g.SectTaskNow; var rt = Game.GetMap(t.Map); var cp = rt.Camps.Find(x => x.Mob == t.Mob);
            Assert.IsNotNull(cp, "map " + t.Map + " không có bãi " + t.Mob);
            g.Enter(t.Map, new Pt(cp.X, cp.Y));
            for (int i = 0; i < 40000 && !g.SectTaskReady; i++)
            {
                if (g.Order == null)
                {
                    Actor best = null; double bd = 1e9;
                    foreach (var m in g.Mobs) { if (m.Hp <= 0 || m.Def?.Id != t.Mob) continue; double d = Math.Abs(m.X - g.Player.X) + Math.Abs(m.Y - g.Player.Y); if (d < bd) { bd = d; best = m; } }
                    if (best != null) g.Attack(best.Id);
                }
                foreach (var m in g.Mobs) if (m.Hp > 1 && m.Def?.Id == t.Mob) m.Hp = 1;
                // Người thử không được chết giữa chừng (nhân vật cấp cao mặc đồ Tân Thủ): giữ máu thật dày
                g.Player.St.HpMax = 1e9; g.Player.Hp = 1e9; g.Tick(0.05); g.Events.Clear();
            }
            Assert.IsFalse(g.Dead, "người thử chết khi đang săn");
        }

        [Test]
        public void ChuaNhapMonThiKhongCoViec()
        {
            var c = Chars.SimChar("Tân Thủ", BotConfig.DefaultBot(), "tho"); var g = new Game(c, 5);
            g.GoNpc("sugia"); Run(g, 600, () => g.NearEnvoy()); c.Lvl = 30;
            Assert.IsTrue(g.NearEnvoy() && !g.SectTaskOpen && !g.CanAcceptSectTask() && !g.AcceptSectTask(), "Tân Thủ nhận được việc sư môn");
            Assert.IsNull(g.SectTaskNow); Assert.IsNull(g.SectTaskWhere(), "Tân Thủ có nơi cần tới của việc sư môn");
            Assert.IsTrue(g.JoinSect("ngami"), "không bái sư được");
            Assert.IsTrue(g.SectTaskOpen && g.CanAcceptSectTask(), "đã nhập môn mà chưa có việc sư môn");
            Assert.AreEqual("!", g.NpcMark("sugia"), "sứ giả chưa hiện dấu có việc");
            Assert.AreEqual(Economy.SUMON_DAILY, g.SectTaskLeft, "số việc còn lại trong ngày");
            // Mỗi thành có một sứ giả môn phái đứng ở chỗ su_gia
            foreach (var id in new[] { "bienkinh", "thanhdo", "tuyenchau" })
            {
                var e = World.NpcOfRole(id, SectTasks.ROLE);
                Assert.IsTrue(e != null && e.Spot == "su_gia" && g.SectEnvoy(id) == e, "thiếu sứ giả môn phái ở " + id);
            }
            Assert.AreEqual("sugia", g.SectEnvoy("lacha")?.Id, "sứ giả của Lạc Hà Trấn");
        }

        [Test]
        public void HaQuaiRoiTra()
        {
            var g = Joined(11, "thieulam", 12); var c = g.C; var t = Want(g, "kill");
            var m = World.MAP[t.Map]; var cp = m.Camps.Find(x => x.Mob == t.Mob);
            Assert.IsTrue(cp != null && World.HubOf(t.Map) == "lacha", "bãi không thuộc các map quanh Lạc Hà Trấn: " + t.Map);
            Assert.IsTrue(m.Camps.Exists(x => x.Mob == t.Mob && x.Lvl <= c.Lvl + Economy.SUMON_OVER && x.Lvl >= c.Lvl - Economy.SUMON_BELOW), "bãi không hợp cấp");
            Assert.IsTrue(t.Need >= Economy.SUMON_KILL_MIN && t.Need <= Economy.SUMON_KILL_MAX && t.N == 0 && t.Hub == "lacha", "số cần hoặc thành nhận sai");
            Assert.IsFalse(g.AcceptSectTask(), "nhận được việc thứ hai khi đang có việc");
            Assert.IsFalse(g.TurnInSectTask(), "trả được việc chưa đủ số");
            // Sứ giả Tịch Phong còn giao nhiệm vụ cốt truyện, nên dấu '!' của việc đó vẫn hiện; hết việc khác thì không còn dấu
            Assert.AreEqual(g.Offers("sugia").Count > 0 ? "!" : "", g.NpcMark("sugia"), "đang làm dở mà sứ giả vẫn hiện dấu việc sư môn");
            StringAssert.Contains(World.MOBS[t.Mob].Name, g.SectTaskLabel()); StringAssert.Contains(World.MOBS[t.Mob].Name, g.SectTaskSay());
            Assert.AreEqual(t.Map, g.SectTaskWhere().Map, "nơi cần tới");
            Hunt(g);
            Assert.IsTrue(g.SectTaskReady && t.N == t.Need, $"hạ quái không đủ số ({t.N}/{t.Need})");
            Assert.AreEqual("sugia", g.SectTaskWhere().Npc, "xong việc thì nơi cần tới là sứ giả");
            Assert.IsFalse(g.TurnInSectTask(), "trả được việc khi không đứng cạnh sứ giả");
            GoEnvoy(g); Assert.AreEqual("?", g.NpcMark("sugia"), "sứ giả chưa hiện dấu trả việc");
            double lv = c.Lvl, xp = c.Xp, money = c.Money, tq0 = g.TqHave(); var r = g.SectTaskReward(); double rev = g.Rev;
            Assert.AreEqual(Economy.SumonXp(lv, c.Rebirth, false), r.Xp, "kinh nghiệm thưởng");
            Assert.AreEqual(Economy.SUMON_MONEY + Economy.SUMON_MONEY_LVL * lv, r.Money, "tiền thưởng");
            Assert.IsTrue(g.TurnInSectTask(), "không trả được việc đã đủ số");
            Assert.IsTrue(c.Money == money + r.Money && g.Sumon.Pts == Economy.SUMON_PTS && (c.Lvl > lv || c.Xp == xp + r.Xp), "thưởng chưa vào nhân vật");
            Assert.IsTrue(g.SectTaskNow == null && g.Sumon.Today == 1 && g.Sumon.Streak == 1 && g.Sumon.Done == 1 && g.Rev > rev, "bộ đếm sau khi trả");
            Assert.AreEqual(tq0 + 1, g.TqHave(), "mỗi việc 1 Túi Quà Võ Lâm (chủ dự án chốt 30/12/2026)");
        }

        [Test]
        public void ThuVatPhamRoiTra()
        {
            var g = Joined(12, "ngudoc", 14); var t = Want(g, "collect");
            Assert.IsTrue(!string.IsNullOrEmpty(t.Item) && t.Item == SectTasks.ItemOf(World.MOBS[t.Mob]), "tên vật phẩm");
            Assert.IsTrue(t.Need >= Economy.SUMON_COLLECT_MIN && t.Need <= Economy.SUMON_COLLECT_MAX, "số vật phải thu");
            StringAssert.Contains(t.Item, g.SectTaskLabel()); StringAssert.Contains(t.Item, g.SectTaskSay());
            double kills = g.C.Stat.Kills; Hunt(g);
            Assert.IsTrue(g.SectTaskReady, $"thu không đủ vật ({t.N}/{t.Need})");
            Assert.GreaterOrEqual(g.C.Stat.Kills - kills, t.Need, "số quái hạ ít hơn số vật thu");
            GoEnvoy(g); Assert.IsTrue(g.TurnInSectTask(), "không trả được việc thu vật phẩm");
            Assert.AreEqual(1, g.Sumon.Done);
        }

        [Test]
        public void DuaThuSangThanhKhacRoiTraOThanhDo()
        {
            var g = Joined(13, "duongmon", 15); var t = Want(g, "talk"); var n = World.Npc(t.Npc);
            Assert.IsTrue(n != null && World.IsTown(n.Map) && n.Map != "lacha" && t.Map == n.Map && t.Need == 1, "người nhận thư phải ở thành khác");
            Assert.IsFalse(g.TalkWaiting(n.Id) && g.NearNpc(n.Id), "chưa tới nơi mà đã đứng cạnh người nhận");
            Assert.AreEqual("", g.Talk(n.Id), "đưa được thư khi không ở cạnh người nhận");
            var w = g.SectTaskWhere(); Assert.IsTrue(w.Map == n.Map && w.Npc == n.Id, "nơi cần tới của việc đưa thư");
            g.Enter(n.Map); g.GoNpc(n.Id); Run(g, 3000, () => g.NearNpc(n.Id));
            Assert.IsTrue(g.NearNpc(n.Id), "không đi tới được " + n.Name + " ở " + n.Map);
            Assert.IsTrue(g.TalkWaiting(n.Id) && g.NpcMark(n.Id) == "?", "người nhận thư chưa hiện dấu");
            Assert.AreEqual(SectTasks.TALK_REPLY, g.Talk(n.Id), "lời người nhận thư");
            Assert.IsTrue(g.SectTaskReady && !g.TalkWaiting(n.Id), "đưa thư xong mà việc chưa đủ");
            // Trả ở sứ giả của thành đang đứng, không phải thành đã nhận
            GoEnvoy(g); Assert.AreNotEqual("lacha", g.Map.Def.Id);
            Assert.AreEqual("?", g.NpcMark(g.SectEnvoy().Id));
            Assert.IsTrue(g.TurnInSectTask(), "không trả được việc ở sứ giả thành khác");
            // Nhận tiếp ở thành này: việc hạ quái, thu vật phẩm lấy bãi hợp cấp
            var t2 = Want(g, "kill"); Assert.AreEqual(g.Map.Def.Id, t2.Hub, "thành nhận việc");
            Assert.IsTrue(World.MAP[t2.Map].Camps.Exists(x => x.Mob == t2.Mob && x.Lvl <= g.C.Lvl + Economy.SUMON_OVER), "bãi quá cấp");
        }

        [Test]
        public void ViecThuMuoiKhepVong()
        {
            var g = Joined(14, "ngami", 20); var c = g.C; var s = g.Sumon;
            for (int i = 1; i <= (int)Economy.SUMON_ROUND; i++)
            {
                Assert.IsTrue(g.AcceptSectTask()); g.SectTaskNow.N = g.SectTaskNow.Need;
                var r = g.SectTaskReward(); double pts = s.Pts, lv = c.Lvl, lst = c.LsT; bool last = i == (int)Economy.SUMON_ROUND;
                Assert.AreEqual(last, r.Round, "việc thứ " + i);
                Assert.AreEqual(Economy.SumonXp(lv, c.Rebirth, last), r.Xp, "kinh nghiệm việc thứ " + i);
                Assert.IsTrue(g.TurnInSectTask());
                Assert.AreEqual(lst + (last ? Economy.SUMON_ROUND_LST : 0), c.LsT, "khép vòng thêm 1 linh thạch, việc thứ " + i);
                Assert.AreEqual(pts + Economy.SUMON_PTS + (last ? Economy.SUMON_ROUND_PTS : 0), s.Pts, "điểm sư môn việc thứ " + i);
                Assert.AreEqual(last ? 0 : i, s.Streak, "chuỗi sau việc thứ " + i);
            }
            Assert.IsTrue(s.Rounds == 1 && s.Done == Economy.SUMON_ROUND && s.Today == Economy.SUMON_ROUND, "số vòng, số việc");
            Assert.AreEqual(Economy.SUMON_ROUND * Economy.SUMON_PTS + Economy.SUMON_ROUND_PTS, s.Pts, "tổng điểm sau một vòng");
        }

        [Test]
        public void KinhNghiemSuMonTheoCap()
        {
            // Tới cấp 60: 4% một cấp, không dưới 20.000; trên cấp 60: 3% một cấp cộng 500 × cấp (chủ dự án 25/12/2026)
            // Chủ dự án 28/12/2026: mọi việc nhân 3 kinh nghiệm
            Assert.AreEqual(60000, Economy.SumonXp(10, 0, false), "4% của 41.265 dưới mức tối thiểu, nhân 3");
            Assert.AreEqual(180000, Economy.SumonXp(10, 0, true), "việc khép vòng gấp 3, nhân 3");
            Assert.AreEqual(Js.Round(World.XpNeed(40) * 0.04 * 3), Economy.SumonXp(40, 0, false));
            Assert.AreEqual(Js.Round(World.XpNeed(60) * 0.04 * 3), Economy.SumonXp(60, 0, false), "cấp 60 vẫn tính 4%");
            Assert.AreEqual(Js.Round((World.XpNeed(61) * 0.03 + 500 * 61) * 3), Economy.SumonXp(61, 0, false));
            Assert.AreEqual(Js.Round((World.XpNeed(100) * 0.03 + 500 * 100) * 3 * 3), Economy.SumonXp(100, 0, true));
        }

        [Test]
        public void TranMoiNgayVaQuaNgay()
        {
            var g = Joined(15, "thieulam", 20); var c = g.C; var s = g.Sumon; g.Tick(0.05);
            for (int i = 0; i < (int)Economy.SUMON_DAILY; i++) { Assert.IsTrue(g.AcceptSectTask(), "việc thứ " + (i + 1)); g.SectTaskNow.N = g.SectTaskNow.Need; Assert.IsTrue(g.TurnInSectTask()); }
            Assert.IsTrue(s.Today == Economy.SUMON_DAILY && g.SectTaskLeft == 0 && !g.CanAcceptSectTask() && !g.AcceptSectTask(), "nhận được việc quá trần trong ngày");
            Assert.AreEqual(g.Offers("sugia").Count > 0 ? "!" : "", g.NpcMark("sugia"), "hết lượt mà sứ giả vẫn hiện dấu việc sư môn");
            g.Enter("bienkinh"); Assert.AreEqual("", g.NpcMark("bk_sugia"), "hết lượt mà sứ giả Biện Kinh vẫn hiện dấu"); g.Enter("lacha"); GoEnvoy(g);
            // Gần hết ngày vẫn chưa mở lại; qua nửa đêm GMT+7 (theo đồng hồ của nhân vật) thì bộ đếm về 0, chuỗi và điểm giữ nguyên
            double day = Economy.DayOf(c.Epoch), streak = s.Streak, pts = s.Pts;
            c.Epoch = (day + 1) * 86400e3 - Economy.TZ_OFFSET_H * 3600e3 - 1000; g.Tick(0.05);
            Assert.IsFalse(g.AcceptSectTask(), "chưa qua ngày mà đã mở lại");
            c.Epoch += 2000; g.Tick(0.05);
            Assert.IsTrue(Economy.DayOf(c.Epoch) == day + 1 && s.Today == 0 && s.Day == day + 1 && g.SectTaskLeft == Economy.SUMON_DAILY, "qua ngày mà bộ đếm chưa về 0");
            Assert.IsTrue(s.Streak == streak && s.Pts == pts && s.Rounds == 2, "qua ngày làm mất chuỗi hoặc điểm");
            Assert.AreEqual("!", g.NpcMark("bk_sugia"), "qua ngày mà sứ giả Biện Kinh chưa hiện dấu có việc"); Assert.IsTrue(g.AcceptSectTask(), "qua ngày mà không nhận được việc");
            Assert.AreEqual("", g.NpcMark("bk_sugia"), "đang làm dở mà sứ giả Biện Kinh vẫn hiện dấu");
        }

        [Test]
        public void BoViecThiMatChuoi()
        {
            var g = Joined(16, "vodang", 18); var s = g.Sumon;
            Assert.IsFalse(g.AbandonSectTask(), "bỏ được khi chưa có việc");
            for (int i = 0; i < 3; i++) { Assert.IsTrue(g.AcceptSectTask()); g.SectTaskNow.N = g.SectTaskNow.Need; Assert.IsTrue(g.TurnInSectTask()); }
            Assert.AreEqual(3, s.Streak); Assert.IsTrue(g.AcceptSectTask()); double rev = g.Rev, pts = s.Pts;
            Assert.IsTrue(g.AbandonSectTask(), "không bỏ được việc đang làm");
            Assert.IsTrue(g.SectTaskNow == null && s.Streak == 0 && s.Today == 3 && s.Done == 3 && s.Pts == pts && g.Rev > rev, "bỏ việc phải về chuỗi 0, không mất lượt, không mất điểm");
            Assert.IsTrue(g.AcceptSectTask(), "bỏ xong không nhận lại được");
        }

        [Test]
        public void GieoViecTatDinh()
        {
            List<string> roll(double seed)
            {
                var g = Joined(seed, "thieulam", 25); var l = new List<string>();
                for (int i = 0; i < 40; i++) { Assert.IsTrue(g.AcceptSectTask()); var t = g.SectTaskNow; l.Add(t.Kind + "|" + t.Map + "|" + t.Mob + "|" + t.Npc + "|" + t.Item + "|" + t.Need); g.AbandonSectTask(); }
                return l;
            }
            var a = roll(77); var b = roll(77); var d = roll(78);
            CollectionAssert.AreEqual(a, b, "cùng hạt giống mà chuỗi việc khác nhau");
            CollectionAssert.AreNotEqual(a, d, "khác hạt giống mà chuỗi việc giống hệt");
            foreach (var k in new[] { "kill", "collect", "talk" }) Assert.IsTrue(a.Exists(x => x.StartsWith(k + "|", StringComparison.Ordinal)), "40 lần gieo không có việc loại " + k);
            // Hạ quái không làm lệch chuỗi việc: vật rơi dùng RNG riêng
            var g2 = Joined(77, "thieulam", 25); var t2 = Want(g2, "collect"); int at = a.FindIndex(x => x.StartsWith("collect|", StringComparison.Ordinal));
            Hunt(g2); Assert.IsTrue(g2.SectTaskReady, $"thu không đủ vật ở {t2.Map}, {t2.Mob}: {t2.N}/{t2.Need}, đã hạ {g2.C.Stat.Kills}"); g2.AbandonSectTask();
            GoEnvoy(g2); Assert.IsTrue(g2.AcceptSectTask(), "về lại sứ giả mà không nhận được việc"); var n = g2.SectTaskNow;
            Assert.AreEqual(a[at + 1], n.Kind + "|" + n.Map + "|" + n.Mob + "|" + n.Npc + "|" + n.Item + "|" + n.Need, "số quái đã hạ làm lệch chuỗi việc");
        }

        [Test]
        public void LoiTheoPhaiVaTenVatPham()
        {
            foreach (var s in Skills.JOINABLE)
            {
                var l = SectTasks.LINES[s]; Assert.IsNotNull(l, "thiếu lời sư môn của phái " + s);
                foreach (var x in new[] { l.Kill, l.Collect, l.Talk, l.Done }) Assert.IsFalse(string.IsNullOrEmpty(x), "lời trống ở phái " + s);
                Assert.IsTrue(l.Kill.Contains("{n}") && l.Kill.Contains("{mob}") && l.Collect.Contains("{item}") && l.Talk.Contains("{npc}"), "lời thiếu chỗ trống ở phái " + s);
            }
            foreach (var kv in World.MOBS) Assert.IsFalse(string.IsNullOrEmpty(SectTasks.ItemOf(kv.Value)), "quái không có tên vật phẩm: " + kv.Key);
            Assert.AreEqual("Tơ nhện", SectTasks.ItemOf(new MobDef { Name = "Vật lạ", Look = new Look { Body = "spider" } }));
            Assert.AreEqual("Nanh sói", SectTasks.ItemOf(new MobDef { Name = "Sói xám", Look = new Look { Body = "beast" } }));
            Assert.AreEqual("Lệnh bài sơn tặc", SectTasks.ItemOf(new MobDef { Name = "Sơn tặc", Look = new Look { Body = "human" } }));
        }

        [Test]
        public void SaveDiVeVaMigrate()
        {
            // Đi về: việc đang làm, điểm, chuỗi, bộ đếm ngày giữ nguyên; tên trường camelCase như phần còn lại của save
            var g = Joined(21, "thieulam", 16); var t = Want(g, "kill"); t.N = 3; var s = g.Sumon; s.Pts = 120; s.Spend = 90; s.Streak = 4; s.Today = 7; s.Rounds = 2; s.Done = 24; s.Day = Economy.DayOf(g.C.Epoch);
            var js = SaveFile.Serialize(g.C);
            StringAssert.Contains("\"sumon\":{\"pts\":120,\"spend\":90,\"task\":{\"on\":true,\"kind\":\"kill\",\"map\":\"" + t.Map + "\",\"mob\":\"" + t.Mob + "\",\"npc\":\"\",\"item\":\"\",\"hub\":\"lacha\",\"need\":" + Js.Num(t.Need) + ",\"n\":3}", js);
            StringAssert.Contains("\"sectJobs\":true", js);
            var c2 = SaveFile.Parse(js, NOW); Assert.IsNotNull(c2, "save bản 12 không nạp được");
            Assert.AreEqual(js, SaveFile.Serialize(c2), "đi về làm đổi dữ liệu");
            var g2 = new Game(c2, 21); Assert.IsTrue(g2.SectTaskNow != null && g2.SectTaskNow.N == 3 && g2.Sumon.Streak == 4 && g2.Sumon.Pts == 120 && g2.SectTaskLabel() == g.SectTaskLabel(), "nạp lại mất việc đang làm");

            // Bản 11 (chưa có sumon) lên bản 12: trạng thái trống, auto mặc định bật việc sư môn
            var old = JObject.Parse(js); old.Remove("sumon"); old["v"] = 11; ((JObject)old["bot"]).Remove("sectJobs");
            var c3 = SaveFile.Parse(old.ToString(Newtonsoft.Json.Formatting.None), NOW); Assert.IsNotNull(c3, "save bản 11 không nạp được");
            Assert.AreEqual(Chars.SAVE_V, c3.V);
            Assert.IsTrue(c3.Sumon != null && c3.Sumon.Task != null && !c3.Sumon.Task.On && c3.Sumon.Pts == 0 && c3.Sumon.Today == 0 && c3.Sumon.Streak == 0 && c3.Sumon.Done == 0, "save cũ phải bắt đầu với việc sư môn trống");
            Assert.IsTrue(c3.Bot.SectJobs, "save cũ chưa có công tắc thì mặc định bật");
            Assert.IsTrue(new Game(c3, 3).CanAcceptSectTask(), "save cũ đã nhập môn mà không nhận được việc");

            // Dữ liệu dị dạng không làm hỏng cả save: sai kiểu về trống, việc thiếu đích coi như chưa nhận
            string[] bad =
            {
                "\"abc\"", "null", "[1,2]", "{}", "{\"pts\":\"x\",\"task\":5,\"today\":-3,\"streak\":null}",
                "{\"pts\":30,\"task\":{\"on\":true,\"kind\":\"kill\",\"map\":\"khongco\",\"mob\":\"khongco\",\"need\":5,\"n\":1}}",
                "{\"pts\":30,\"task\":{\"on\":\"yes\",\"kind\":7,\"need\":\"nhiều\"}}", "{\"pts\":30,\"task\":{\"on\":true,\"kind\":\"talk\",\"npc\":\"khongco\",\"need\":1}}",
            };
            foreach (var b in bad)
            {
                var o = JObject.Parse(js); o["sumon"] = JToken.Parse(b);
                var c4 = SaveFile.Parse(o.ToString(Newtonsoft.Json.Formatting.None), NOW);
                Assert.IsTrue(c4 != null && c4.Sumon?.Task != null && !c4.Sumon.Task.On && c4.Sumon.Today == 0, "sumon dị dạng làm hỏng save: " + b);
                var g4 = new Game(c4, 4); g4.Tick(0.05); Assert.IsNull(g4.SectTaskNow);
            }
            var keep = JObject.Parse(js); keep["sumon"] = JToken.Parse("{\"pts\":30,\"task\":{\"on\":true,\"kind\":\"talk\",\"npc\":\"khongco\",\"need\":1}}");
            Assert.AreEqual(30, SaveFile.Parse(keep.ToString(Newtonsoft.Json.Formatting.None), NOW).Sumon.Pts, "điểm sư môn hợp lệ phải giữ");
            // Save rất cũ (bản 1) đi hết chuỗi migrate cũng có trạng thái trống
            var v1 = SaveFile.Parse("{\"v\":1,\"name\":\"Cũ\",\"sect\":\"thieulam\",\"lvl\":30,\"xp\":0,\"gold\":5,\"iron\":0,\"attr\":{},\"attrPts\":0,\"skills\":{},\"skillPts\":0,\"equip\":{},\"bag\":[],\"hpPot\":1,\"mpPot\":1,\"map\":\"lacha\",\"x\":36,\"y\":36,\"nextId\":1,\"quest\":{\"idx\":0,\"on\":false,\"n\":0},\"bounty\":{\"on\":false,\"map\":\"\",\"mob\":\"\",\"need\":0,\"n\":0,\"done\":0},\"bossAt\":{},\"stat\":{\"kills\":0,\"deaths\":0,\"time\":0,\"bosses\":0,\"botTime\":0},\"bot\":{},\"botOn\":false,\"seen\":0,\"clock\":0}", NOW);
            Assert.IsTrue(v1 != null && v1.V == Chars.SAVE_V && v1.Sumon != null && !v1.Sumon.Task.On, "save bản 1 không có trạng thái sư môn trống");
        }

        [Test]
        public void AutoTuLamViecSuMon()
        {
            // Auto nhận việc ngay khi đang ở thành, làm xen với nhiệm vụ, về trả ở sứ giả; tắt công tắc thì không đụng tới. Phái mặc định:
            // từ khi auto cộng tiềm năng theo chính, phụ của nhánh (24/12/2026), Đường Môn (Thân pháp chính) với hạt 42 đánh chậm, bị bãi Phỉ
            // cung thủ giữ chân ở bước "Bó tên tẩm độc" quá 3 giờ, không phải lỗi của luồng sư môn. Từ khi đòn thường của Võ Tông thành Thất Bảo
            // Quyền Pháp đơn mục tiêu như JX2 (24/12/2026) Thiếu Lâm cũng chậm ở bãi đó, nên thử bằng Dương Gia (nhánh nhanh nhất trong sim).
            // Từ khi có thọ thương theo server (25/12/2026: trúng đòn có lúc khựng, chiêu đang niệm bị ngắt) auto chậm hơn (hạt 42 cần 4,01 giờ): cho 5 giờ
            var g = Joined(42, "duonggia", 10); var b = new LacKiem.Bot.Bot(g); b.Start(); int stuck = 0;
            for (int i = 0; i < 72000 * 5 && g.Sumon.Done < 3; i++)
            {
                g.Tick(0.05); b.Tick(0.05);
                foreach (var e in g.Events) { b.OnEvent(e); if (e is LogEvent l && l.Text.StartsWith("Bị kẹt", StringComparison.Ordinal)) stuck++; }
                g.Events.Clear();
            }
            Assert.GreaterOrEqual(g.Sumon.Done, 3, "auto chạy 5 giờ mà chưa trả đủ 3 việc sư môn (đang: " + b.Status + ")");
            Assert.AreEqual(0, stuck, "auto bị kẹt khi làm việc sư môn");
            var g2 = Joined(42, "duongmon", 10); g2.C.Bot.SectJobs = false; var b2 = new LacKiem.Bot.Bot(g2); b2.Start();
            for (int i = 0; i < 72000 / 2; i++) { g2.Tick(0.05); b2.Tick(0.05); foreach (var e in g2.Events) b2.OnEvent(e); g2.Events.Clear(); }
            Assert.IsTrue(g2.SectTaskNow == null && g2.Sumon.Done == 0, "tắt công tắc mà auto vẫn nhận việc sư môn");
        }

        [Test]
        public void AutoRiengSuMonLamMotVongRoiDung()
        {
            // Nút Bắt đầu ở dòng sư môn của bảng theo dõi (Bot.SectRun, chủ dự án 27/12/2026): Tân Thủ không bắt đầu được; bật việc sư môn thì
            // tắt truy nã và ngược lại; tự di chuyển thì dừng; còn đúng một vòng (10 việc) trong ngày thì auto nhận, làm, trả đủ 10 việc liên
            // tiếp (khép vòng) rồi tự dừng vì hết lượt. Nhân vật thử nhanh Dương Gia như test tự làm truy nã
            var c0 = Chars.SimChar("Tân Thủ", BotConfig.DefaultBot(), "tho"); c0.Bot.AutoQuest = false; var g0 = new Game(c0, 5); c0.Lvl = 30;
            var b0 = new LacKiem.Bot.Bot(g0);
            Assert.IsNotNull(b0.StartSect(), "Tân Thủ bắt đầu được tự làm việc sư môn"); Assert.IsFalse(b0.On || b0.SectRun);

            var c = Chars.SimChar("Đệ tử", BotConfig.DefaultBot(), "tho"); c.Bot.AutoQuest = false; var g = new Game(c, 7);
            c.Lvl = 20; Assert.IsTrue(g.TestBoost("duonggia")); c.Lvl = 20; g.Refresh();
            var b = new LacKiem.Bot.Bot(g);
            Assert.IsNull(b.StartHunt()); Assert.IsTrue(b.Hunt);
            Assert.IsNull(b.StartSect()); Assert.IsTrue(b.On && b.SectRun && !b.Hunt, "bật việc sư môn mà truy nã chưa tắt");
            Assert.IsNull(b.StartHunt()); Assert.IsTrue(b.On && b.Hunt && !b.SectRun, "bật truy nã mà việc sư môn chưa tắt");
            Assert.IsNull(b.StartSect()); b.Moved(); Assert.IsFalse(b.SectRun || b.On || b.Hunt, "tự di chuyển mà chưa dừng việc sư môn");
            var s = g.Sumon; s.Day = Economy.DayOf(c.Epoch); s.Today = Economy.SUMON_DAILY - Economy.SUMON_ROUND; double r0 = s.Rounds, d0 = s.Done;
            g.Events.Clear();
            Assert.IsNull(b.StartSect()); Assert.IsTrue(b.On && b.SectRun);
            int stuck = 0; string stop = null;
            for (int i = 0; i < 72000 * 3 && b.SectRun; i++)
            {
                g.Tick(0.05); b.Tick(0.05);
                foreach (var e in g.Events)
                {
                    b.OnEvent(e);
                    if (!(e is LogEvent l)) continue;
                    if (l.Text.StartsWith("Bị kẹt", StringComparison.Ordinal)) stuck++;
                    if (l.Text.IndexOf("dừng việc sư môn", StringComparison.OrdinalIgnoreCase) >= 0) stop = l.Text;
                }
                g.Events.Clear();
            }
            Assert.IsFalse(b.SectRun || b.On, "chạy 3 giờ mà auto chưa tự dừng (đang: " + b.Status + ", hôm nay " + s.Today + " việc)");
            Assert.AreEqual(Economy.SUMON_DAILY, s.Today, "dừng trước khi hết lượt: " + stop);
            Assert.AreEqual(d0 + Economy.SUMON_ROUND, s.Done, "số việc đã trả");
            Assert.AreEqual(r0 + 1, s.Rounds, "trả 10 việc liên tiếp mà không khép vòng");
            Assert.AreEqual("Hôm nay đã trả đủ " + Js.Grp(Economy.SUMON_DAILY) + " việc sư môn. Dừng việc sư môn.", stop);
            Assert.LessOrEqual(stuck, 1, "auto bị kẹt khi tự làm việc sư môn");
            Assert.IsNotNull(b.StartSect(), "hết lượt mà vẫn bắt đầu được"); Assert.IsFalse(b.On);
        }
    }
}
