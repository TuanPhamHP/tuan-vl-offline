// Thái Nhất Tháp (Data/ThaiNhatThap.cs, Sim/Game.ThaiNhatThap*.cs; research/thai-nhat-thap/tnt_rules.md; docs/thiet-ke/thai-nhat-thap.md)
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
    public class ThaiNhatThapTests
    {
        bool jx2Was;
        [SetUp] public void Jx2() { jx2Was = World.JX2_ONLY; World.JX2_ONLY = true; }
        [TearDown] public void Restore() => World.JX2_ONLY = jx2Was;

        const double DT = 0.05;
        /// <summary>Chạy n nhịp; giữ người chơi, đồng đội đầy máu để kịch bản không bị gục làm lệch</summary>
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
        /// <summary>Ngày GMT+7 là thứ Tư (bản Anh Hùng mở)</summary>
        static void Wednesday(LacKiem.Sim.Char c) { double day = Math.Floor((c.Epoch + 7 * 3600e3) / 86400e3); while (!ThaiNhatThap.HeroDay(day) || ((long)day + 4) % 7 != 3) day++; c.Epoch = day * 86400e3 - 7 * 3600e3 + 12 * 3600e3; }

        /// <summary>Nhân vật Võ Đang cấp lvl đứng cạnh Tiên Phong của bản mode ở Tương Dương; allies đồng đội bot</summary>
        static Game AtTown(int mode = ThaiNhatThap.NORMAL, double lvl = 95, int allies = 0)
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 3);
            Assert.IsTrue(g.TestBoost("vodang")); c.Lvl = lvl; c.Stat.Time = 3600 * 1000; g.Refresh(); Wednesday(c);
            var n = World.Npc("jx350_tnt_" + (mode == ThaiNhatThap.HERO ? "mgy" : "yzb"));
            g.Enter(n.Map, new Pt(n.X + 1, n.Y));
            if (allies > 0) g.FormParty(allies, ThaiNhatThap.ROLE);
            g.Tick(DT); g.Events.Clear(); return g;
        }
        static Game Entered(int mode = ThaiNhatThap.NORMAL, int allies = 0)
        {
            var g = AtTown(mode, 95, mode == ThaiNhatThap.HERO ? Math.Max(3, allies) : allies);
            Assert.IsTrue(g.EnterTnt(mode, false), g.TntWhy(mode, false)); g.Events.Clear(); return g;
        }
        static Actor Mob(Game g, double id) => g.Mobs.Find(m => m.Id == id && m.Hp > 0);
        static void Near(Game g, Actor m) { var p = g.Player; p.X = p.Px = m.X + 0.8; p.Y = p.Py = m.Y; p.Path.Clear(); }
        static void Die(Game g) { g.Player.Hp = 0; g.Player.State = "dead"; g.Player.StateT = 0; }
        /// <summary>Nhảy tới bước chuẩn bị của ải st (như vừa qua ải st − 1 và nói với Mộc Quế Anh)</summary>
        static TntState Jump(Game g, int st)
        {
            var d = g.Dungeon; var v = d.Tnt; v.Phase = "end"; d.Stage = st - 1; Near(g, Mob(g, v.GuideId)); Assert.IsTrue(g.TntNext(), g.TntNextWhy());
            Assert.AreEqual(st, d.Stage); Assert.AreEqual("prep", v.Phase); return v;
        }
        /// <summary>Mở ải đang chuẩn bị và bỏ qua thoại mở màn</summary>
        static TntState Open(Game g)
        {
            var v = g.Dungeon.Tnt; Near(g, Mob(g, v.GuideId)); Assert.IsTrue(g.TntOpen(), g.TntOpenWhy()); Assert.AreEqual("fight", v.Phase);
            v.T = ThaiNhatThap.TALK_T[g.Dungeon.Stage]; Step(g); Assert.IsTrue(v.Talked); return v;
        }
        static void KillAll(Game g) { foreach (var m in g.Mobs) if (m.Hp > 0 && !g.IsProp(m)) m.Hp = 0; }

        [Test]
        public void DuLieu()
        {
            foreach (var town in new[] { "jx350", "jx300", "jx200", "jx100" })
                foreach (var k in new[] { "yzb", "mgy" })
                {
                    var n = World.Npc(town + "_tnt_" + k); Assert.IsNotNull(n, town + k);
                    Assert.AreEqual(town, n.Map); Assert.AreEqual(ThaiNhatThap.ROLE, n.Role); Assert.IsNotNull(n.Look.Model);
                    Assert.IsTrue(ThaiNhatThapGen.TOWNS.ContainsKey(town));
                }
            Assert.AreEqual(41, ThaiNhatThapGen.MOBS.Count);
            foreach (var t in ThaiNhatThapGen.MOBS.Values) if (t.Res != "隐形人阿亮2" && t.Res != "隐形的女王") Assert.IsNotNull(t.Model, t.Key);
            // Hai boss ải 3 miễn nhiễm chéo như mẫu server
            Assert.AreEqual(9999, ThaiNhatThapGen.MOBS["TYT_HtaiyiMGY"].Def); Assert.AreEqual(0, ThaiNhatThapGen.MOBS["TYT_HtaiyiMGY"].MDef);
            Assert.AreEqual(0, ThaiNhatThapGen.MOBS["TYT_HtaiyiYZB"].Def); Assert.AreEqual(9999, ThaiNhatThapGen.MOBS["TYT_HtaiyiYZB"].MDef);
            Assert.AreEqual(12, ThaiNhatThapGen.MOBS["TYT_HyuxiuluoXY"].Aura, "vòng sáng 1336 cấp 12");
            // Bảng thưởng: món có id thì là món hàng game có, mẫu đồ có trong items.tsv, nhóm con có bảng
            foreach (var kv in ThaiNhatThapCardsGen.TABLES)
                foreach (var c in kv.Value)
                {
                    if (c.Id != null) Assert.IsNotNull(ItemLooks.Goods(c.Id) ?? (Shops.Usable(c.Id) ? new GoodsLook() : null), kv.Key + ": " + c.Id);
                    if (c.Tpl != null) Assert.IsNotNull(Jx2Items.Get(c.Tpl), kv.Key + ": " + c.Tpl);
                    if (c.Sub != null) Assert.IsTrue(ThaiNhatThapCardsGen.TABLES.ContainsKey(c.Sub), c.Sub);
                }
            Assert.AreEqual(2000000, ThaiNhatThapCardsGen.XP_NORMAL[1]); Assert.AreEqual(12000000, ThaiNhatThapCardsGen.XP_HERO[6]);
            Assert.IsNotNull(ItemLooks.Goods(ThaiNhatThap.HHLJ)); Assert.IsNotNull(ItemLooks.Goods(ThaiNhatThap.NBQ));
        }

        [Test]
        public void DieuKienVao()
        {
            var g = AtTown(ThaiNhatThap.NORMAL, 95, 0);
            Assert.AreEqual(110, g.TinhLucNow, "cấp 95: 2 × 95 − 80"); Assert.IsNull(g.TntWhy(ThaiNhatThap.NORMAL, false), "bản Thường đi một mình được");
            StringAssert.Contains("Thiên Kiêu Lệnh", g.TntWhy(ThaiNhatThap.NORMAL, true));
            g.C.Mats[ThuongHai.TKL] = 4; Assert.IsNull(g.TntWhy(ThaiNhatThap.NORMAL, true));
            g.Player.X = g.Player.Px += 20; StringAssert.Contains("Dương Tôn Bảo", g.TntWhy(ThaiNhatThap.NORMAL, false)); StringAssert.Contains("Mộc Quế Anh", g.TntWhy(ThaiNhatThap.HERO, false));
            g.Player.X = g.Player.Px -= 20;
            g.C.Lvl = 89; StringAssert.Contains("cấp 90", g.TntWhy(ThaiNhatThap.NORMAL, false)); g.C.Lvl = 95;
            g.C.Mats[ThaiNhatThap.K_DAY] = Economy.DayOf(g.C.Epoch); g.C.Mats[ThaiNhatThap.K_N] = 16;
            StringAssert.Contains("16 lượt", g.TntWhy(ThaiNhatThap.NORMAL, false));
            // Bản Anh Hùng: 4 người, 4 lưu phái, thứ Tư, Bảy, Chủ nhật
            var h = AtTown(ThaiNhatThap.HERO, 95, 0);
            StringAssert.Contains("4 tới 8 người", h.TntWhy(ThaiNhatThap.HERO, false));
            h.FormParty(3, ThaiNhatThap.ROLE); Assert.GreaterOrEqual(h.YvRoutes(), 4); Assert.IsNull(h.TntWhy(ThaiNhatThap.HERO, false));
            h.C.Epoch += 86400e3; StringAssert.Contains("thứ Tư", h.TntWhy(ThaiNhatThap.HERO, false), "thứ Năm không mở");
        }

        [Test]
        public void VaoPhoBanVaKhuChuanBiDau()
        {
            var g = Entered(); var d = g.Dungeon; var v = d.Tnt;
            Assert.IsTrue(g.InTnt); Assert.AreEqual(ThaiNhatThapGen.MAP, g.Map.Def.Id); Assert.AreEqual(0, d.Stage); Assert.AreEqual("prep", v.Phase);
            Assert.AreEqual(90, g.TinhLucNow, "tốn 20 tinh lực"); Assert.AreEqual(1, g.TntToday);
            Assert.IsNotNull(Mob(g, v.JjgId)); Assert.AreEqual(ThaiNhatThap.N_MGY, Mob(g, v.GuideId).Name);
            Assert.AreEqual(Mob(g, v.GuideId).X, g.DungeonGoal().X, 1e-9, "auto tới Mộc Quế Anh");
            Near(g, Mob(g, v.GuideId)); Assert.IsTrue(g.TntOpen()); Assert.AreEqual(1, d.Stage); Assert.AreEqual("prep", v.Phase, "sang khu chuẩn bị ải 1");
            Assert.Less(Math.Abs(g.Player.X - ThaiNhatThapGen.START[1][0]) + Math.Abs(g.Player.Y - ThaiNhatThapGen.START[1][1]), 3, "cả đội được dời tới đầu ải");
            // Lưu trong phó bản: lần sau đứng ở thành
            var c2 = SaveFile.Parse(SaveFile.Serialize(g.C), g.C.Epoch); var g2 = new Game(c2, 4);
            Assert.AreEqual(World.HubOf(ThaiNhatThapGen.MAP), g2.Map.Def.Id);
            // Chuẩn bị quá 5 phút thì đóng phó bản
            v.PhaseLeft = 0.08; Step(g, 3); Assert.IsNull(g.Dungeon); Assert.AreEqual("jx350", g.Map.Def.Id);
        }

        [Test]
        public void Ai1ToaiAnhRuongVaSangAiKe()
        {
            var g = Entered(); var d = g.Dungeon; Jump(g, 1); var v = Open(g);
            var b = Mob(g, v.BossId); Assert.AreEqual(ThaiNhatThap.N_XY, b.Name); Assert.AreEqual(7500000, b.St.HpMax, "máu bản Thường như server");
            Assert.IsTrue(b.Buffs.Exists(x => x.Id == "npc_aura" && x.Immune == 1), "miễn khống chế");
            b.Hp = b.St.HpMax * 0.9; Step(g);
            Assert.AreEqual(2, v.Adds.Count, "hai Toái ảnh"); Assert.IsTrue(g.IsProp(b), "boss ẩn thân không đánh được");
            KillAll(g); Step(g, 2); Assert.IsFalse(g.IsProp(b), "hạ hết Toái ảnh thì boss hiện thân");
            // Bạo toàn màn hình mỗi 10 giây
            Near(g, b); v.A = v.T; Step(g); Assert.IsTrue(g.Zones.Exists(z => !z.Friendly && z.Skill.Name.StartsWith("Tiêu Dịch")));
            // Vòng sáng Boss tiêu phòng
            Step(g, 12); var aura = g.Player.Buffs.Find(x => x.Id == NpcAura.ID); Assert.IsNotNull(aura); Assert.AreEqual(-600, aura.Pdef);
            double xp = g.C.Xp, lv = g.C.Lvl; b.Hp = 0; Step(g, Ticks(ThaiNhatThap.OUTRO_T[1]));
            Assert.AreEqual("end", v.Phase); Assert.IsTrue(g.C.Lvl > lv || g.C.Xp > xp, "kinh nghiệm qua ải");
            Assert.AreEqual(5, v.Chests.Count, "1 Rương Đồng + 4 Rương Bạc");
            var tong = v.Chests.ConvertAll(id => Mob(g, id)).Find(m => m.Name == "Rương Đồng"); Near(g, tong); Assert.IsTrue(g.TntChest(tong.Id));
            var yin = Mob(g, v.Chests[0]); Near(g, yin); StringAssert.Contains("không đủ", g.TntChestWhy(yin.Id));
            g.C.Mats[ThuongHai.TKL] = 1; Assert.IsTrue(g.TntChest(yin.Id)); Assert.AreEqual(0, g.TklHave());
            Near(g, Mob(g, v.GuideId)); Assert.IsTrue(g.TntNext()); Assert.AreEqual(2, d.Stage); Assert.AreEqual(0, v.Chests.Count, "rương ải trước biến mất");
        }

        [Test]
        public void Ai2CotThuLoiVaBienHinh()
        {
            var g = Entered(); Jump(g, 2); var v = Open(g);
            var b = Mob(g, v.BossId); Assert.AreEqual(ThaiNhatThap.N_TYS, b.Name);
            v.A = v.T; Step(g);
            var rods = v.Adds.Where(id => v.Kind.TryGetValue(id, out var k) && k == 10).ToList(); Assert.AreEqual(10, rods.Count, "mười Cột Thu Lôi");
            Near(g, Mob(g, rods[0])); Assert.IsNull(g.TntRodWhy()); Assert.IsTrue(g.TntRod()); Assert.IsTrue(g.Player.Buffs.Exists(x => x.Inv == true));
            Near(g, Mob(g, rods[1])); StringAssert.Contains("đã nhặt", g.TntRodWhy(), "mỗi người một cột mỗi đợt");
            double hp = g.Player.Hp; v.C = v.T; g.Tick(DT); Assert.AreEqual(hp, g.Player.Hp, 1e-6, "vô địch thì sấm không mất máu"); g.Events.Clear();
            // Xuống 50%: biến hình, hình 2 mang phần trăm máu đã ghi
            b.Hp = b.St.HpMax * 0.45; Step(g); Assert.AreEqual(2, v.Wave);
            Step(g, Ticks(2 * ThaiNhatThap.ST2_MORPH_T));
            var b2 = Mob(g, v.BossId); Assert.IsNotNull(b2); Assert.AreNotEqual(b.Id, b2.Id); Assert.AreEqual(0.45, b2.Hp / b2.St.HpMax, 0.02);
            // Bom: 5 giây sau chỗ người mang mọc Lửa trại
            v.A = v.T; Step(g); Assert.IsTrue(v.Bombs.ContainsKey(g.Player.Id));
            Step(g, Ticks(ThaiNhatThap.ST2_BOMB_DELAY)); Assert.GreaterOrEqual(v.Fires.Count, 1);
            b2.Hp = 0; Step(g, Ticks(ThaiNhatThap.OUTRO_T[2])); Assert.AreEqual("end", v.Phase);
        }

        [Test]
        public void Ai3HaiBossChiaMauKimRuong()
        {
            var g = Entered(); Jump(g, 3); var v = Open(g);
            var mg = Mob(g, v.BossId); var yz = Mob(g, v.Boss2Id);
            Assert.AreEqual(ThaiNhatThap.N_MGY_BOSS, mg.Name); Assert.AreEqual(ThaiNhatThap.N_YZB_BOSS, yz.Name);
            Assert.AreEqual(0.99, mg.St.PdefP, 1e-9); Assert.AreEqual(0, mg.St.MdefP, 1e-9); Assert.AreEqual(0.99, yz.St.MdefP, 1e-9);
            mg.Hp = mg.St.HpMax * 0.4; v.A = v.T; Step(g); Assert.AreEqual(mg.Hp / mg.St.HpMax, yz.Hp / yz.St.HpMax, 0.01, "chia máu trung bình");
            v.B = v.T; Step(g); Assert.IsTrue(v.Adds.Exists(id => Mob(g, id)?.Name == ThaiNhatThap.N_PUPPET), "Con Rối");
            mg.Hp = 0; yz.Hp = 0; Step(g, Ticks(ThaiNhatThap.OUTRO_T[3]));
            Assert.AreEqual("end", v.Phase); var kim = Mob(g, v.KimId); Assert.IsNotNull(kim);
            Near(g, kim); Assert.IsTrue(g.TntChest(kim.Id)); Assert.IsTrue(v.KimOpened);
            Assert.IsTrue(g.TntFlip(false)); Assert.IsNotNull(g.TntFlipWhy(false));
            g.C.Mats[ThuongHai.TKL] = 10; for (int i = 0; i < 8; i++) Assert.IsTrue(g.TntFlip(true), g.TntFlipWhy(true));
            StringAssert.Contains("8 lá", g.TntFlipWhy(true));
            Near(g, Mob(g, v.GuideId)); Assert.IsTrue(g.TntNext()); Assert.AreEqual(4, g.Dungeon.Stage, "sang Thái Nhất Tháp cùng độ khó");
        }

        [Test]
        public void Ai3AnhHungMiMaDuMuoiTamConLaThua()
        {
            var g = Entered(ThaiNhatThap.HERO); Jump(g, 3); var v = Open(g);
            v.Shield = v.T; Step(g); Assert.AreEqual(3, v.Adds.Count(id => v.Kind.TryGetValue(id, out var k) && k == 30), "ba Mị Ma");
            for (int i = 0; i < 6; i++) { v.Shield = v.T; Step(g); }
            Step(g, Ticks(ThaiNhatThap.ST3_SYNC));
            Assert.AreEqual("prep", v.Phase, "từ 18 Mị Ma, Mị Hoặc Vương là thua"); Assert.AreEqual(1, v.Fails);
        }

        [Test]
        public void Ai4NamVaKhien()
        {
            var g = Entered(); Jump(g, 4); var v = Open(g);
            var b = Mob(g, v.BossId); Assert.AreEqual(ThaiNhatThap.N_BIXIE, b.Name); Assert.IsFalse(g.IsProp(b));
            Step(g, Ticks(ThaiNhatThap.ST4_MUSH_T));
            Assert.AreEqual(6, v.Adds.Count(id => v.Kind.TryGetValue(id, out var k) && k >= 40), "sáu cây nấm"); Assert.AreEqual(ThaiNhatThap.ST4_SHIELD, v.Shield);
            double hp = b.Hp; b.Hp -= 1000000; Step(g); Assert.AreEqual(hp, b.Hp, 1, "khiên hút sát thương"); Assert.AreEqual(ThaiNhatThap.ST4_SHIELD - 1000000, v.Shield, 1);
            // Người chơi ăn nấm màu thì mất máu theo phần trăm và được tăng công
            var col = v.Adds.FirstOrDefault(id => v.Kind.TryGetValue(id, out var k) && k > 40);
            if (col != 0) { Near(g, Mob(g, col)); Assert.IsTrue(g.TntMush()); Assert.IsTrue(g.Player.Buffs.Exists(x => x.Id == "tnt_nam_doc")); }
            // Chỉ còn Nấm Đen: boss đi ăn, khiên vỡ
            foreach (var id in v.Adds.ToList()) if (v.Kind.TryGetValue(id, out var k) && k > 40) { var m = Mob(g, id); m.Hp = m.St.HpMax; g.Mobs.Remove(m); v.Adds.Remove(id); v.Kind.Remove(id); }
            Step(g, Ticks(ThaiNhatThap.ST4_WARP_T - ThaiNhatThap.ST4_MUSH_T));
            Assert.AreEqual(0, v.Shield, "ăn Nấm Đen thì mất khiên");
            b.Hp = 0; Step(g, 2); Assert.AreEqual("end", v.Phase, "ải 4 qua ngay");
        }

        [Test]
        public void Ai5NgungBangQuyetVaHoangHoaChiCau()
        {
            var g = Entered(); Jump(g, 5); var v = Open(g);
            Assert.AreEqual(1, v.Nbq); Assert.AreEqual(16, v.Storms.Count, "16 Phong Bạo");
            var b = Mob(g, v.BossId); Assert.AreEqual(ThaiNhatThap.N_HHLJ, b.Name);
            Assert.IsNull(g.TntNbqWhy()); Assert.IsTrue(g.TntNbq()); Assert.IsNotNull(g.TntNbqWhy(), "hồi 8 giây");
            v.Flag2 = true; v.B = v.T; double hp = g.Player.Hp; g.Tick(DT); Assert.AreEqual(hp, g.Player.Hp, 1e-6, "vô địch đỡ Hoang Hỏa Chi Cầu"); g.Events.Clear();
            // Từ giây 61 boss về giữa đài, tung chiêu cuối rồi bộ đếm về −10
            v.A = ThaiNhatThap.ST5_ULT_WARP; Step(g); Assert.IsTrue(v.Flag); Assert.IsTrue(b.Buffs.Exists(x => x.Root == true));
            Step(g, Ticks(ThaiNhatThap.ST5_ULT_T)); Assert.IsFalse(v.Flag); Assert.Less(v.A, 0);
            b.Hp = 0; Step(g, Ticks(ThaiNhatThap.OUTRO_T[5]));
            Assert.AreEqual("end", v.Phase); Assert.AreEqual(0, v.Nbq, "thu Ngưng Băng Quyết khi qua ải");
        }

        [Test]
        public void Ai6BongVaBay()
        {
            var g = Entered(); Jump(g, 6); var v = Open(g);
            // Lưu Quang Tuyệt Ảnh 500.000 một đòn: cho người chơi vô địch để soi kịch bản
            g.Player.Buffs.Add(new Buff { Id = "test_inv", Name = "Thử", T = 9999, Dur = 9999, Good = true, Inv = true });
            var b = Mob(g, v.BossId); Assert.AreEqual(ThaiNhatThap.N_YLFH, b.Name);
            v.A = v.T; Step(g); Assert.IsTrue(g.Zones.Exists(z => !z.Friendly && z.Skill.Name == "Lưu Quang Tuyệt Ảnh"));
            b.Hp = b.St.HpMax * 0.6; Step(g);
            var sh = Mob(g, v.Boss2Id); Assert.IsNotNull(sh); Assert.AreEqual(ThaiNhatThap.N_SHADOW, sh.Name); Assert.AreEqual(2, v.Wave);
            Step(g, Ticks(ThaiNhatThap.ST6_FIRE_GAP)); Assert.GreaterOrEqual(v.Fires.Count, 1, "Liệt Hỏa");
            b.Hp = b.St.HpMax * 0.3; sh.Hp = sh.St.HpMax * 0.3; Step(g); Assert.AreEqual(3, v.Wave); Assert.IsNull(Mob(g, sh.Id), "bóng biến mất dưới 35%");
            // Giẫm bẫy ven sân thì mọc ba Đại Tống Anh Hồn
            var tr = ThaiNhatThapGen.ST6_TRAP; var p = g.Player; p.X = p.Px = tr[0]; p.Y = p.Py = tr[1]; Step(g);
            Assert.AreEqual(3, v.Adds.Count(id => Mob(g, id)?.Name == ThaiNhatThap.N_SOUL));
            b.Hp = 0; Step(g, 2); Assert.AreEqual("end", v.Phase); Assert.IsNotNull(Mob(g, v.KimId));
            Near(g, Mob(g, v.GuideId)); Assert.IsTrue(g.TntNext()); Assert.IsNull(g.Dungeon, "sau ải 6 rời phó bản"); Assert.AreEqual("jx350", g.Map.Def.Id);
        }

        [Test]
        public void ThuaVaKhuChet()
        {
            var g = Entered(); Jump(g, 1); var v = Open(g);
            Die(g); g.Tick(DT); g.Events.Clear(); Assert.IsTrue(g.Dead);
            g.Revive(false); Assert.IsTrue(g.InTnt); Assert.IsTrue(v.InDeath); Assert.IsTrue(g.TntAtDeath);
            Near(g, Mob(g, v.JjgId)); StringAssert.Contains("không đủ", g.TntBackWhy());
            g.C.Mats[ThuongHai.TKL] = 1; Assert.IsTrue(g.TntBack()); Assert.IsFalse(v.InDeath);
            v.PhaseLeft = 0.05; Step(g, 2);
            Assert.AreEqual("prep", v.Phase); Assert.AreEqual(1, g.Dungeon.Stage); Assert.AreEqual(1, v.Fails);
            Assert.AreEqual(1, g.TntToday, "thua không mất lượt");
            Near(g, Mob(g, v.JjgId)); Assert.IsTrue(g.TntLeave()); Assert.IsNull(g.Dungeon);
        }
    }
}
