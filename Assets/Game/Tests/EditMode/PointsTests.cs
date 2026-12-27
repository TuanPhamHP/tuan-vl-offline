// Khung ba loại điểm (docs/thiet-ke/diem-va-tui.md): danh vọng từ nhiệm vụ, điều kiện danh vọng khi học chiêu, hai số của điểm sư môn, save bản 13.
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
    public class PointsTests
    {
        const double NOW = 1797000000000;

        [Test]
        public void DanhVongNhiemVuTongVaTheoCap()
        {
            // Việc có danh vọng cố định theo server (Points.FixedFame, vòng A0 của nhiem-vu-jx2.md) đứng ngoài lượt chia QUEST_FAME
            var qs = Quests.QUESTS.Where(q => !Points.FixedFame(q)).ToList();
            Assert.AreEqual(Points.QUEST_FAME, qs.Sum(q => q.Fame), "tổng danh vọng của chính tuyến và cốt truyện: " + string.Join(" ", qs.OrderBy(q => q.Lvl).Select(q => q.Id + "@" + q.Lvl + "=" + q.Fame)));
            foreach (var q in qs) Assert.IsTrue(q.Fame >= 5 && q.Fame % 5 == 0, $"{q.Id}: danh vọng {q.Fame} phải tròn 5 và ít nhất 5");
            // Làm hết nhiệm vụ dưới cấp mở của một nấc kỹ năng thì đủ danh vọng của nấc đó
            foreach (var (lvl, need) in new[] { (10.0, 200.0), (20, 600), (30, 1200), (40, 2000), (50, 3000) })
                Assert.IsTrue(qs.Where(q => q.Lvl < lvl).Sum(q => q.Fame) >= need, $"nhiệm vụ dưới cấp {lvl} chưa đủ {need} danh vọng");
            // Nhiệm vụ về sau cho nhiều hơn: trung bình mỗi nhiệm vụ cấp 40 trở lên cao hơn dưới cấp 20
            Assert.IsTrue(qs.Where(q => q.Lvl >= 40).Average(q => q.Fame) > qs.Where(q => q.Lvl < 20).Average(q => q.Fame));
        }

        [Test]
        public void MocDanhVongCuaChieu()
        {
            double Need(double unlock, bool ult = false) => Points.FameNeed(new SkillDef { Unlock = unlock, Ult = ult });
            Assert.IsTrue(Need(1) == 0 && Need(9) == 0 && Need(10) == 200 && Need(19) == 200 && Need(20) == 600 && Need(30) == 1200 && Need(40) == 2000 && Need(50) == 3000);
            Assert.AreEqual(3000, Need(110), "chiêu không phải chiêu cuối không đòi quá 3.000");
            Assert.AreEqual(10000, Need(60, true), "chiêu cuối đòi 10.000");
            Assert.IsTrue(Skills.SKILL["jx146"].Ult, "Vô Thượng Thái Cực Kiếm (jx146) là chiêu trấn phái của Đạo Gia");
            for (int i = 1; i <= 5; i++) Assert.AreEqual(Points.FAME_TIERS[i].At, new[] { 0.0, 200, 600, 1200, 2000, 3000 }[i], "mốc kỹ năng phải trùng ranh giới bậc danh vọng");
            Assert.IsTrue(Points.FameTier(0) == 0 && Points.FameTier(199) == 0 && Points.FameTier(200) == 1 && Points.FameTier(9999) == 5 && Points.FameTier(10000) == 6);
        }

        [Test]
        public void ThieuDanhVongKhongHocDuoc()
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot(), "tho"); var g = new Game(c, 3);
            g.GoNpc("sugia");
            for (int i = 0; i < 400 && !g.Near("sect"); i++) { g.Tick(0.05); g.Events.Clear(); }
            c.Lvl = 30; Assert.IsTrue(g.JoinSect("vodang", "daogia"), "không bái sư được");
            c.Lvl = 30; c.Xp = 1e12; c.Money = 1e12; g.Refresh();
            // Lưu Quang Kiếm Pháp mở ở cấp 15 (đòi 200 danh vọng), cần Võ Đang Kiếm Pháp cấp 3 học trước
            var sd = Skills.SKILL["jx127"]; Assert.AreEqual(200, Points.FameNeed(sd));
            c.Skills["jx125"] = 1; c.Skills["jx126"] = 3; c.Skills.Delete(sd.Id); c.Fame = 199;
            Assert.IsTrue(g.LearnWhy(sd.Id) == "fame" && !g.CanLearn(sd.Id) && !g.Learn(sd.Id), "thiếu danh vọng mà vẫn học được");
            c.Fame = 200;
            Assert.IsTrue(g.LearnWhy(sd.Id) == null && g.Learn(sd.Id) && c.Skills[sd.Id] == 1, "đủ danh vọng mà không học được");
            // Chiêu cuối: đủ cấp, danh vọng 9.999 vẫn khóa
            var ult = Skills.SKILL["jx146"]; c.Lvl = ult.Unlock; c.Fame = 9999; c.Skills.Delete(ult.Id);
            foreach (var kv in ult.Req) c.Skills[kv.Key] = kv.Value;
            Assert.AreEqual("fame", g.LearnWhy(ult.Id)); c.Fame = 10000; Assert.IsNull(g.LearnWhy(ult.Id));
        }

        [Test]
        public void SaveBan12LenBan13()
        {
            var c = Chars.SimChar("Cũ", BotConfig.DefaultBot(), "tho"); c.Sumon.Pts = 120; c.Sumon.Spend = 120;
            var o = JObject.Parse(SaveFile.Serialize(c));
            o["v"] = 12.0; o.Remove("fame"); o.Remove("merit"); o.Remove("meritSpend"); o.Remove("side"); ((JObject)o["sumon"]).Remove("spend");
            var m = SaveFile.Parse(o.ToString(Newtonsoft.Json.Formatting.None), NOW);
            Assert.IsTrue(m != null && m.V == Chars.SAVE_V && m.Fame == 0 && m.Merit == 0 && m.MeritSpend == 0 && m.Side == "", "bản 12 lên 13 thiếu trường điểm");
            Assert.IsTrue(m.Sumon.Pts == 120 && m.Sumon.Spend == 120, "điểm sư môn cũ phải thành cả tích lũy lẫn tiêu được");
            // Dữ liệu dị dạng không làm hỏng save: số âm, chữ, điểm tiêu được vượt tích lũy, phe lạ
            var b = JObject.Parse(SaveFile.Serialize(c)); b["fame"] = "nhiều"; b["merit"] = -5.0; b["meritSpend"] = 40.0; b["side"] = "kim"; ((JObject)b["sumon"])["spend"] = 999.0;
            var x = SaveFile.Parse(b.ToString(Newtonsoft.Json.Formatting.None), NOW);
            Assert.IsTrue(x != null && x.Fame == 0 && x.Merit == 0 && x.MeritSpend == 0 && x.Side == "" && x.Sumon.Spend == 120, "trường điểm dị dạng không được sửa về hợp lệ");
        }

        [Test]
        public void ThuNhanhLenCap60()
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot(), "tho"); var g = new Game(c, 3);
            Assert.IsTrue(g.TestBoost()); Assert.IsTrue(c.Lvl == Game.TEST_LVL && c.Fame == Points.FAME_ULT && c.Xp == 0);
            Assert.AreEqual(Chars.TotalPotential(Game.TEST_LVL, 0), c.AttrPts + g.AttrSpent(), "lên cấp bằng nút thử phải đủ điểm tiềm năng như lên cấp thường");
            Assert.IsTrue(g.Player.Hp == g.Player.St.HpMax && g.DuelWhy() == "Chưa chọn phe.");
            foreach (var s in g.MySkills) Assert.AreEqual(Skills.MaxLv(s), c.Skills[s.Id], s.Id + " chưa lên cấp cao nhất");
            // Vào phái rồi bấm lại: chiêu của phái và nhánh đó cũng lên cao nhất, kể cả chiêu cuối
            g.GoNpc("sugia"); for (int i = 0; i < 400 && !g.Near("sect"); i++) { g.Tick(0.05); g.Events.Clear(); }
            Assert.IsTrue(g.JoinSect("vodang", "daogia") && g.TestBoost());
            Assert.IsTrue(g.MySkills.Count > 10 && g.MySkills.All(s => c.Skills[s.Id] == Skills.MaxLv(s)) && c.Skills["jx146"] == Skills.MaxLv(Skills.SKILL["jx146"]));
            // Bấm lại không tụt cấp, không cộng thêm danh vọng
            c.Lvl = 70; c.Fame = 12000; g.TestBoost(); Assert.IsTrue(c.Lvl == 70 && c.Fame == 12000);
        }

        [Test]
        public void ThuNhanhVaoThangMotPhai()
        {
            // Tân Thủ cấp 1, đứng đâu cũng được: bấm nút thử là thành đệ tử phái chọn, sẵn sàng lên lôi đài
            foreach (var sect in Skills.JOINABLE)
            {
                var c = Chars.SimChar("Thử", BotConfig.DefaultBot(), "tho"); var g = new Game(c, 3);
                Assert.IsTrue(g.TestBoost(sect), sect); var bs = Skills.BranchesOf(sect);
                Assert.IsTrue(c.Sect == sect && c.Lvl == Game.TEST_LVL && c.Fame == Points.FAME_ULT && c.Branch == (bs.Count > 0 ? bs[0].Id : ""), sect + ": chưa vào phái hoặc sai nhánh");
                Assert.IsTrue(g.MySkills.Count > 0 && g.MySkills.All(s => c.Skills[s.Id] == Skills.MaxLv(s)), sect + ": chiêu chưa tối đa");
                // Tiềm năng chia theo chính và phụ của nhánh như auto (Skills.AttrSplit): cộng hết, tiềm năng chính nhiều nhất
                string main = Skills.MainOf(sect, c.Branch);
                Assert.IsTrue(c.AttrPts == 0 && Attrs.ATTR_IDS.Sum(k => c.Attr[k]) == g.PotTotal() && Chars.FreeStart(c) == 15, sect + ": tiềm năng chưa cộng hết");
                Assert.IsTrue(Attrs.ATTR_IDS.All(k => c.Attr[main] >= c.Attr[k]), sect + ": tiềm năng chính không nhiều nhất");
                foreach (var sl in Items.SLOTS) Assert.IsTrue(c.Equip[sl] != null && c.Equip[sl].Q == Game.TEST_GEAR_Q && c.Equip[sl].Lvl == c.Lvl, $"{sect}: ô {sl} chưa có đồ thử");
                CollectionAssert.Contains(Chars.WeaponTypesOf(c).ToList(), c.Equip["weapon"].WeaponType, sect + ": vũ khí thử không đúng loại của phái");
                c.Side = Points.SIDE_TONG; Assert.IsNull(g.DuelWhy(), sect); Assert.IsTrue(g.StartDuel(1));
            }
            // Đang là Võ Đang bấm Thiếu Lâm thì đổi phái; phái lạ thì từ chối
            var c2 = Chars.SimChar("Thử", BotConfig.DefaultBot(), "tho"); var g2 = new Game(c2, 3);
            Assert.IsTrue(g2.TestBoost("vodang", "daogia") && g2.TestBoost("thieulam") && c2.Sect == "thieulam" && !g2.TestBoost("tanthu") && !g2.TestBoost("khongco"));
        }

        [Test]
        public void DanhHieuSuMon()
        {
            Assert.AreEqual(7, Points.SUMON_MARKS.Length);
            foreach (var id in new[] { "thieulam", "vodang", "ngami", "caibang", "duongmon", "ngudoc" }) Assert.AreEqual(7, Points.SUMON_TITLES[id].Length, id);
            Assert.IsNull(Points.SumonTitle("tanthu", 99999), "Tân Thủ không có danh hiệu");
            Assert.AreEqual("Tạp Dịch Đạo Đồng", Points.SumonTitle("vodang", 0)); Assert.AreEqual("Đạo Đồng", Points.SumonTitle("vodang", 300));
            Assert.AreEqual("Cửu Đại Trưởng Lão", Points.SumonTitle("caibang", 15000));
            Assert.AreEqual(6, Points.RANKS.Length); Assert.AreEqual("quan_hieu_lieu_6", Points.RankArt("lieu", 5)); Assert.IsNull(Points.RankArt("", 0));
        }
    }
}
