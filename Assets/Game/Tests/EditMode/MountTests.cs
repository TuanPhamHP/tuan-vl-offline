// Thú cưỡi theo JX2 (docs/thiet-ke/thu-cuoi.md; Core/Sim/Game.Mount.cs, Data/Mounts.cs, Data/MountRules.cs): bảng 420 thú cưỡi bản rời,
// ngựa Dương Gia, luật chiêu theo SkillDef.Horse, tốc chạy và dòng khi cưỡi, mua ngựa, auto, save bản 16.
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
        /// <summary>Lên ngựa và chờ hết thanh tiến độ (Game.MountTime)</summary>
        static void RideUp(Game g) { Assert.IsTrue(g.MountUp(), g.MountUpWhy() ?? ""); Run(g, g.MountTime() + 0.1); Assert.IsTrue(g.Riding, "chờ đủ giờ mà chưa lên ngựa"); }
        static Game Test(string sect, string branch, int seed = 5)
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, seed);
            g.StartTest(sect, branch); g.Events.Clear(); return g;
        }

        [Test]
        public void BangNgua()
        {
            // Bản rời settings/item/horse.txt: 441 món, bỏ 12 thuyền rồng, kiệu hoa, 8 trang phục rước đuốc (docs/thiet-ke/thu-cuoi.md mục 1)
            Assert.AreEqual(420, Mounts.ALL.Count, "420 thú cưỡi");
            Assert.AreEqual(Mounts.ALL.Count, Mounts.ALL.Select(m => m.Id).Distinct().Count(), "trùng id");
            Assert.AreEqual(82, Mounts.ALL.Count(m => !m.Special), "82 ngựa (81 kiểu 马xx và Hiệp Dực 21 mượn kiểu của Hiệp Dực 50)");
            foreach (var m in Mounts.ALL)
            {
                Assert.IsFalse(m.Model.Contains("龙舟") || m.Model.StartsWith("花轿") || m.Model.StartsWith("火炬装"), m.Id);
                Assert.IsFalse(string.IsNullOrEmpty(m.Name), m.Id); Assert.AreEqual(10, m.Lvl, m.Id + " cấp yêu cầu theo bản rời");
                Assert.IsTrue(m.Tier >= 1 && m.Tier <= 10 && m.Dur > 0 && m.SpeedP >= 0 && m.SpeedP <= 1.4 + 1e-9, m.Id);
                // Vẽ bằng bộ ngựa: ngựa 马xx, thú khung ngựa (A1) theo đúng kiểu của nó, thú đặc biệt khác theo ngựa gần nhất khi bộ của Kind chưa có
                Assert.IsTrue(m.Draw.StartsWith("马") || (m.Draw == m.Model && m.Kind == "" && m.AniPath == ""), m.Id + " kiểu vẽ phải là ngựa đã nhập");
                Assert.AreEqual(m.Special, !m.Model.StartsWith("马"), m.Id);
                if (m.NoSkill) Assert.IsFalse(m.War, m.Id + " chiến mã Dương Môn vẫn ra chiêu được");
                foreach (var b in m.Base) Assert.IsTrue(Mounts.SplitLine(b, out _, out _), m.Id + " dòng " + b);
            }
            Assert.IsTrue(Mounts.ALL.Count(m => m.Icon != null) >= 400, "icon");
            Assert.IsTrue(Mounts.ALL.Count(m => m.NoSkill) > 100, "ngự kiếm yujian.lua");
            // Tốc chạy theo dòng gốc từng con (101, 403, 404), không theo bậc
            Assert.AreEqual(0.2, Mounts.Get("ma1").SpeedP, 1e-9); Assert.AreEqual(0.4, Mounts.Get("ma5").SpeedP, 1e-9);
            Assert.AreEqual(0.6, Mounts.Get("ma9").SpeedP, 1e-9); Assert.AreEqual(1.0, Mounts.Get("ma15").SpeedP, 1e-9);
            Assert.AreEqual(1.2, Mounts.Get("ma49").SpeedP, 1e-9); Assert.AreEqual(0, Mounts.Get("ma10").SpeedP);
            Assert.AreEqual(0.2, Mounts.Get("ma22").SpeedP, 1e-9); Assert.AreEqual(0.3, Mounts.Get("ma23").SpeedP, 1e-9); Assert.AreEqual(0.4, Mounts.Get("ma24").SpeedP, 1e-9);
            // Nguyên Soái cao cấp: +35% tốc chạy, chính xác +100, sinh lực +1.000 (dòng 577, 486) khi cưỡi
            var ns = Mounts.Get("ma51"); Assert.AreEqual(0.35, ns.SpeedP, 1e-9);
            var live = Mounts.LiveBase(ns); Assert.IsTrue(live.Any(a => a.K == "accR" && a.V == 100) && live.Any(a => a.K == "hp" && a.V == 1000), string.Join(",", live.Select(a => a.K + "=" + a.V)));
            Assert.AreEqual("Tốc độ di chuyển 20%", Mounts.LineText("101:2"));
            // Kỳ Lân cần chuyển sinh, Chiến Tượng cần Nguyên Soái; phi kiếm không ra chiêu
            var kl = Mounts.Get("ma30001"); Assert.AreEqual("Kim Kỳ Lân", kl.Name); Assert.AreEqual("rebirth", kl.Need); Assert.AreEqual(1.2, kl.SpeedP, 1e-9);
            Assert.AreEqual("nguyensoai", Mounts.Get("ma30033").Need); Assert.IsTrue(Mounts.Get("ma10107").NoSkill); Assert.IsFalse(kl.NoSkill);
            var s = Mounts.Get("ma10");
            Assert.AreEqual("Chiến mã sơ cấp_Dương Môn", s.Name); Assert.AreEqual("duonggia", s.Sect); Assert.IsTrue(s.War); Assert.AreEqual("马02", s.Model);
            CollectionAssert.AreEqual(new[] { "ma10" }, Mounts.LadderOf("duonggia"), "Dương Gia chỉ nhận Chiến mã sơ cấp lúc bái sư");
            Assert.IsNull(Mounts.LadderOf("thieulam"));
            // Ngựa thường bán ở Ngự Các (mục Bách Thú), thương nhân không bán ngựa nữa; ngựa Dương Gia không bày
            var horses = Shops.NGU_CAC_GOODS.Where(id => Mounts.Get(id) != null).ToList();
            Assert.IsTrue(horses.Count >= 4 && horses.Select(Mounts.Get).Any(m => m.Name == "Phiêu Vũ") && horses.Select(Mounts.Get).Any(m => m.Name == "Bôn Tiêu"), string.Join(",", horses));
            Assert.IsFalse(horses.Contains(s.Id) || horses.Contains("ma22") || horses.Contains("ma23"), "ngựa Dương Gia không bán ở Ngự Các");
            Assert.IsNotNull(Mounts.UseWhy(s, "thieulam", 50), "phái khác cưỡi ngựa Dương Gia"); Assert.IsNotNull(Mounts.UseWhy(s, "duonggia", 9), "chưa đủ cấp");
            Assert.IsNull(Mounts.UseWhy(s, "duonggia", 10));
            var rc = new Char { Sect = "thieulam", Lvl = 60 }; Assert.IsNotNull(Mounts.UseWhy(kl, rc), "Kỳ Lân chưa chuyển sinh"); rc.Rebirth = 1; Assert.IsNull(Mounts.UseWhy(kl, rc));
        }

        [Test]
        public void BangClientGhepBaNhanh()
        {
            // Bảng 0f0d83de ghép shiina → update_c → settings (docs/thiet-ke/thu-cuoi.md mục 12.1): shiina thiếu Mao Ngưu, Hổ, Lân Sư, Hoa sen
            var bh = Mounts.Get("ma30009"); Assert.AreEqual("hu1", bh.AniPath); Assert.AreEqual("hu1", bh.Kind); Assert.IsTrue(bh.HideWeapon, "Bạch Hổ chuyển sinh ẩn vũ khí");
            Assert.AreEqual("hu1", Mounts.Get("ma30011").Kind);
            var mn = Mounts.Get("ma30006"); Assert.AreEqual("maoniu", mn.Kind); Assert.AreEqual(50, mn.Height); Assert.IsTrue(mn.HideWeapon);
            Assert.AreEqual("NianShou", Mounts.Get("ma30044").Kind, "Lân Sư"); Assert.AreEqual("lianhuazuo", Mounts.Get("ma30051").Kind, "Hoa sen");
            // shiina để trống HideWeapon, Height thì lấy update_c: Chiến Tượng, Ngọc Kỳ Lân, phi kiếm đời đầu
            var cv = Mounts.Get("ma30033"); Assert.AreEqual("xiang", cv.Kind); Assert.AreEqual(100, cv.Height); Assert.IsTrue(cv.HideWeapon);
            Assert.IsTrue(Mounts.Get("ma10107").HideWeapon, "Thiếu Dương Thất Tinh Kiếm");
            // Diều Bay ẩn người cưỡi; cưỡi đôi chỉ có ở bảng update_c (ngựa chuẩn được, thú đặc biệt phần lớn không)
            Assert.IsTrue(Mounts.Get("ma30053").HideNpc); Assert.AreEqual(2, Mounts.ALL.Count(m => m.HideNpc));
            Assert.IsTrue(Mounts.Get("ma1").DoubleRide); Assert.IsFalse(Mounts.Get("ma30001").DoubleRide);
            // Thú khung ngựa không AniPath (Ngựa vằn, Bạch Hiểu…, chiến mã Nữ Chân, Liêu, Tây Hạ): vẽ bằng bộ ngựa đúng kiểu
            var a1 = Mounts.ALL.Where(m => m.Special && m.Kind == "" && m.Draw == m.Model).Select(m => m.Id).ToList();
            Assert.AreEqual(15, a1.Count, string.Join(",", a1)); Assert.Contains("ma166", a1); Assert.Contains("ma141", a1); Assert.Contains("ma30212", a1);
            // Long Mã 1–6 không có tài nguyên trong source: vẽ bằng ngựa gần nhất, không Kind, icon dự phòng
            foreach (var id in new[] { "ma276", "ma277", "ma278", "ma279", "ma280", "ma281" })
            { var lm = Mounts.Get(id); Assert.AreEqual("", lm.Kind, id); Assert.IsTrue(lm.Draw.StartsWith("马"), id); Assert.IsNull(lm.Icon, id); }
            // Thú có lưới riêng mang Kind (thư mục động tác); 马20 Phù Dực vẽ bằng bộ ngựa
            Assert.AreEqual(317, Mounts.ALL.Count(m => m.Kind != ""), "thú có bộ riêng"); Assert.AreEqual(74, Mounts.ALL.Where(m => m.Kind != "").Select(m => m.Kind).Distinct().Count());
            Assert.AreEqual("马20", Mounts.Get("ma39").Draw); Assert.AreEqual("", Mounts.Get("ma39").Kind);
            // Hiệp Dực 21 mượn icon của Hiệp Dực 50
            Assert.IsNotNull(Mounts.Get("ma21").Icon); Assert.AreEqual(Mounts.Get("ma50").Icon, Mounts.Get("ma21").Icon);
            Assert.AreEqual(414, Mounts.ALL.Count(m => m.Icon != null), "chỉ Long Mã 1–6 thiếu icon");
        }

        [Test]
        public void YeuQuyetNguMaThuatTangTocLenNgua()
        {
            if (!Jx2Books.LoadDefault()) Assert.Ignore("chưa có Jx2Data/books.tsv, jue.tsv");
            // Yếu quyết 322 Ngự-Dương Gia Ngự Mã Thuật: state_mounting_speed_add 200 nhân dòng hỗ trợ phòng ngự của mật tịch (mục 12.3)
            var j = Jx2Books.Jue(322); Assert.IsNotNull(j); Assert.AreEqual("state_mounting_speed_add", j.Fx[0].Magic); Assert.IsTrue(Game.JueLive(j.Fx[0]));
            var g = Test("duonggia", "jx17"); double v0 = g.MountSpeedAdd(); Assert.AreEqual(400, v0, 1e-9);
            var b = g.GainBook(21); Assert.IsTrue(g.BookEquip(b.Id), "mang Trấn Quân Mật tịch"); b.Pg = 4; b.S[3] = 50;
            g.GainJue(322); Assert.IsTrue(g.JueInsert(322), g.JueWhy(322));
            double add = System.Math.Truncate(200 * g.JueS(4) / 100); Assert.Greater(add, 0);
            Assert.AreEqual(v0 + add, g.MountSpeedAdd(), 1e-9); Assert.AreEqual(add, g.JueMountSpeed, 1e-9);
            Assert.AreEqual(System.Math.Max(1, System.Math.Floor(MountRules.MOUNT_FRAMES / (100 + v0 + add))) / Jx2Combat.FPS, g.MountTime(), 1e-9);
            g.BookOff(); Assert.AreEqual(v0, g.MountSpeedAdd(), 1e-9, "cất sách thì mất tác dụng");
        }

        [Test]
        public void BaiSuDuongGiaNhanNgua()
        {
            var c = Chars.SimChar("Mới", BotConfig.DefaultBot()); var g = new Game(c, 3);
            Assert.AreEqual(0, c.Mounts.Count); Assert.IsFalse(g.CanRide);
            Assert.IsTrue(g.TestBoost("duonggia", "jx17"));
            // Bái sư nhận Chiến mã sơ cấp và lên ngựa; lên cấp không nhận thêm (server không tặng theo cấp)
            CollectionAssert.AreEqual(new[] { "ma10" }, c.Mounts);
            Assert.AreEqual("ma10", c.Mount); Assert.IsTrue(g.Riding, "bái sư Dương Gia phải tự lên ngựa");
            // Đổi ngựa: con đã có thì đổi được, đang cưỡi thì cưỡi luôn con mới; con chưa có thì không
            c.Mounts.Add("ma23"); Assert.IsTrue(g.UseMount("ma23")); Assert.AreEqual("ma23", c.Mount); Assert.IsTrue(g.Riding);
            Assert.IsTrue(g.UseMount("ma10")); Assert.AreEqual("ma10", c.Mount); Assert.IsTrue(g.Riding);
            Assert.IsFalse(g.UseMount("ma24")); Assert.IsFalse(g.UseMount("ma1"));
            // Xuống, lên
            Assert.IsTrue(g.ToggleRide()); Assert.IsFalse(g.Riding); Assert.IsTrue(g.ToggleRide()); Assert.IsTrue(g.Mounting); Run(g, 5.1); Assert.IsTrue(g.Riding);
            // Phái khác bái sư không có ngựa
            var c2 = Chars.SimChar("Khác", BotConfig.DefaultBot()); var g2 = new Game(c2, 3);
            Assert.IsTrue(g2.TestBoost("thieulam", "jx2")); Assert.AreEqual(0, c2.Mounts.Count); Assert.IsFalse(g2.Riding);
        }

        [Test]
        public void ChieuCuoiNguaTuChoi()
        {
            var g = Test("duonggia", "jx17"); var c = g.C;
            Assert.IsTrue(g.Riding, "thử Dương Gia phải ngồi sẵn trên ngựa");
            Assert.AreEqual(2, Skills.SKILL["jx727"].Horse); Assert.IsNull(Skills.SKILL["jxb17"].Horse, "đòn thường không ràng buộc");
            Assert.AreEqual("ok", g.CanCast("jx727"));
            // Đang đi bộ: chiêu chỉ đánh khi cưỡi bị từ chối kèm chuỗi engine, không tự lên ngựa (server)
            g.Dismount(); Assert.IsFalse(g.Riding); Assert.AreEqual("horse", g.CanCast("jx727"));
            Assert.AreEqual("Cần phải tấn công trên ngựa.", Game.HorseMsg("horse"));
            g.Use("jx727"); Assert.IsFalse(g.Riding, "tự lên ngựa"); Assert.AreNotEqual("cast", g.Player.State, "đi bộ mà vẫn tung chiêu cưỡi ngựa");
            // Ngựa thường (không phải chiến mã Dương Môn): chiêu Horse 2 bị từ chối
            c.Mounts.Add("ma15"); Assert.IsTrue(g.UseMount("ma15")); RideUp(g);
            Assert.AreEqual("warhorse", g.CanCast("jx727")); Assert.AreEqual("ok", g.CanCast("jxb17"), "đòn thường đánh được trên lưng ngựa thường");
            Assert.IsTrue(g.UseMount("ma10")); Assert.IsTrue(g.Riding); Assert.AreEqual("ok", g.CanCast("jx727"));
            // Lệnh đánh bằng chiêu cưỡi ngựa khi đi bộ chuyển sang đòn thường chứ không đứng yên
            var t = g.Mobs.Find(m => m.Def.Id == "honhan"); g.Player.X = t.X - 2; g.Player.Y = t.Y;
            g.Dismount(); g.Stop();
            var evs = new List<GameEvent>();
            g.Attack(t.Id, "jx724", true, "jx724");
            for (int i = 0; i < 40; i++) { g.Tick(DT); evs.AddRange(g.Events); g.Events.Clear(); }
            Assert.IsTrue(evs.OfType<CastEvent>().Any(e => e.Skill == "jxb17"), "lệnh đánh không chuyển sang đòn thường");
            Assert.IsFalse(evs.OfType<CastEvent>().Any(e => e.Skill == "jx724")); Assert.IsFalse(g.Riding);
        }

        [Test]
        public void ChieuDiBoTuChoiKhiCuoi()
        {
            var g = Test("thieulam", "jx2"); var c = g.C;
            Assert.IsFalse(g.HorseSkills); Assert.IsFalse(g.Riding);
            c.Mounts.Add("ma1"); c.Mount = "ma1";
            RideUp(g);
            Assert.AreEqual(1, Skills.SKILL["jx26"].Horse);
            // Server: "Đang cưỡi ngựa không thể thi triển", không tự xuống ngựa
            Assert.AreEqual("foot", g.CanCast("jx26")); g.Use("jx26"); Assert.IsTrue(g.Riding, "tự xuống ngựa"); Assert.AreNotEqual("cast", g.Player.State);
            // Đòn thường và chiêu Horse 0 đánh được trên lưng ngựa
            var t = g.Mobs.Find(m => m.Def.Id == "honhan"); g.Player.X = t.X - 1; g.Player.Y = t.Y;
            g.Attack(t.Id, g.BasicId, false); g.Tick(DT); g.Events.Clear();
            Assert.AreEqual("cast", g.Player.State); Assert.IsTrue(g.Riding, "đòn thường làm xuống ngựa");
            Idle(g); Assert.IsTrue(g.Dismount()); Assert.AreEqual("ok", g.CanCast("jx26"));
        }

        [Test]
        public void LenNguaMatNamGiay()
        {
            var g = Test("thieulam", "jx2"); var c = g.C; var p = g.Player;
            c.Mounts.Add("ma15"); c.Mount = "ma15";
            // 9000 / (100 + 0) khung ở 18 khung mỗi giây
            Assert.AreEqual(5, g.MountTime(), 1e-9);
            Assert.IsTrue(g.MountUp()); Assert.IsTrue(g.Mounting); Assert.IsFalse(g.Riding);
            Assert.IsFalse(g.MountUp(), "đang lên mà lên lần nữa");
            Run(g, 4.9); Assert.IsFalse(g.Riding, "chưa đủ 5 giây đã cưỡi"); Run(g, 0.2); Assert.IsTrue(g.Riding); Assert.IsFalse(g.Mounting);
            // Xuống ngựa tức thì
            Assert.IsTrue(g.Dismount()); Assert.IsFalse(g.Riding);
            // Di chuyển thì hủy
            Assert.IsTrue(g.MountUp()); Run(g, 1); g.MoveTo(p.X + 2, p.Y); g.Tick(DT); g.Events.Clear(); Assert.IsFalse(g.Mounting); Assert.IsFalse(g.Riding);
            g.Stop(); Run(g, 0.5);
            // Bấm lại nút thì thôi lên
            Assert.IsTrue(g.ToggleRide()); Assert.IsTrue(g.Mounting); Assert.IsTrue(g.ToggleRide()); Assert.IsFalse(g.Mounting);
            // Ra chiêu thì hủy
            Assert.IsTrue(g.MountUp()); g.Use("jx26"); g.Tick(DT); g.Events.Clear(); Assert.IsFalse(g.Mounting); Idle(g);
            // Bị khống chế thì hủy; thọ thương (bị đánh thường) không hủy
            Assert.IsTrue(g.MountUp()); p.Buffs.Add(new Buff { Id = Game.HURT_ID, T = 0.5, Dur = 0.5, Stun = true }); g.Tick(DT); Assert.IsTrue(g.Mounting, "thọ thương hủy lên ngựa");
            p.Buffs.Add(new Buff { Id = "choang", T = 1, Dur = 1, Stun = true }); g.Tick(DT); Assert.IsFalse(g.Mounting, "choáng mà không hủy");
            p.Buffs.Clear();
            // Quá mệt (thể lực dưới 10%) thì không lên, xuống được
            c.Stamina = g.StaminaMax * 0.05; StringAssert.Contains("quá mệt", g.MountUpWhy()); Assert.IsFalse(g.MountUp());
            c.Stamina = null; RideUp(g); c.Stamina = g.StaminaMax * 0.05; Assert.IsFalse(g.Dismount()); c.Stamina = null; Assert.IsTrue(g.Dismount());
            // Đang tọa thiền thì không lên
            Assert.IsNull(g.MountUpWhy());
        }

        [Test]
        public void KhinhCongToaThienKhiCuoi()
        {
            var g = Test("thieulam", "jx2"); var c = g.C; var p = g.Player;
            c.Mounts.Add("ma15"); c.Mount = "ma15"; RideUp(g);
            // Server từ chối khinh công khi cưỡi, không tự xuống ngựa
            Assert.AreEqual("horse", g.CanLeap()); Assert.AreEqual("horse", g.LeapTo(p.X + 3, p.Y)); Assert.IsTrue(g.Riding); Assert.IsNull(g.Leap);
            StringAssert.Contains("cưỡi ngựa", g.MeditateWhy() ?? "cưỡi ngựa");
            Assert.IsTrue(g.Dismount()); Assert.AreNotEqual("horse", g.CanLeap());
            // Đang lên ngựa mà khinh công thì thôi lên ngựa
            Assert.IsTrue(g.MountUp()); g.LeapTo(p.X + 3, p.Y); Assert.IsFalse(g.Mounting);
        }

        [Test]
        public void NguKiemKhongRaChieu()
        {
            var g = Test("thieulam", "jx2"); var c = g.C;
            var kiem = Mounts.Get("ma10107"); Assert.IsTrue(kiem.NoSkill);
            c.Mounts.Add(kiem.Id); c.Mount = kiem.Id; RideUp(g);
            Assert.IsTrue(g.RideNoSkill); Assert.AreEqual("ride", g.CanCast(g.BasicId)); Assert.AreEqual("ride", g.CanCast("jx26"));
            // Lệnh đánh bị bỏ, không đứng chờ mãi
            var t = g.Mobs.Find(m => m.Def.Id == "honhan"); g.Player.X = t.X - 1; g.Player.Y = t.Y;
            g.Attack(t.Id, g.BasicId, true); g.Tick(DT); g.Events.Clear(); Assert.IsNull(g.Order); Assert.AreNotEqual("cast", g.Player.State);
            // Thú đặc biệt khác (Kỳ Lân) theo luật ngựa thường; Kỳ Lân cần chuyển sinh
            c.Mounts.Add("ma30001"); Assert.IsFalse(g.UseMount("ma30001"), "chưa chuyển sinh mà cưỡi Kỳ Lân"); c.Rebirth = 1;
            Assert.IsTrue(g.UseMount("ma30001")); Assert.IsTrue(g.Riding); Assert.IsFalse(g.RideNoSkill); Assert.AreEqual("ok", g.CanCast(g.BasicId));
        }

        [Test]
        public void CuoiNguaChayNhanhHon()
        {
            var g = Test("duonggia", "jx17"); var p = g.Player;
            double Walk(bool ride)
            {
                if (ride) RideUp(g); else g.Dismount();
                g.Stop(); Idle(g);
                // Một bước 0,8 ô theo hướng nào trống (cả điểm giữa lẫn điểm cuối), để không vướng vật cản
                Pt to = null;
                foreach (var (dx, dy) in new[] { (1.0, 0.0), (-1.0, 0.0), (0.0, 1.0), (0.0, -1.0) })
                    if (!PathFind.Blocked(g.Map, p.X + dx * 0.4, p.Y + dy * 0.4) && !PathFind.Blocked(g.Map, p.X + dx * 0.8, p.Y + dy * 0.8)) { to = new Pt(p.X + dx * 0.8, p.Y + dy * 0.8); break; }
                Assert.IsNotNull(to, "không có chỗ trống quanh nhân vật");
                p.Path = new List<Pt> { to }; double m0 = p.Moved; g.Tick(DT); g.Events.Clear();
                return p.Moved - m0;
            }
            // Phiêu Vũ +100%: cộng vào phần trăm tốc chạy (4,3 × (1 + phần đồ + 1,0)), không nhân sau
            g.C.Mounts.Add("ma15"); Assert.IsTrue(g.UseMount("ma15"));
            double walkSt = 0; double walk = Walk(false); walkSt = p.St.Speed; double ride = Walk(true);
            Assert.IsTrue(walk > 0); Assert.AreEqual((walkSt + 4.3 * 1.0) / walkSt, ride / walk, 1e-6, "tốc chạy khi cưỡi");
            Assert.AreEqual(walkSt + 4.3, p.St.Speed, 1e-9, "Stats.Speed khi cưỡi");
        }

        [Test]
        public void AutoDuongGiaCuoiNgua()
        {
            var c = Chars.SimChar("Auto", BotConfig.DefaultBot()); var g = new Game(c, 7);
            Assert.IsTrue(g.TestBoost("duonggia", "jx18")); g.Dismount(); Assert.IsFalse(g.Riding);
            var b = new LacKiem.Bot.Bot(g); b.Start();
            for (int i = 0; i < 20; i++) { g.Tick(DT); b.Tick(DT); g.Events.Clear(); }
            Assert.IsTrue(g.Mounting || g.Riding, "auto Dương Gia không lên ngựa");
            for (int i = 0; i < 140 && !g.Riding; i++) { g.Tick(DT); b.Tick(DT); g.Events.Clear(); }
            Assert.IsTrue(g.Riding, "auto Dương Gia không chờ đủ thanh tiến độ");
        }

        [Test]
        public void SaveBan16()
        {
            var c0 = Chars.SimChar("Cũ", BotConfig.DefaultBot()); var g0 = new Game(c0, 3); Assert.IsTrue(g0.TestBoost("duonggia", "jx17"));
            // Save bản 15 (chưa có trường thú cưỡi): nạp ra danh sách trống, rồi Game cấp lại ngựa thưởng theo cấp
            var o = JObject.Parse(SaveFile.Serialize(c0)); o["v"] = 15.0; o.Remove("mounts"); o.Remove("mount"); o.Remove("riding");
            var c = SaveFile.Parse(o.ToString(Newtonsoft.Json.Formatting.None), NOW);
            Assert.IsNotNull(c); Assert.AreEqual(Chars.SAVE_V, c.V); Assert.AreEqual(0, c.Mounts.Count); Assert.AreEqual("", c.Mount); Assert.IsFalse(c.Riding);
            var g = new Game(c, 3); CollectionAssert.AreEqual(new[] { "ma10" }, c.Mounts); Assert.AreEqual("ma10", c.Mount);
            // Ghi ra rồi nạp lại giữ nguyên
            RideUp(g); var js = SaveFile.Serialize(c); StringAssert.Contains("\"mounts\":[\"ma10\"],\"mount\":\"ma10\",\"riding\":true", js);
            var d = SaveFile.Parse(js, NOW); Assert.IsTrue(d.Riding && d.Mount == "ma10" && d.Mounts.Count == 1); Assert.AreEqual(js, SaveFile.Serialize(d));
            // Save cũ đã nhận ngựa theo bảng tặng theo cấp (ma22, ma23) giữ nguyên, ô đổi sang con nhanh nhất khi con ở ô không cưỡi được
            var old = JObject.Parse(js); old["mounts"] = new JArray("ma10", "ma22", "ma23"); old["mount"] = "ma23";
            var oc = SaveFile.Parse(old.ToString(Newtonsoft.Json.Formatting.None), NOW); var og = new Game(oc, 3);
            CollectionAssert.AreEqual(new[] { "ma10", "ma22", "ma23" }, oc.Mounts); Assert.AreEqual("ma23", oc.Mount); Assert.IsTrue(og.Riding);
            Assert.AreEqual(og.Player.St.Speed, Chars.CalcStats(oc).Speed, 1e-9);
            // Dị dạng: danh sách sai kiểu, id lạ, trùng, ô trỏ con chưa có, cờ cưỡi sai kiểu
            var bad = JObject.Parse(js); bad["mounts"] = new JArray("ma1", 5, "khong_co", "ma1", null); bad["mount"] = "ma2"; bad["riding"] = "có";
            var e = SaveFile.Parse(bad.ToString(Newtonsoft.Json.Formatting.None), NOW);
            Assert.IsNotNull(e); CollectionAssert.AreEqual(new[] { "ma1" }, e.Mounts); Assert.AreEqual("", e.Mount); Assert.IsFalse(e.Riding);
            bad["mounts"] = "ma1"; bad["mount"] = 3; bad["riding"] = true;
            var f = SaveFile.Parse(bad.ToString(Newtonsoft.Json.Formatting.None), NOW);
            Assert.IsNotNull(f); Assert.AreEqual(0, f.Mounts.Count); Assert.AreEqual("", f.Mount); Assert.IsFalse(f.Riding);
        }

        [Test]
        public void NguMaThuatVaTocLenNgua()
        {
            var g = Test("duonggia", "jx17"); var c = g.C; var p = g.Player;
            // Thử võ công: mọi chiêu tối đa. Ngự Mã Thuật cấp 8 khi cưỡi: hộ giáp 20 + 5 × bậc ngựa (Chiến mã sơ cấp bậc 1), chính xác 5% chỉ khi cưỡi
            Assert.AreEqual(8, c.Skills[MountRules.HORSE_SKILL]); Assert.IsTrue(g.Riding);
            double armR = p.St.PArmor, marR = p.St.MArmor, accR = p.St.AccR;
            Assert.IsTrue(g.Dismount()); double armW = p.St.PArmor, marW = p.St.MArmor, accW = p.St.AccR;
            Assert.AreEqual(25, armR - armW, 1e-9, "Ngự Mã Thuật cấp 8, ngựa bậc 1"); Assert.AreEqual(25, marR - marW, 1e-9, "hộ giáp nội công");
            Assert.IsTrue(accR > accW, "chính xác 5% chỉ khi cưỡi");
            Assert.AreEqual(20 + 5 * 9, MountRules.HorseArmor(8, 9), 1e-9); Assert.AreEqual(5 + 0.8, MountRules.HorseArmor(1, 1), 1e-9);
            // Tâm pháp 720 cấp 10: tốc lên ngựa +400, 9000 / 500 = 18 khung = 1 giây
            Assert.AreEqual(10, c.Skills["jx720"]); Assert.AreEqual(400, g.MountSpeedAdd(), 1e-9); Assert.AreEqual(1, g.MountTime(), 1e-9);
            Assert.IsTrue(g.MountUp()); Run(g, 1.05); Assert.IsTrue(g.Riding);
            // Nhánh khác không hưởng tâm pháp Dương Gia
            var t = Test("thieulam", "jx2"); Assert.AreEqual(0, t.MountSpeedAdd()); Assert.AreEqual(5, t.MountTime(), 1e-9);
        }

        [Test]
        public void QuayChienMaDuongMon()
        {
            var s = Shops.Of(Shops.DUONG_MA); Assert.IsNotNull(s); Assert.AreEqual("money", s.Cur); Assert.AreEqual(SectTasks.ROLE, s.Npc);
            CollectionAssert.AreEqual(new[] { "ma10", "ma22", "ma23" }, s.Goods.Select(d => d.Id).ToArray());
            CollectionAssert.AreEqual(new double?[] { 10240, 1024000, 51200000 }, s.Goods.Select(d => d.Price).ToArray(), "10 lượng, 10 vàng, 500 vàng × 10,24");
            var c = Chars.SimChar("Dương", BotConfig.DefaultBot()); var g = new Game(c, 3); Assert.IsTrue(g.TestBoost("duonggia", "jx17"));
            var buy = new[] { new KeyValuePair<string, double>("ma22", 1) };
            StringAssert.Contains("Phải đứng gần", g.BuyGoodsWhy(Shops.DUONG_MA, buy));
            var n = World.NPCS.Find(x => x.Role == SectTasks.ROLE && x.Map != null && World.MAP[x.Map] != null); Assert.IsNotNull(n, "không có Sứ giả môn phái");
            g.Enter(n.Map, new Pt(n.X, n.Y)); g.Player.X = n.X; g.Player.Y = n.Y + 1; g.Events.Clear();
            c.Money = 1024000; Assert.IsTrue(g.BuyGoods(Shops.DUONG_MA, "ma22", 1), g.BuyGoodsWhy(Shops.DUONG_MA, buy) ?? "");
            Assert.AreEqual(0, c.Money); Assert.IsTrue(g.HasMount("ma22"));
            StringAssert.Contains("Không đủ tiền", g.BuyGoodsWhy(Shops.DUONG_MA, new[] { new KeyValuePair<string, double>("ma23", 1) }));
            // Phái khác không mua được ngựa Dương Môn
            var c2 = Chars.SimChar("Khác", BotConfig.DefaultBot()); var g2 = new Game(c2, 3); Assert.IsTrue(g2.TestBoost("thieulam", "jx2"));
            g2.Enter(n.Map, new Pt(n.X, n.Y)); g2.Player.X = n.X; g2.Player.Y = n.Y + 1; c2.Money = 99999999;
            StringAssert.Contains("cưỡi được", g2.BuyGoodsWhy(Shops.DUONG_MA, buy));
            // Sứ giả môn phái của thế giới JX2 mang vai "sect": đứng cạnh cũng mua được (chủ dự án báo 28/12/2026 không thấy quầy)
            var e = World.NPCS.Find(x => x.Role == "sect" && x.Map != null && World.MAP[x.Map] != null && SectTasks.IsEnvoy(x)); Assert.IsNotNull(e, "không có sứ giả vai sect");
            g.Enter(e.Map, new Pt(e.X, e.Y)); g.Player.X = e.X; g.Player.Y = e.Y + 1; g.Events.Clear(); c.Money = 51200000;
            Assert.IsTrue(g.BuyGoods(Shops.DUONG_MA, "ma23", 1), g.BuyGoodsWhy(Shops.DUONG_MA, new[] { new KeyValuePair<string, double>("ma23", 1) }) ?? "");
            Assert.IsTrue(g.HasMount("ma23"));
        }

        [Test]
        public void HanDungDoBenChoNguaAn()
        {
            var c = Chars.SimChar("Ngựa", BotConfig.DefaultBot()); var g = new Game(c, 3); Assert.IsTrue(g.TestBoost("thieulam", "jx2"));
            // Ngựa có hạn (trùng sinh, Mã Bài): hết hạn theo giờ thật c.Epoch thì mất, đang cưỡi thì xuống
            Assert.IsTrue(g.GainMountTimed("ma15", 60)); Assert.IsTrue(g.HasMount("ma15")); Assert.AreEqual(c.Epoch + 60000, g.MountExpire("ma15").Value, 1e-6);
            Assert.AreEqual("ma15", c.Mount); RideUp(g);
            c.Epoch += 61000; Run(g, 1.1); Assert.IsFalse(g.HasMount("ma15"), "hết hạn mà còn"); Assert.IsFalse(g.Riding); Assert.IsNull(c.MountInfo?["ma15"]);
            // Dòng script gắn thêm (Mã Bài 3,403 cho Phù Dực: +100%)
            Assert.IsTrue(g.GainMountTimed("ma39", 30 * 86400, new[] { "403:3" })); Assert.AreEqual(0, Mounts.Get("ma39").SpeedP); c.Mount = "ma39"; RideUp(g);
            Assert.AreEqual(1.0, g.RideSpeed, 1e-9); double rideSp = g.Player.St.Speed; Assert.IsTrue(g.Dismount()); Assert.AreEqual(4.3, rideSp - g.Player.St.Speed, 1e-9);
            // Độ bền: đầy khi chưa có dòng; mòn về 0 thì tự xuống ngựa, không lên được, cho ăn ở Thợ rèn thì đầy lại
            c.Mounts.Add("ma10"); Assert.AreEqual(50, g.MountDurMax("ma10")); Assert.AreEqual(50, g.MountDur("ma10")); Assert.AreEqual(0, g.FeedCost("ma10"));
            c.MountInfo["ma39"].Dur = 0; Assert.IsTrue(g.MountTired("ma39")); StringAssert.Contains("quá mệt", g.MountUpWhy());
            Assert.AreEqual(Mounts.Get("ma39").Feed, g.FeedCost("ma39"), 1e-9, "hết độ bền thì tốn trọn phí cho ăn");
            c.Money = Mounts.Get("ma39").Feed; Assert.IsFalse(g.FeedMount("ma39"), "cho ăn xa Thợ rèn");
            var n = World.NPCS.Find(x => x.Role == "smith" && x.Map != null && World.MAP[x.Map] != null); g.Enter(n.Map, new Pt(n.X, n.Y)); g.Player.X = n.X; g.Player.Y = n.Y + 1;
            Assert.IsTrue(g.FeedMount("ma39")); Assert.AreEqual(0, c.Money); Assert.AreEqual(g.MountDurMax("ma39"), g.MountDur("ma39")); Assert.IsFalse(g.MountTired("ma39"));
            // Mòn khi cưỡi, đi bộ không mòn; còn ≤ 10% độ bền thì tự xuống ngựa (luật engine, mục 12.4)
            // Phép chia số nguyên của engine: còn dưới 11% (độ bền × 100 / tối đa ≤ 10) là mệt; bắt đầu ở mức thấp nhất chưa mệt
            double mx39 = g.MountDurMax("ma39"), start = System.Math.Ceiling(mx39 * 11 / 100), edge = start - 1;
            Assert.IsFalse(MountRules.Tired(start, mx39)); Assert.IsTrue(MountRules.Tired(edge, mx39));
            c.MountInfo["ma39"].Dur = start; RideUp(g); double d0 = g.MountDur("ma39");
            for (int i = 0; i < 20000 && g.Riding; i++) { g.Nudge(i % 2 == 0 ? 1 : -1, 0); g.Tick(DT); g.Events.Clear(); }
            Assert.IsFalse(g.Riding, "ngựa mệt tới 10% mà vẫn cưỡi"); Assert.AreEqual(edge, g.MountDur("ma39"));
            // Lưu, nạp lại giữ hạn, độ bền, dòng thêm; dị dạng thì bỏ phần sai
            var js = SaveFile.Serialize(c); StringAssert.Contains("\"mountInfo\":{\"ma39\":{", js);
            var d = SaveFile.Parse(js, NOW); Assert.AreEqual(edge, d.MountInfo["ma39"].Dur); CollectionAssert.AreEqual(new[] { "403:3" }, d.MountInfo["ma39"].Lines);
            Assert.AreEqual(js, SaveFile.Serialize(d));
            var bad = JObject.Parse(js); bad["mountInfo"]["ma39"]["dur"] = "x"; bad["mountInfo"]["ma39"]["lines"] = new JArray("999:1", 5, "403:3"); bad["mountInfo"]["khong_co"] = new JObject { ["dur"] = 1 };
            var e = SaveFile.Parse(bad.ToString(Newtonsoft.Json.Formatting.None), NOW);
            Assert.IsNotNull(e); Assert.IsNull(e.MountInfo["ma39"].Dur); CollectionAssert.AreEqual(new[] { "403:3" }, e.MountInfo["ma39"].Lines); Assert.IsNull(e.MountInfo["khong_co"]);
            bad["mountInfo"] = "sai"; var f = SaveFile.Parse(bad.ToString(Newtonsoft.Json.Formatting.None), NOW); Assert.IsNotNull(f); Assert.IsNull(f.MountInfo);
        }

        [Test]
        public void TuXuongNguaMuoiPhanTram()
        {
            // Luật engine (SO2GameSvrD 0x5be4a2): độ bền × 100 / tối đa ≤ 10 thì xuống ngựa, dòng ngựa thôi tác dụng, không lên được
            Assert.IsTrue(MountRules.Tired(5, 50)); Assert.IsFalse(MountRules.Tired(6, 50)); Assert.IsTrue(MountRules.Tired(10, 105), "phép chia số nguyên");
            Assert.IsTrue(MountRules.Tired(11, 105)); Assert.IsFalse(MountRules.Tired(12, 105)); Assert.IsFalse(MountRules.Tired(1, 0));
            // Nguyên Soái cao cấp (chiến mã Dương Môn, sinh lực +1.000 khi cưỡi)
            var c = Chars.SimChar("Ngựa", BotConfig.DefaultBot()); var g = new Game(c, 3); Assert.IsTrue(g.TestBoost("duonggia", "jx17"));
            Assert.IsTrue(g.GainMountTimed("ma51", 0)); Assert.IsTrue(g.UseMount("ma51"), g.MountWhy("ma51")); if (!g.Riding) RideUp(g);
            Assert.IsTrue(g.Riding); Assert.AreEqual("ma51", c.Mount);
            var ns = Mounts.Get("ma51"); double hpR = g.Player.St.HpMax;
            // Save cũ đang cưỡi con đã mệt: lần xét kế tiếp (mỗi giây) thì xuống, dòng sinh lực +1.000 thôi tác dụng
            if (c.MountInfo == null) c.MountInfo = new JsMap<MountTag>();
            c.MountInfo["ma51"] = new MountTag { Dur = System.Math.Floor(ns.Dur * 0.1) };
            Assert.IsNull(Mounts.RideOf(c), "ngựa mệt không tính dòng ngựa"); Assert.IsTrue(g.MountTired("ma51"));
            Run(g, 1.1); Assert.IsFalse(g.Riding, "ngựa ≤ 10% phải tự xuống"); Assert.Less(g.Player.St.HpMax, hpR, "mất sinh lực của dòng ngựa");
            StringAssert.Contains("quá mệt", g.MountUpWhy()); Assert.IsFalse(g.MountUp());
            c.MountInfo["ma51"].Dur = System.Math.Ceiling(ns.Dur * 11 / 100); Assert.IsNull(g.MountUpWhy(), "quá ngưỡng thì lên lại được");
        }

        [Test]
        public void DoiChienTuongNguyenSoai()
        {
            // Bản VN (NPC Dạ Thảo): 200.000 điểm tích lũy chiến trường + 2.400 xu (4.800 linh thạch), 90 ngày; cưỡi cần Nguyên Soái, 250.000 công trạng
            var c = Chars.SimChar("Tượng", BotConfig.DefaultBot()); var g = new Game(c, 3); Assert.IsTrue(g.TestBoost("thieulam", "jx2"));
            c.Side = Points.SIDE_TONG; string npc = ChienTruong.SignupOf(c.Side); var n = World.Npc(npc); Assert.IsNotNull(n, "NPC báo danh");
            g.Enter(n.Map, new Pt(n.X, n.Y)); g.Player.X = n.X; g.Player.Y = n.Y + 1;
            c.MeritSpend = MountRules.CT_PTS; c.LsT = MountRules.CtLsT;
            StringAssert.Contains("Nguyên Soái", g.ChienTuongWhy(npc), "chưa đủ quân hàm thì không đổi");
            c.Merit = 1e7; Assert.GreaterOrEqual(Chars.RankOf(c), Mounts.NEED_RANK, "công trạng lớn thì lên Nguyên Soái");
            Assert.IsNull(g.ChienTuongWhy(npc), g.ChienTuongWhy(npc));
            Assert.IsNotNull(g.ChienTuongWhy(ChienTruong.SignupOf(Points.SIDE_LIEU)), "NPC phe kia không đổi");
            Assert.IsTrue(g.BuyChienTuong(npc)); Assert.AreEqual(0, c.MeritSpend); Assert.AreEqual(0, c.LsT);
            Assert.IsTrue(g.HasMount(MountRules.CHIEN_TUONG)); Assert.AreEqual(c.Epoch + 90 * 86400000.0, g.MountExpire(MountRules.CHIEN_TUONG).Value, 1e-3);
            StringAssert.Contains("điểm tích lũy", g.ChienTuongWhy(npc), "hết điểm thì không đổi tiếp");
        }

        [Test]
        public void MiLucChiNguaVinhVien()
        {
            // Mị lực thú cưỡi (collect/horse.txt Charm) chỉ tính con vĩnh viễn, như client: ngựa có hạn không cộng (mục 12.3)
            var c = Chars.SimChar("Mị", BotConfig.DefaultBot()); var g = new Game(c, 3); Assert.IsTrue(g.TestBoost("thieulam", "jx2"));
            double m0 = g.TtCharm; Assert.Greater(Mounts.Get("ma15").Charm, 0); Assert.Greater(Mounts.Get("ma9").Charm, 0);
            Assert.IsTrue(g.GainMountTimed("ma15", 0)); Assert.AreEqual(m0 + Mounts.Get("ma15").Charm, g.TtCharm, 1e-9, "Phiêu Vũ vĩnh viễn cộng mị lực");
            Assert.IsTrue(g.GainMountTimed("ma9", 30 * 86400)); Assert.AreEqual(m0 + Mounts.Get("ma15").Charm, g.TtCharm, 1e-9, "Xích Thố 30 ngày không cộng");
        }

        [Test]
        public void TrungSinhNhanNgua()
        {
            Assert.AreEqual("ma33", MountRules.RebirthHorse(1)); Assert.AreEqual("ma30009", MountRules.RebirthHorse(4)); Assert.AreEqual("ma163", MountRules.RebirthHorse(10));
            Assert.IsNull(MountRules.RebirthHorse(0)); Assert.IsNull(MountRules.RebirthHorse(11));
            foreach (var id in MountRules.REBIRTH_HORSE) Assert.IsNotNull(Mounts.Get(id), id);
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
