// Port của test/sect.ts: Tân Thủ bái sư nhập môn và auto tự nhập phái. Phần cần Game, Bot để trong #if GAME_READY.
using System.Linq;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class SectTests
    {
        [Test]
        public void NhanVatMoiLaTanThu()
        {
            // Nhân vật mới là thỏ: Tân Thủ, chỉ có chiêu tân thủ
            var c = Chars.SimChar("Tân Thủ", BotConfig.DefaultBot(), "tho");
            Assert.IsTrue(c.Sect == "tanthu" && string.Join(",", c.Skills.Keys()) == "tt1", $"khởi đầu {c.Sect} {string.Join(",", c.Skills.Keys())}");
            Assert.AreEqual("tho", Chars.LookOf(c).Species, "ngoại hình chưa là thỏ");
        }

        [Test]
        public void KhongCamVuKhiHopPhaiThiKhongRaChieu()
        {
            // Chủ dự án 24/12/2026: mỗi phái chỉ đeo đúng vũ khí của phái; không đeo vũ khí thì không thi triển được chiêu (đòn thường vẫn đánh)
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 5); Assert.IsTrue(g.TestBoost("thieulam", "votong"));
            var sk = g.MySkills.Find(s => s.Kind != "passive" && s.Id != g.BasicId && g.SkillLv(s.Id) > 0 && !s.Gather && (s.Qi ?? 0) == 0);
            Assert.IsNotNull(sk, "Võ Tông phải có chiêu để thử"); g.Player.Mp = g.Player.St.MpMax;
            Assert.AreNotEqual("weapon", g.CanCast(sk.Id), "đang cầm bao tay mà không ra chiêu được");
            var gl = c.Equip["weapon"]; g.Unequip("weapon");
            Assert.AreEqual("weapon", g.CanCast(sk.Id), "tay không mà vẫn ra chiêu");
            Assert.AreNotEqual("weapon", g.CanCast(g.BasicId), "tay không vẫn phải đánh thường được");
            // Võ Tông không đeo được kiếm; đeo lại bao tay thì ra chiêu được
            var sword = Items.MakeItem(new Rng(3), c.NextId++, "vodang", c.Lvl, 1, "weapon", null, "sword"); c.Bag.Add(sword);
            StringAssert.StartsWith("Không thể đeo vũ khí này", Chars.EquipWhy(c, sword)); g.Equip(sword); Assert.IsNull(c.Equip["weapon"], "Võ Tông đeo được kiếm");
            g.Equip(gl); Assert.AreSame(gl, c.Equip["weapon"]); Assert.AreNotEqual("weapon", g.CanCast(sk.Id));
        }

        [Test]
        public void BaiSuNhapMon()
        {
            var c = Chars.SimChar("Tân Thủ", BotConfig.DefaultBot(), "tho"); var g = new Game(c, 5);
            Assert.AreEqual("tho", g.Player.Look.Species, "ngoại hình chưa là thỏ");

            // Phải đi tới được Sứ giả
            g.GoNpc("sugia");
            for (int i = 0; i < 400 && !g.Near("sect"); i++) { g.Tick(0.05); g.Events.Clear(); }
            Assert.IsTrue(g.Near("sect"), "không đi tới được Sứ giả Tịch Phong");

            // Chưa đủ cấp thì không cho; đủ cấp thì phái nào cũng nhận (không còn giới hạn giới tính)
            Assert.IsTrue(!g.CanJoin("ngami") && !g.JoinSect("ngami"), "cho bái sư khi chưa đủ cấp");
            c.Lvl = Skills.SECT_JOIN_LVL; c.Skills["tt2"] = 3; c.AttrPts = 2; c.Attr["coluc"] = 5;
            Assert.IsTrue(g.CanJoin("thieulam") && g.CanJoin("ngami") && g.CanJoin("vodang"), "đủ cấp mà phái không nhận");
            Assert.IsFalse(g.CanJoin("tanthu"), "cho bái sư vào Tân Thủ");

            double pts = c.SkillPts; int bag = c.Bag.Count;
            Assert.IsTrue(g.JoinSect("ngami"), "không bái sư được Nga Mi");
            Assert.AreEqual("ngami", c.Sect, "phái sau khi bái sư");
            var ks = c.Skills.Keys();
            Assert.IsTrue(ks.Count == 1 && c.Skills[ks[0]] == 1 && !c.Skills.Has("tt1"), "võ công sau bái sư");
            Assert.AreEqual(pts + 3, c.SkillPts, "điểm võ công (trả lại 1 + 3 - 1)");
            Assert.IsTrue(c.AttrPts == Chars.TotalPotential(c.Lvl, 0) + 15 && Chars.Goc1(c) && c.Attr.Values().All(v => v == 0), "chưa trả lại tiềm năng");
            // Sư phụ trao vũ khí phái: đang tay không hay vũ khí Tân Thủ không hợp thì cầm luôn (luật vũ khí 24/12/2026), hợp thì vào túi
            var wp = c.Equip["weapon"];
            Assert.IsTrue(wp != null && Chars.WeaponTypesOf(c).Contains(wp.WeaponType) && Chars.Armed(c), "chưa cầm vũ khí đúng phái");
            Assert.IsTrue(c.Bag.Count == bag + 1 || (c.Bag.Count == bag && wp.Lvl == c.Lvl), "chưa tặng vũ khí phái");
            // 2D vẽ màu áo theo phái; 3D đọc model theo bậc áo (nhân vật mới mặc áo khởi đầu JX2, Game.StarterKit); linh mạch và vũ khí theo phái
            Assert.IsTrue(g.Player.Look.C1 == Skills.SECTS["ngami"].C1 && g.Player.Look.Model != null && g.Player.Look.Model.StartsWith("ao"), "ngoại hình sau bái sư sai (màu áo phái hoặc khoá model)");
            // Binh khí vẽ theo loại của món đang cầm (vũ khí phái vừa cầm), loại chưa có hình thì theo phái
            string wl = Equipment.WEAPON_TYPES[wp.WeaponType]?.Look; if (string.IsNullOrEmpty(wl)) wl = Skills.SECTS["ngami"].Wpn;
            Assert.IsTrue(g.Player.Look.Aura == Skills.SECTS["ngami"].Aura && g.Player.Look.Weapon == wl, "chưa có linh mạch hoặc vũ khí của phái");
            Assert.IsTrue(!g.CanJoin("vodang") && !g.JoinSect("vodang"), "bái sư được lần hai");

            // Auto: Tân Thủ nam đặt tự nhập Đường Môn, chạy tới khi đủ cấp và nhập phái
            var cfg = BotConfig.DefaultBot(); cfg.AutoSect = "duongmon";
            var c2 = Chars.SimChar("Auto", cfg); var g2 = new Game(c2, 9); var b2 = new LacKiem.Bot.Bot(g2); b2.Start();
            double joinedAt = 0;
            // Nền chiến đấu JX2 (23/12/2026, chủ dự án chấp nhận nhịp chậm hơn): Tân Thủ cần khoảng 3 giờ auto để lên cấp 10
            for (int i = 0; i < 72000 * 4 && joinedAt == 0; i++)
            {
                g2.Tick(0.05); b2.Tick(0.05);
                foreach (var e in g2.Events) { b2.OnEvent(e); if (e.T == "sect") joinedAt = c2.Lvl; }
                g2.Events.Clear();
            }
            Assert.IsTrue(c2.Sect == "duongmon" && joinedAt == Skills.SECT_JOIN_LVL, $"auto chưa nhập Đường Môn đúng cấp (phái {c2.Sect}, cấp lúc nhập {joinedAt})");
        }
    }
}
