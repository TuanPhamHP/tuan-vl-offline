// Auto chỉ đánh và nhặt (BotCfg.AutoQuest tắt, mặc định trong game; chủ dự án chốt 19/12/2026): không làm nhiệm vụ, không về thành,
// không đổi map, giữ quanh chỗ bật auto.
using System;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class AutoSimpleTests
    {
        static LacKiem.Sim.Char Player()
        {
            var c = Chars.NewChar("Thiếu hiệp", new NewLook { Species = "cao" }, BotConfig.DefaultBot(), Economy.SIM_EPOCH);
            Assert.IsFalse(c.Bot.AutoQuest, "nhân vật mới trong game phải để auto chỉ đánh và nhặt");
            return c;
        }

        /// <summary>Người chơi tự mặc món mạnh hơn trong túi (auto trong game không đụng tới đồ, chủ dự án chốt 22/12/2026)</summary>
        static void EquipBest(Game g)
        {
            var c = g.C; double now = Chars.CharPower(c); Item best = null;
            foreach (var it in c.Bag) { if (!Chars.CanEquip(c, it)) continue; double w = Chars.PowerWith(c, it); if (w > now) { now = w; best = it; } }
            if (best != null) g.Equip(best);
        }

        static void Run(Game g, LacKiem.Bot.Bot b, int ticks)
        {
            for (int i = 0; i < ticks; i++) { g.Tick(0.05); b.Tick(0.05); foreach (var e in g.Events) b.OnEvent(e); g.Events.Clear(); }
        }

        [Test]
        public void TrongThanhAutoDungYen()
        {
            var c = Player(); var g = new Game(c, 7); var b = new LacKiem.Bot.Bot(g); b.Start();
            Run(g, b, 20 * 60 * 5);
            Assert.AreEqual("lacha", g.Map.Def.Id, "auto tự rời thành");
            Assert.AreEqual(0, c.Quests.Keys().Count, "auto tự nhận nhiệm vụ");
            Assert.IsFalse(c.Bounty.On, "auto tự nhận truy nã");
            Assert.IsTrue(b.On, "auto tự tắt khi đứng trong thành");
        }

        [Test]
        public void NgoaiBaiAutoChiDanhQuanhChoBat()
        {
            var c = Player(); var g = new Game(c, 7);
            Assert.IsTrue(g.Travel("truclam")); for (int i = 0; i < 200 && g.Map.Def.Id != "truclam"; i++) { g.Tick(0.05); g.Events.Clear(); }
            Assert.AreEqual("truclam", g.Map.Def.Id);
            // Người chơi tự chạy tới bãi đầu rồi mới bật auto
            var cp = g.Map.Camps[0]; g.MoveTo(cp.X, cp.Y);
            for (int i = 0; i < 20 * 120 && Math.Sqrt((g.Player.X - cp.X) * (g.Player.X - cp.X) + (g.Player.Y - cp.Y) * (g.Player.Y - cp.Y)) > 3; i++) { g.Player.Hp = g.Player.St.HpMax; g.Tick(0.05); g.Events.Clear(); }
            double ax = g.Player.X, ay = g.Player.Y, xp0 = c.Xp, lvl0 = c.Lvl, far = 0;
            var b = new LacKiem.Bot.Bot(g); b.Start();
            for (int i = 0; i < 20 * 60 * 30; i++)
            {
                g.Tick(0.05); b.Tick(0.05); foreach (var e in g.Events) b.OnEvent(e); g.Events.Clear();
                if (i % (20 * 30) == 0) EquipBest(g);
                if (g.Map.Def.Id == "truclam" && !g.Dead) far = Math.Max(far, Math.Sqrt((g.Player.X - ax) * (g.Player.X - ax) + (g.Player.Y - ay) * (g.Player.Y - ay)));
            }
            Assert.Greater(b.Sess.Kills, 20, "nửa giờ auto ở bãi mà hạ quá ít quái (đang: " + b.Status + ")");
            Assert.IsTrue(c.Lvl > lvl0 || c.Xp > xp0, "auto không kiếm được kinh nghiệm");
            Assert.AreEqual(0, c.Quests.Keys().Count, "auto tự nhận nhiệm vụ");
            Assert.IsFalse(c.Bounty.On, "auto tự nhận truy nã");
            Assert.AreEqual("truclam", g.Map.Def.Id, "auto tự đổi map");
            // Quái đuổi và auto đuổi quái có thể kéo ra ngoài vòng một đoạn (tầm đuổi của quái là LEASH), nhưng không đi lang thang cả map
            Assert.Less(far, BotConfig.ANCHOR_R + World.LEASH + 6, "auto đi quá xa chỗ bật");
        }

        [Test]
        public void VuKhiChiu8GioLuyenCong()
        {
            // Chủ dự án 26/12/2026: 100 độ bền vũ khí phải chịu được 8 giờ luyện công không nghỉ. Mòn tính theo từng mục tiêu trúng thì chiêu
            // đánh lan vào bãi quái hợp cấp (nhiều đòn mỗi con, nhiều con mỗi đòn) cạn 140 độ bền sau 3–5 giờ; giờ vũ khí xét mòn nhiều nhất
            // một lần mỗi Economy.WEAPON_WEAR_GAP giây. Quái quanh bãi cho máu rất lớn để auto đánh lan liên tục suốt một giờ
            var c = Player(); var g = new Game(c, 7);
            Assert.IsTrue(g.TestBoost("thieulam"));
            Assert.IsTrue(g.Travel("truclam")); for (int i = 0; i < 200 && g.Map.Def.Id != "truclam"; i++) { g.Tick(0.05); g.Events.Clear(); }
            var cp = g.Map.Camps[0]; g.MoveTo(cp.X, cp.Y);
            for (int i = 0; i < 20 * 120 && Math.Sqrt((g.Player.X - cp.X) * (g.Player.X - cp.X) + (g.Player.Y - cp.Y) * (g.Player.Y - cp.Y)) > 3; i++) { g.Tick(0.05); g.Events.Clear(); }
            foreach (var m in g.Mobs) if (Math.Abs(m.X - cp.X) < 15 && Math.Abs(m.Y - cp.Y) < 15) { m.St.HpMax = 1e9; m.Hp = 1e9; }
            var wp = c.Equip["weapon"]; Assert.IsNotNull(wp, "chưa cầm vũ khí"); wp.DurMax = 100; wp.Dur = 100;
            var b = new LacKiem.Bot.Bot(g); b.Start(); int hits = 0;
            for (int i = 0; i < 20 * 3600; i++)
            {
                g.Tick(0.05); b.Tick(0.05);
                foreach (var e in g.Events) { b.OnEvent(e); if (e is DmgEvent d && !d.ToPlayer && d.Dot != true) hits++; }
                g.Events.Clear(); g.Player.Hp = g.Player.St.HpMax;
                // Chiêu trấn phái tốn sát khí (Sim/Game.SatKhi.cs, 27/12/2026): nạp đầy mỗi phút để auto tung đúng nhịp mỗi phút như hồi chiêu 60 giây
                // cũ, giữ mật độ đòn trúng của test
                if (i % 1200 == 0) c.Mats[SatKhi.K_SK] = SatKhi.MAX;
            }
            double lost = 100 - wp.Dur;
            // Đánh dày hơn hai lượt trúng mỗi giây thì luật cũ (0,006 mỗi lượt) mất trên 43 độ bền mỗi giờ
            Assert.Greater(hits, 7200, "một giờ auto mà đánh trúng quá ít, test không đo được mòn (đang: " + b.Status + ")");
            Assert.LessOrEqual(lost, 100 / 8.0, $"một giờ mòn {lost} độ bền ({hits} lượt trúng, luật cũ khoảng {hits * 0.006:0})");
        }

        [Test]
        public void DiDuongDongDoiKhongDungLaiDanh()
        {
            // Chủ dự án 26/12/2026: người chơi đang đi đường thì đồng đội (chế độ đi theo) đi theo, không đứng lại đánh quái gây hấn dọc đường;
            // người chơi đứng lại đánh thì đồng đội đánh như cũ
            var c = Player(); var g = new Game(c, 7);
            Assert.IsTrue(g.Travel("truclam")); for (int i = 0; i < 200 && g.Map.Def.Id != "truclam"; i++) { g.Tick(0.05); g.Events.Clear(); }
            Assert.IsTrue(g.InviteById(Bots.ALL[0].Id)); var a = g.Allies[0];
            var m = g.Mobs.Find(x => x.Hp > 0 && x.Def.Atk > 0 && x.Def.Boss != true);
            var at = LacKiem.Sim.PathFind.NearestFree(g.Map, new Pt(a.X + 1, a.Y)); m.X = at.X; m.Y = at.Y; m.Target = a.Id;
            var far = g.Map.Camps[g.Map.Camps.Count - 1]; Assert.IsTrue(g.MoveTo(far.X, far.Y));
            for (int i = 0; i < 40 && g.Player.Path.Count > 0; i++) { g.Tick(0.05); g.Events.Clear(); Assert.AreNotEqual("cast", a.State, "đồng đội đứng lại đánh lúc người chơi đi đường"); }
            g.Stop(); m.Hp = m.St.HpMax = 1e9; g.Attack(m.Id); bool hit = false;
            for (int i = 0; i < 20 * 8 && !hit; i++) { g.Tick(0.05); g.Events.Clear(); hit = a.State == "cast"; }
            Assert.IsTrue(hit, "người chơi đứng lại đánh mà đồng đội không đánh cùng");
        }

        [Test]
        public void ToDoiCoNgaMiKiemLuonBuff()
        {
            // Chủ dự án 26/12/2026: đội lập ra luôn có một Nga Mi kiếm (Phật Gia); người đó buff đủ, buff Liên Hoa cho mọi người, ưu tiên người
            // chơi, cả lúc không đánh
            var c = Player(); c.Lvl = 60; var g = new Game(c, 7); g.Refresh();
            Assert.Greater(g.FormParty(Bots.PARTY_DEFAULT), 0);
            var nm = g.Allies.Find(a => g.AllyChar(a).Branch == Bots.PARTY_MUST); Assert.IsNotNull(nm, "đội không có Nga Mi kiếm");
            for (int i = 0; i < 20 * 20 && !g.Player.Buffs.Exists(b => b.Id == "jx81"); i++) { g.Tick(0.05); g.Events.Clear(); }
            Assert.IsTrue(g.Player.Buffs.Exists(b => b.Id == "jx81"), "Nga Mi kiếm chưa buff Liên Hoa Tâm Kinh cho người chơi lúc rảnh");
            foreach (var a in g.Allies) if (a.Hp > 0 && Math.Sqrt((a.X - nm.X) * (a.X - nm.X) + (a.Y - nm.Y) * (a.Y - nm.Y)) < Bots.PARTY_BUFF_R - 1)
                    Assert.IsTrue(a.Buffs.Exists(b => b.Id == "jx81"), a.Name + " chưa có Liên Hoa");
        }

        [Test]
        public void QuaiVeChoKhongHoiMau()
        {
            // Chủ dự án 26/12/2026 bỏ luật quái, boss hồi đầy máu khi thôi đuổi: đang về chỗ sinh thì máu giữ nguyên
            var c = Player(); var g = new Game(c, 7);
            Assert.IsTrue(g.Travel("truclam")); for (int i = 0; i < 200 && g.Map.Def.Id != "truclam"; i++) { g.Tick(0.05); g.Events.Clear(); }
            var m = g.Mobs.Find(x => x.Hp > 0 && x.Def.Atk > 0 && x.Def.Boss != true);
            var at = LacKiem.Sim.PathFind.NearestFree(g.Map, new Pt(m.Home.X + 6, m.Home.Y)); m.X = at.X; m.Y = at.Y;
            m.Hp = m.St.HpMax * 0.4; m.Target = 0; m.Returning = true; double hp = m.Hp;
            for (int i = 0; i < 20 * 3; i++) { g.Tick(0.05); g.Events.Clear(); }
            Assert.AreEqual(hp, m.Hp, 1e-6, "quái về chỗ sinh mà vẫn hồi máu");
        }

        [Test]
        public void SaveCuNhanAutoChiDanh()
        {
            // Save ghi trước khi có công tắc: nạp lên thì auto không làm nhiệm vụ
            var c = Player(); var raw = LacKiem.Save.SaveFile.Serialize(c).Replace("\"autoQuest\":false,", "").Replace(",\"autoQuest\":false", "");
            StringAssert.DoesNotContain("autoQuest", raw, "chưa gỡ được trường khỏi save thử");
            var c2 = LacKiem.Save.SaveFile.Parse(raw, Economy.SIM_EPOCH);
            Assert.IsNotNull(c2); Assert.IsFalse(c2.Bot.AutoQuest);
        }
    }
}
