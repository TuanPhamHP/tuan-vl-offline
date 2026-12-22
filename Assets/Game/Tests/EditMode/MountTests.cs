// Thú cưỡi theo JX2 (Core/Sim/Game.Mount.cs, Data/Mounts.cs, Data/MountRules.cs): bảng ngựa, ngựa thưởng Dương Gia, luật chiêu theo
// SkillDef.Horse (tự lên, xuống ngựa mà không mất lệnh), tốc chạy khi cưỡi, mua ngựa, auto, save bản 16.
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
    public class MountTests
    {
        const double DT = 0.05, NOW = 1767229200000;
        static void Run(Game g, double sec) { for (int i = 0; i < sec / DT; i++) { g.Tick(DT); g.Events.Clear(); } }
        static void Idle(Game g) { for (int i = 0; i < 200 && g.Player.State == "cast"; i++) { g.Tick(DT); g.Events.Clear(); } }
        static Game Test(string sect, string branch, int seed = 5)
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, seed);
            g.StartTest(sect, branch); g.Events.Clear(); return g;
        }

        [Test]
        public void BangNgua()
        {
            Assert.AreEqual(81, Mounts.ALL.Count, "81 ngựa thật trong horse.json");
            Assert.AreEqual(Mounts.ALL.Count, Mounts.ALL.Select(m => m.Id).Distinct().Count(), "trùng id");
            foreach (var m in Mounts.ALL)
            {
                Assert.IsTrue(m.Model.StartsWith("马"), m.Id); Assert.IsFalse(string.IsNullOrEmpty(m.Name), m.Id);
                Assert.IsTrue(m.Lvl >= 1 && m.Tier >= 1, m.Id); Assert.IsTrue(Mounts.SpeedOf(m) > 0, m.Id);
            }
            var s = Mounts.Get("ma10");
            Assert.AreEqual("Chiến mã sơ cấp_Dương Môn", s.Name); Assert.AreEqual("duonggia", s.Sect); Assert.AreEqual(10, s.Lvl); Assert.AreEqual("马02", s.Model);
            foreach (var id in Mounts.LadderOf("duonggia")) Assert.AreEqual("duonggia", Mounts.Get(id)?.Sect, id);
            Assert.IsNull(Mounts.LadderOf("thieulam"));
            // Ngựa thường bán ở Ngự Các (mục Bách Thú), thương nhân không bán ngựa nữa; ngựa thưởng Dương Gia không bày
            var horses = Shops.NGU_CAC_GOODS.Where(id => Mounts.Get(id) != null).ToList();
            Assert.IsTrue(horses.Count >= 4 && horses.Select(Mounts.Get).Any(m => m.Name == "Phiêu Vũ") && horses.Select(Mounts.Get).Any(m => m.Name == "Bôn Tiêu"), string.Join(",", horses));
            Assert.IsFalse(horses.Contains(s.Id) || horses.Contains("ma22") || horses.Contains("ma23"), "ngựa thưởng Dương Gia không bán");
            Assert.IsNotNull(Mounts.UseWhy(s, "thieulam", 50), "phái khác cưỡi ngựa Dương Gia"); Assert.IsNotNull(Mounts.UseWhy(s, "duonggia", 9), "chưa đủ cấp");
            Assert.IsNull(Mounts.UseWhy(s, "duonggia", 10));
        }

        [Test]
        public void BaiSuDuongGiaNhanNgua()
        {
            var c = Chars.SimChar("Mới", BotConfig.DefaultBot()); var g = new Game(c, 3);
            Assert.AreEqual(0, c.Mounts.Count); Assert.IsFalse(g.CanRide);
            Assert.IsTrue(g.TestBoost("duonggia", "jx17"));
            // Bái sư nhận Chiến mã sơ cấp và lên ngựa; lên tới cấp 60 nhận thêm con cấp 30, 60 và ô đổi sang con tốt nhất
            Assert.IsTrue(c.Mounts.Contains("ma10") && c.Mounts.Contains("ma22") && c.Mounts.Contains("ma23"), string.Join(",", c.Mounts));
            Assert.IsFalse(c.Mounts.Contains("ma24"), "Nguyên soái chiến mã cần cấp 75");
            Assert.AreEqual("ma23", c.Mount); Assert.IsTrue(g.Riding, "bái sư Dương Gia phải tự lên ngựa");
            // Đổi ngựa: con đã có thì đổi được, đang cưỡi thì cưỡi luôn con mới; con chưa có thì không
            Assert.IsTrue(g.UseMount("ma10")); Assert.AreEqual("ma10", c.Mount); Assert.IsTrue(g.Riding);
            Assert.IsFalse(g.UseMount("ma24")); Assert.IsFalse(g.UseMount("ma1"));
            // Xuống, lên
            Assert.IsTrue(g.ToggleRide()); Assert.IsFalse(g.Riding); Assert.IsTrue(g.ToggleRide()); Assert.IsTrue(g.Riding);
            // Phái khác bái sư không có ngựa
            var c2 = Chars.SimChar("Khác", BotConfig.DefaultBot()); var g2 = new Game(c2, 3);
            Assert.IsTrue(g2.TestBoost("thieulam", "jx2")); Assert.AreEqual(0, c2.Mounts.Count); Assert.IsFalse(g2.Riding);
        }

        [Test]
        public void ChieuCuoiNguaTuLenNgua()
        {
            var g = Test("duonggia", "jx17"); var c = g.C;
            Assert.IsTrue(g.Riding, "thử Dương Gia phải ngồi sẵn trên ngựa");
            Assert.AreEqual(2, Skills.SKILL["jx727"].Horse); Assert.IsNull(Skills.SKILL["jxb17"].Horse, "đòn thường không ràng buộc");
            // Đang đi bộ: chiêu chỉ đánh khi cưỡi vẫn "ok" (có ngựa), ra đòn thì tự lên ngựa và chiêu vẫn phát ngay trong lệnh đó
            g.Dismount(); Assert.IsFalse(g.Riding); Assert.AreEqual("ok", g.CanCast("jx727"));
            g.Use("jx727"); Assert.IsTrue(g.Riding, "không tự lên ngựa"); Assert.AreEqual("cast", g.Player.State, "lên ngựa làm mất lệnh");
            Idle(g);
            // Chiêu cần mục tiêu qua lệnh đánh: đang đi bộ thì tự lên ngựa rồi đánh
            var t = g.Mobs.Find(m => m.Def.Id == "honhan"); g.Player.X = t.X - 2; g.Player.Y = t.Y;
            g.Dismount(); g.Attack(t.Id, "jx724", false); g.Tick(DT); g.Events.Clear();
            Assert.IsTrue(g.Riding); Assert.AreEqual("cast", g.Player.State);
            Idle(g);
            // Không có ngựa: chiêu báo 'horse', lệnh đánh chuyển sang đòn thường chứ không đứng yên
            c.Mounts.Clear(); c.Mount = ""; c.Riding = false; g.Stop();
            Assert.IsFalse(g.Riding); Assert.AreEqual("horse", g.CanCast("jx727")); Assert.AreEqual("horse", g.CanCast("jx724"));
            g.Use("jx727"); Assert.AreNotEqual("cast", g.Player.State, "không ngựa mà vẫn tung chiêu cưỡi ngựa");
            Assert.AreEqual("ok", g.CanCast("jxb17"), "đòn thường đánh được khi đi bộ");
            var evs = new List<GameEvent>();
            g.Attack(t.Id, "jx724", true, "jx724");
            for (int i = 0; i < 40; i++) { g.Tick(DT); evs.AddRange(g.Events); g.Events.Clear(); }
            Assert.IsTrue(evs.OfType<CastEvent>().Any(e => e.Skill == "jxb17"), "lệnh đánh không chuyển sang đòn thường");
            Assert.IsFalse(evs.OfType<CastEvent>().Any(e => e.Skill == "jx724"));
        }

        [Test]
        public void ChieuDiBoTuXuongNgua()
        {
            var g = Test("thieulam", "jx2"); var c = g.C;
            Assert.IsFalse(g.HorseSkills); Assert.IsFalse(g.Riding);
            c.Mounts.Add("ma1"); c.Mount = "ma1";
            Assert.IsTrue(g.MountUp()); Assert.IsTrue(g.Riding);
            Assert.AreEqual(1, Skills.SKILL["jx26"].Horse);
            Assert.AreEqual("ok", g.CanCast("jx26"), "chiêu đi bộ phải tung được khi đang cưỡi (tự xuống ngựa)");
            g.Use("jx26"); Assert.IsFalse(g.Riding, "không tự xuống ngựa"); Assert.AreEqual("cast", g.Player.State, "xuống ngựa làm mất lệnh");
            // Đòn thường không ràng buộc: cưỡi ngựa vẫn đánh, không xuống
            Idle(g); g.MountUp(); var t = g.Mobs.Find(m => m.Def.Id == "honhan"); g.Player.X = t.X - 1; g.Player.Y = t.Y;
            g.Attack(t.Id, g.BasicId, false); g.Tick(DT); g.Events.Clear();
            Assert.AreEqual("cast", g.Player.State); Assert.IsTrue(g.Riding, "đòn thường làm xuống ngựa");
        }

        [Test]
        public void CuoiNguaChayNhanhHon()
        {
            var g = Test("duonggia", "jx17"); var p = g.Player;
            double Walk(bool ride)
            {
                if (ride) g.MountUp(); else g.Dismount();
                g.Stop(); Idle(g);
                // Một bước 0,8 ô theo hướng nào trống (cả điểm giữa lẫn điểm cuối), để không vướng vật cản
                Pt to = null;
                foreach (var (dx, dy) in new[] { (1.0, 0.0), (-1.0, 0.0), (0.0, 1.0), (0.0, -1.0) })
                    if (!PathFind.Blocked(g.Map, p.X + dx * 0.4, p.Y + dy * 0.4) && !PathFind.Blocked(g.Map, p.X + dx * 0.8, p.Y + dy * 0.8)) { to = new Pt(p.X + dx * 0.8, p.Y + dy * 0.8); break; }
                Assert.IsNotNull(to, "không có chỗ trống quanh nhân vật");
                p.Path = new List<Pt> { to }; double m0 = p.Moved; g.Tick(DT); g.Events.Clear();
                return p.Moved - m0;
            }
            double walk = Walk(false), ride = Walk(true);
            Assert.IsTrue(walk > 0); Assert.AreEqual(1 + Mounts.SpeedOf(g.CurMount), ride / walk, 1e-6, "tốc chạy khi cưỡi");
        }

        [Test]
        public void AutoDuongGiaCuoiNgua()
        {
            var c = Chars.SimChar("Auto", BotConfig.DefaultBot()); var g = new Game(c, 7);
            Assert.IsTrue(g.TestBoost("duonggia", "jx18")); g.Dismount(); Assert.IsFalse(g.Riding);
            var b = new LacKiem.Bot.Bot(g); b.Start();
            for (int i = 0; i < 20; i++) { g.Tick(DT); b.Tick(DT); g.Events.Clear(); }
            Assert.IsTrue(g.Riding, "auto Dương Gia không lên ngựa");
        }

        [Test]
        public void SaveBan16()
        {
            var c0 = Chars.SimChar("Cũ", BotConfig.DefaultBot()); var g0 = new Game(c0, 3); Assert.IsTrue(g0.TestBoost("duonggia", "jx17"));
            // Save bản 15 (chưa có trường thú cưỡi): nạp ra danh sách trống, rồi Game cấp lại ngựa thưởng theo cấp
            var o = JObject.Parse(SaveFile.Serialize(c0)); o["v"] = 15.0; o.Remove("mounts"); o.Remove("mount"); o.Remove("riding");
            var c = SaveFile.Parse(o.ToString(Newtonsoft.Json.Formatting.None), NOW);
            Assert.IsNotNull(c); Assert.AreEqual(Chars.SAVE_V, c.V); Assert.AreEqual(0, c.Mounts.Count); Assert.AreEqual("", c.Mount); Assert.IsFalse(c.Riding);
            var g = new Game(c, 3); Assert.IsTrue(c.Mounts.Contains("ma10") && c.Mounts.Contains("ma23")); Assert.AreEqual("ma23", c.Mount);
            // Ghi ra rồi nạp lại giữ nguyên
            g.MountUp(); var js = SaveFile.Serialize(c); StringAssert.Contains("\"mounts\":[\"ma10\",\"ma22\",\"ma23\"],\"mount\":\"ma23\",\"riding\":true", js);
            var d = SaveFile.Parse(js, NOW); Assert.IsTrue(d.Riding && d.Mount == "ma23" && d.Mounts.Count == 3); Assert.AreEqual(js, SaveFile.Serialize(d));
            // Dị dạng: danh sách sai kiểu, id lạ, trùng, ô trỏ con chưa có, cờ cưỡi sai kiểu
            var bad = JObject.Parse(js); bad["mounts"] = new JArray("ma1", 5, "khong_co", "ma1", null); bad["mount"] = "ma2"; bad["riding"] = "có";
            var e = SaveFile.Parse(bad.ToString(Newtonsoft.Json.Formatting.None), NOW);
            Assert.IsNotNull(e); CollectionAssert.AreEqual(new[] { "ma1" }, e.Mounts); Assert.AreEqual("", e.Mount); Assert.IsFalse(e.Riding);
            bad["mounts"] = "ma1"; bad["mount"] = 3; bad["riding"] = true;
            var f = SaveFile.Parse(bad.ToString(Newtonsoft.Json.Formatting.None), NOW);
            Assert.IsNotNull(f); Assert.AreEqual(0, f.Mounts.Count); Assert.AreEqual("", f.Mount); Assert.IsFalse(f.Riding);
        }

        [Test]
        public void ThuVoCongTraLaiNgua()
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 3);
            g.StartTest("duonggia", "jx17"); Assert.IsTrue(g.Riding && c.Mounts.Count > 0);
            g.EndTest(); Assert.AreEqual(0, g.C.Mounts.Count, "thoát thử vẫn giữ ngựa thử"); Assert.IsFalse(g.C.Riding);
        }
    }
}
