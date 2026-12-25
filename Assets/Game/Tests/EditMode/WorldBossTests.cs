// Boss thế giới (Data/WorldBoss.cs, WorldBossGen.cs; docs/thiet-ke/boss-the-gioi.md; chủ dự án chốt 25/12/2026)
using System;
using System.Collections.Generic;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class WorldBossTests
    {
        /// <summary>Mốc ms UTC của giờ GMT+7</summary>
        static double At(int y, int mo, int d, int h, int mi, int s = 0) => new DateTimeOffset(y, mo, d, h, mi, s, TimeSpan.FromHours(7)).ToUnixTimeMilliseconds();

        /* ---------------- Vòng B1: dữ liệu ---------------- */

        [Test]
        public void BonBossNamChoRa()
        {
            Assert.AreEqual(4, WorldBoss.BOSSES.Length);
            var maps = new HashSet<string>();
            foreach (var b in WorldBoss.BOSSES)
            {
                Assert.IsTrue(maps.Add(b.Map), b.Name + ": mỗi boss một map");
                Assert.AreEqual(5, b.PosCount, b.Name + ": năm chỗ ra như wb_define.lua");
                Assert.IsTrue(World.MAP.Has(b.Map), b.Name + ": map có trong game");
                Assert.AreEqual(b.Id, b.Mob.Id); Assert.AreEqual(b.Name, b.Mob.Name);
                // AI 2 của server (phản công bị động), không kinh nghiệm khi giết, model JX2 đã nhập
                Assert.AreEqual(0, b.Mob.Aggro, b.Name + ": phản công bị động");
                Assert.AreEqual(0, b.Mob.Xp, b.Name + ": không cho kinh nghiệm khi giết");
                Assert.IsTrue(b.Mob.Boss == true);
                StringAssert.StartsWith(Jx2Npcs.MODEL + "passby_", b.Mob.Look.Model);
                Assert.IsFalse(string.IsNullOrEmpty(b.Info));
                // Chỗ ra đi được và đi tới được từ điểm vào của map game
                var m = Game.GetMap(b.Map);
                for (int i = 0; i < b.PosCount; i++)
                {
                    var p = new Pt(b.Pos[i * 2], b.Pos[i * 2 + 1]);
                    Assert.IsFalse(PathFind.Blocked(m, p.X, p.Y), $"{b.Name}: chỗ ra {i} bị chặn");
                    Assert.Greater(PathFind.FindPath(m, m.Entry, p).Count, 0, $"{b.Name}: chỗ ra {i} không đi tới được từ điểm vào");
                }
            }
            Assert.AreEqual(new[] { "jx102", "jx508", "jx401", "jx151" }, Array.ConvertAll(WorldBoss.BOSSES, b => b.Map));
        }

        [Test]
        public void BangThuong()
        {
            Assert.AreEqual(100000, WorldBoss.SumW(WorldBoss.SMALL), "hộp nhỏ: tổng trọng số như wb_SmallBoxAward");
            Assert.AreEqual(1000, WorldBoss.SumW(WorldBoss.BIG), "rương vàng: tổng trọng số như wb_BigBoxAward");
            var all = new List<WbAward>(WorldBoss.SMALL); all.AddRange(WorldBoss.BIG); all.AddRange(WorldBoss.KILL); all.Add(WorldBoss.BIG_FIXED);
            foreach (var a in all)
            {
                Assert.IsNotNull(ItemLooks.Goods(a.Goods), a.Goods + ": món phải có thẻ");
                Assert.Greater(a.N, 0, a.Goods);
            }
            // Lưu Kim 5% (khóa, báo toàn server) ở hộp nhỏ; Thiên Văn Thạch ở thưởng hạ boss
            var lk = Array.Find(WorldBoss.SMALL, a => a.Goods == VanSuc.LUU_KIM);
            Assert.IsTrue(lk != null && lk.W == 5000 && lk.Locked && lk.News);
            Assert.IsNotNull(Array.Find(WorldBoss.KILL, a => a.Goods == VanSuc.THIEN_VAN));
            // Rút theo trọng số: hai đầu khoảng
            Assert.AreEqual(WorldBoss.SMALL[0], WorldBoss.Roll(WorldBoss.SMALL, 0));
            Assert.AreEqual(WorldBoss.SMALL[WorldBoss.SMALL.Length - 1], WorldBoss.Roll(WorldBoss.SMALL, 0.999999999));
        }

        [Test]
        public void MonMoi()
        {
            var names = new HashSet<string>(); var arts = new HashSet<string>();
            foreach (var kv in ItemLooks.GOODS_LOOKS) { names.Add(kv.Value.Name); arts.Add(kv.Value.Art); }
            foreach (var kv in WorldBoss.GOODS)
            {
                var d = kv.Value;
                Assert.IsNull(ItemLooks.GOODS_LOOKS[kv.Key], kv.Key + ": trùng id món sẵn có");
                Assert.IsTrue(names.Add(d.Name), d.Name + ": trùng tên món khác");
                Assert.IsTrue(Jx2Goods.Cell(d.Art) >= 31 && arts.Add(d.Art), d.Name + ": ô icon riêng từ 31 trở đi");
                Assert.IsTrue(d.Desc.EndsWith(".") && !string.IsNullOrEmpty(d.Kind) && d.Quality >= 0 && d.Quality <= 4, d.Name);
                Assert.Greater(WorldBoss.SELL[kv.Key], 0, d.Name + ": có giá bán");
                Assert.AreSame(d, ItemLooks.Goods(kv.Key), d.Name + ": ItemLooks.Goods tra được");
            }
            // Ô liền nhau từ 31 theo thứ tự khối boss thế giới của gen_goods.py
            Assert.AreEqual(11, WorldBoss.GOODS.Count);
            int cell = 31; foreach (var kv in WorldBoss.GOODS) Assert.AreEqual(cell++, Jx2Goods.Cell(kv.Value.Art), kv.Key);
            // Túi đồ thấy món mới, cả phần khóa
            var mats = new JsMap<double>(); mats["vay_ky_lan"] = 1; mats[Shops.MatKey("co_kim_thach", true)] = 2;
            CollectionAssert.AreEquivalent(new[] { "vay_ky_lan", "co_kim_thach" }, WorldBoss.BagOwned(mats));
        }

        [Test]
        public void LichVaHatGiong()
        {
            Assert.AreEqual((1970, 1, 1), WorldBoss.Civil(0));
            Assert.AreEqual((2026, 1, 1), WorldBoss.Civil((long)Economy.DayOf(Economy.SIM_EPOCH)));
            Assert.AreEqual((2024, 2, 29), WorldBoss.Civil(19782));
            // Hai đợt mỗi ngày 14 giờ 30 và 21 giờ 30 GMT+7, mỗi đợt 20 phút
            Assert.AreEqual(-1, WorldBoss.SlotAt(At(2026, 12, 25, 14, 29, 59), out _));
            Assert.AreEqual(0, WorldBoss.SlotAt(At(2026, 12, 25, 14, 30), out double s0)); Assert.AreEqual(At(2026, 12, 25, 14, 30), s0);
            Assert.AreEqual(0, WorldBoss.SlotAt(At(2026, 12, 25, 14, 49, 59), out _));
            Assert.AreEqual(-1, WorldBoss.SlotAt(At(2026, 12, 25, 14, 50), out _));
            Assert.AreEqual(1, WorldBoss.SlotAt(At(2026, 12, 25, 21, 40), out double s1)); Assert.AreEqual(At(2026, 12, 25, 21, 30), s1);
            Assert.AreEqual(At(2026, 12, 25, 21, 30), WorldBoss.NextStart(At(2026, 12, 25, 15, 0)));
            Assert.AreEqual(At(2026, 12, 26, 14, 30), WorldBoss.NextStart(At(2026, 12, 25, 22, 0)));
            Assert.AreEqual(At(2026, 12, 25, 14, 30), WorldBoss.NextStart(At(2026, 12, 25, 14, 40)), "đợt đang chạy");
            // Hạt giống như date("%Y%m%d%H") của Relay; cùng hạt giống thì cùng boss, cùng chỗ
            Assert.AreEqual(2026122514, WorldBoss.Seed(s0)); Assert.AreEqual(2026122521, WorldBoss.Seed(s1));
            Assert.AreEqual(WorldBoss.Pick(2026122514), WorldBoss.Pick(2026122514));
            var seen = new HashSet<int>();
            for (int d = 1; d <= 28; d++)
                for (int h = 14; h <= 21; h += 7)
                {
                    var (b, p) = WorldBoss.Pick(20270200 + d * 100 + h);
                    Assert.IsTrue(b >= 0 && b < 4 && p >= 0 && p < 5); seen.Add(b);
                }
            Assert.AreEqual(4, seen.Count, "56 đợt phải ra đủ bốn boss");
        }

        /* ---------------- Vòng B2: lịch và trạng thái sự kiện ---------------- */

        const double DT = 0.05;
        static Game NewGame(double epoch, bool on = true)
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 5); g.Events.Clear();
            // Đám đông ảo (vòng B6) tắt để soát luật lịch, thân boss, sổ sát thương riêng; đám đông có test ở WorldBossCrowdTests
            c.Epoch = epoch; g.WbOn = on; g.WbCrowdForce = -1; return g;
        }
        /// <summary>Chạy một nhịp, trả các dòng tin kênh Hệ thống</summary>
        static List<string> Step(Game g)
        {
            g.Tick(DT); var r = new List<string>();
            foreach (var e in g.Events) if (e is LogEvent le && le.Tone == "ht") r.Add(le.Text);
            g.Events.Clear(); return r;
        }

        [Test]
        public void TatThiKhongCo()
        {
            // Sim và test để WbOn tắt: đúng giờ boss ra cũng không có gì, chuỗi ngẫu nhiên không đổi
            var g = NewGame(At(2026, 12, 25, 14, 31), false);
            for (int i = 0; i < 40; i++) Assert.IsEmpty(Step(g));
            Assert.IsNull(g.Wb);
        }

        [Test]
        public void MoDotChayThoat()
        {
            var g = NewGame(At(2026, 12, 25, 14, 29, 59));
            for (int i = 0; i < 10; i++) Step(g);
            Assert.IsNull(g.Wb, "chưa tới 14 giờ 30");
            var news = new List<string>();
            for (int i = 0; i < 20 && g.Wb == null; i++) news.AddRange(Step(g));
            var w = g.Wb; Assert.IsNotNull(w, "14 giờ 30 boss ra");
            var (bi, pi) = WorldBoss.Pick(2026122514);
            Assert.AreSame(WorldBoss.BOSSES[bi], w.Boss); Assert.AreEqual(pi, w.PosIdx);
            Assert.AreEqual(w.Boss.Pos[pi * 2], w.X); Assert.AreEqual(w.Boss.Pos[pi * 2 + 1], w.Y);
            Assert.AreEqual(At(2026, 12, 25, 14, 50), w.End);
            CollectionAssert.Contains(news, WorldBoss.SayAppear(w.Boss, w.Sect)); CollectionAssert.Contains(news, w.Boss.Info);
            Assert.AreEqual(20 * 60, g.WbLeft, 1);
            // Hết 20 phút: chạy thoát, ghi đợt đã xong
            g.C.Epoch = w.End - 10; var esc = Step(g);
            Assert.AreEqual("gone", w.Status); CollectionAssert.Contains(esc, WorldBoss.SayEscape(w.Boss));
            Assert.AreEqual(w.Key, g.C.Mats[Game.WB_DONE]); Assert.AreEqual(0, g.WbLeft);
            Assert.IsNull(g.Wb, "ra khỏi khung giờ thì bỏ đợt");
            // Mở lại game giữa đợt đã xong thì boss không ra lại
            var h = new Game(g.C, 6) { WbCrowdForce = -1 }; h.WbOn = true; g.C.Epoch = At(2026, 12, 25, 14, 40); h.Events.Clear();
            for (int i = 0; i < 5; i++) Assert.IsEmpty(Step(h)); Assert.IsNull(h.Wb);
            // Đợt tối cùng ngày vẫn ra, hạt giống theo giờ 21
            g.C.Epoch = At(2026, 12, 25, 21, 30); Step(h);
            Assert.IsNotNull(h.Wb); Assert.AreSame(WorldBoss.BOSSES[WorldBoss.Pick(2026122521).Boss], h.Wb.Boss);
        }

        [Test]
        public void VangMatChiCoTin()
        {
            // Chạy bù (Away): tin không ra nhật ký lúc đó mà gom lại, người chơi quay về thì báo một lượt
            var g = NewGame(At(2026, 12, 25, 21, 29, 59)); g.Away = true;
            var news = new List<string>();
            for (int i = 0; i < 30; i++) news.AddRange(Step(g));
            Assert.IsEmpty(news); Assert.IsNotNull(g.Wb); Assert.IsTrue(g.Wb.AwayStart);
            g.C.Epoch = g.Wb.End; Step(g); Assert.IsNull(g.Wb);
            g.Away = false; news = Step(g);
            Assert.AreEqual(2, news.Count, "xuất hiện, chạy thoát");
            Assert.IsTrue(news.TrueForAll(s => s.StartsWith("Lúc bạn vắng mặt: ")));
        }

        /* ---------------- Vòng B3: thân boss trên map, sổ sát thương, hạ, chạy thoát ---------------- */

        /// <summary>Nhân vật cấp 60 (Võ Đang) đứng ở map của boss đợt 14 giờ 30 ngày 25/12/2026, vừa qua giờ boss ra</summary>
        static Game OnBossMap(out WbBoss boss)
        {
            var g = NewGame(At(2026, 12, 25, 14, 29, 59));
            Assert.IsTrue(g.TestBoost("vodang")); g.Events.Clear();
            // Boss đánh trả bằng chiêu phái (vòng B3b): người thử mang vô địch để test về sổ, máu, đổi map không phụ thuộc chuyện gục
            g.Player.Buffs.Add(new Buff { Id = "thu_vo_dich", Name = "Thử", T = 1e6, Dur = 1e6, Inv = true, Good = true });
            boss = WorldBoss.BOSSES[WorldBoss.Pick(2026122514).Boss];
            g.Enter(boss.Map); g.Events.Clear();
            for (int i = 0; i < 30; i++) Step(g);
            return g;
        }
        static void Near(Game g, Actor m, double d)
        {
            var p = g.Player; p.X = p.Px = m.X + d; p.Y = p.Py = m.Y; p.Path.Clear();
        }
        static void Run(Game g, double sec) { for (int i = 0; i < sec / DT; i++) Step(g); }

        [Test]
        public void ThanBossChiSoServer()
        {
            var g = OnBossMap(out var boss);
            var w = g.Wb; var m = g.WbBody();
            Assert.IsNotNull(m, "người chơi đứng ở map boss thì boss có thân");
            Assert.IsTrue(g.IsWb(m)); Assert.AreEqual(boss.Mob.Id, m.Def.Id);
            Assert.Less(Math.Abs(m.X - w.X) + Math.Abs(m.Y - w.Y), 2, "đứng ở chỗ ra");
            Assert.AreEqual(90, m.Lvl); Assert.AreEqual(75000000, m.St.HpMax); Assert.AreEqual(75000000, m.Hp);
            Assert.IsTrue(m.St.PatkMin == 2000 && m.St.PatkMax == 4000 && m.St.MatkMin == 2000 && m.St.MatkMax == 4000);
            Assert.IsTrue(m.St.Pdef == 2000 && m.St.Mdef == 2000 && m.St.PdefP == 0.65 && m.St.DodgeR == 120 && m.St.AccR == 9000);
            // Chống bạo kích, bạo thương và Phá Địch, Vô Cụ theo npcs.txt và tzwj_boss.lua (MkMob dựng từ MobDef)
            Assert.IsTrue(m.St.CritDef == 0.5 && m.St.CritDRes == 1 && m.St.PhaDich == 100 && m.St.VoCu == 200);
            // Phản công bị động: đứng cạnh mà không đánh thì boss không nhắm
            Near(g, m, 1.5); Run(g, 3);
            Assert.AreEqual(0, m.Target, "boss không tự đánh"); Assert.AreEqual(75000000, m.Hp);
            // Map khác thì không có thân boss
            var g2 = NewGame(At(2026, 12, 25, 14, 30, 5)); Step(g2);
            Assert.IsNotNull(g2.Wb); if (g2.Map.Def.Id != g2.Wb.Boss.Map) Assert.IsNull(g2.WbBody());
        }

        [Test]
        public void DanhGhiSoRoiMapGiuMau()
        {
            var g = OnBossMap(out var boss); var m = g.WbBody(); Assert.IsNotNull(m);
            Near(g, m, 1.2); g.Attack(m.Id);
            for (int i = 0; i < 400 && !g.WbJoined; i++) Step(g);
            Assert.IsTrue(g.WbJoined, "đánh trúng thì có tên trong sổ");
            Assert.AreEqual(Game.WB_TEAM, g.Wb.Hits["p"].Team); Assert.Greater(g.WbTeamDmg(Game.WB_TEAM), 0);
            Run(g, 1);
            Assert.AreEqual(g.Player.Id, m.Target, "bị đánh thì đánh lại");
            Assert.Less(m.Hp, 75000000);
            // Không về chỗ cũ, không hồi máu: người chơi gục hay bỏ chạy thì boss đứng đó giữ máu
            m.Returning = true; double hp = m.Hp; Step(g);
            Assert.AreNotEqual(true, m.Returning); Assert.LessOrEqual(m.Hp, hp);
            // Rời map: thân mất, đợt giữ máu đã mất; quay lại thì dựng lại đúng máu đó
            g.Stop(); hp = m.Hp; g.Enter("jx100"); Step(g);
            Assert.IsNull(g.WbBody()); Assert.AreEqual(0, g.Wb.ActorId); Assert.AreEqual(hp, g.Wb.Hp, 1e-6);
            g.Enter(boss.Map); Step(g);
            var m2 = g.WbBody(); Assert.IsNotNull(m2); Assert.AreNotEqual(m.Id, m2.Id); Assert.AreEqual(hp, m2.Hp, 1e-6);
            Assert.IsTrue(g.WbJoined, "sổ giữ qua lần đổi map (người chơi đổi id khi vào map)");
        }

        [Test]
        public void HaBossKhongKinhNghiem()
        {
            var g = OnBossMap(out var boss); var m = g.WbBody(); Assert.IsNotNull(m);
            Near(g, m, 1.2); m.Hp = 1; double tvt = g.C.Mats[VanSuc.THIEN_VAN]; int drops = g.Drops.Count;
            g.Attack(m.Id); var news = new List<string>();
            for (int i = 0; i < 400 && g.Wb.Status == "live"; i++) news.AddRange(Step(g));
            var w = g.Wb;
            Assert.AreEqual("dead", w.Status, "đòn cuối hạ boss");
            Assert.AreEqual(g.C.Name, w.Killer); Assert.AreEqual(Game.WB_TEAM, w.KillerTeam);
            CollectionAssert.Contains(news, WorldBoss.SayKilled(boss, g.C.Name));
            // Không kinh nghiệm, không rơi đồ của quái (KillMob); đội ra đòn cuối nhận thưởng hạ boss (vòng B4) thay vào đó
            Assert.AreEqual(tvt + 1, g.C.Mats[VanSuc.THIEN_VAN], "thưởng hạ boss"); Assert.AreEqual(drops, g.Drops.Count, "không rơi đồ");
            Assert.AreEqual(w.Key, g.C.Mats[Game.WB_DONE]); Assert.AreEqual(0, g.WbLeft);
            Run(g, 2); Assert.IsNull(g.WbBody(), "xác boss biến mất");
            // Gán máu 0 trực tiếp (không qua đòn): vẫn kết đợt
            var h = OnBossMap(out _); var hm = h.WbBody(); hm.Hp = 0; Step(h);
            Assert.AreEqual("dead", h.Wb.Status);
        }

        [Test]
        public void ChayThoatVaVangMatThiMatThan()
        {
            var g = OnBossMap(out var boss); var m = g.WbBody(); Assert.IsNotNull(m);
            // Chạy bù: boss không có thân, giữ máu; quay về thì dựng lại
            m.Hp = 1234567; g.Away = true; Step(g);
            Assert.IsNull(g.WbBody()); Assert.IsFalse(g.Mobs.Contains(m)); Assert.AreEqual(1234567, g.Wb.Hp);
            g.Away = false; Step(g); var m2 = g.WbBody(); Assert.IsNotNull(m2); Assert.AreEqual(1234567, m2.Hp);
            // Hết 20 phút: thân biến mất, chạy thoát
            g.C.Epoch = g.Wb.End - 10; var w = g.Wb; var news = Step(g);
            Assert.AreEqual("gone", w.Status); Assert.IsFalse(g.Mobs.Contains(m2)); CollectionAssert.Contains(news, WorldBoss.SayEscape(boss));
        }
    }
}
