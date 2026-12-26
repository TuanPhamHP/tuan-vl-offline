// Quái các map JX2 theo mẫu server (docs/thiet-ke/quai-map-jx2.md; Tools/Jx2Gen/gen_npcs.py, jx2link.py): cấp bãi là cấp mẫu npcs.txt
// nối qua npc_replace_name, tám map từng ghi cấp 12–15 có quái đúng cấp server, map không có quái dã ngoại trên server không có bãi,
// save giữ truy nã hay việc sư môn nhắm quái đã bỏ thì việc đó được hủy lúc nạp.
using System.Linq;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class QuaiMapJx2Tests
    {
        bool jx2Was;
        [SetUp] public void Jx2() { jx2Was = World.JX2_ONLY; World.JX2_ONLY = true; }
        [TearDown] public void Restore() => World.JX2_ONLY = jx2Was;

        [Test]
        public void TamMapDungCapServer()
        {
            // Cấp mẫu npcs.txt của quái thường từng map (Đầu Mục là boss, không vào bãi); trước đây bộ sinh lấy Level 12, 15 của ini client
            var want = new (string Map, int Lo, int Hi)[]
            {
                ("jx425", 85, 95), ("jx428", 95, 95), ("jx429", 85, 85), ("jx6000", 85, 85), ("jx6100", 85, 85), ("jx6200", 85, 85), ("jx6300", 85, 85),
            };
            foreach (var w in want)
            {
                var m = World.MAP[w.Map]; Assert.That(m, Is.Not.Null, w.Map);
                Assert.That(m.Camps.Count, Is.GreaterThan(0), w.Map + " có bãi");
                Assert.That(m.Camps.Min(c => c.Lvl), Is.EqualTo(w.Lo), w.Map + ": cấp bãi thấp nhất");
                Assert.That(m.Camps.Max(c => c.Lvl), Is.EqualTo(w.Hi), w.Map + ": cấp bãi cao nhất");
                foreach (var c in m.Camps) Assert.That(c.Mob, Does.Not.StartWith("jxm_x"), w.Map + ": quái nối được mẫu server");
            }
            // Boss lấy cấp mẫu của chính nó: Đầu Mục ở Võ Lâm Minh, Ngưng Nguyệt Cung là mẫu cấp 85 dù quái thường cấp 95
            Assert.That(World.MAP["jx425"].Boss.Lvl, Is.EqualTo(85));
            Assert.That(World.MAP["jx428"].Boss.Lvl, Is.EqualTo(85));
            // Thiên Môn trận là chiến trường, Thế Ngoại Đào Viên không có mẫu quái trên server: giữ map, không có bãi, không có boss
            foreach (var id in new[] { "jx605", "jx606", "jx607", "jx8901" })
            {
                Assert.That(World.MAP[id], Is.Not.Null, id);
                Assert.That(World.MAP[id].Camps, Is.Empty, id + " không có bãi");
                Assert.That(World.MAP[id].Boss, Is.Null, id + " không có boss");
            }
        }

        [Test]
        public void BaiTheoCapMauServer()
        {
            // Mỗi bãi lấy đúng mẫu và cấp mà gen_npcs.py ghi cho loại NpcSort đó ở map đó (Jx2Sort.Lvl, khi mẫu rõ cấp)
            int checkedCamps = 0, sortedCamps = 0;
            foreach (var def in Jx2Maps.MAPS)
            {
                if (def.Town == true || def.Camps.Count == 0) continue;
                var d = Jx2Maps.ALL[def.Id];
                Assert.That(d.CampSrc.Length, Is.EqualTo(def.Camps.Count), def.Id + ": tên gốc từng bãi");
                if (!Jx2Npcs.SORTS.TryGetValue(d.Jx, out var sorts)) continue;
                for (int i = 0; i < def.Camps.Count; i++)
                {
                    sortedCamps++;
                    var s = sorts.FirstOrDefault(x => x.Src == d.CampSrc[i]);
                    Assert.That(s, Is.Not.Null, def.Id + ": " + d.CampSrc[i] + " có trong SORTS");
                    Assert.That(def.Camps[i].Mob, Is.EqualTo(s.Mob), def.Id + ": mẫu của " + d.CampSrc[i]);
                    if (s.Lvl > 0) { Assert.That(def.Camps[i].Lvl, Is.EqualTo(s.Lvl), def.Id + ": cấp của " + d.CampSrc[i]); checkedCamps++; }
                }
            }
            // Số bãi theo diện tích đi được (jx2link: một bãi mỗi 700 ô, 6 tới 36 bãi mỗi map); từ 26/12/2026 lưới bỏ vùng đen ngoài ảnh và vùng ngoài
            // đường viền nên tổng bãi giảm từ khoảng 3.500 xuống khoảng 3.000: xét theo tỉ lệ
            Assert.That(checkedCamps, Is.GreaterThan(2000), "đủ bãi lấy cấp mẫu server");
            Assert.That(checkedCamps, Is.GreaterThan(sortedCamps * 0.85), "gần hết bãi lấy cấp mẫu server");
            // Thế giới có bãi tới cấp 90 trở lên như server (trước đây bãi cao nhất là cấp 68)
            Assert.That(Jx2Maps.MAPS.Where(m => m.Town != true).SelectMany(m => m.Camps).Max(c => c.Lvl), Is.GreaterThanOrEqualTo(95));
        }

        [Test]
        public void SaveGiuViecNhamQuaiDaBo()
        {
            // Truy nã và việc sư môn nhắm quái không còn trong dữ liệu (id jxm_x cũ của Ngưng Nguyệt Cung) thì hủy lúc nạp, không mất chuỗi
            var c = Chars.NewChar("Thử", new NewLook { Species = "cao" }, BotConfig.DefaultBot(), Economy.SIM_EPOCH);
            c.Bounty.On = true; c.Bounty.Map = "jx428"; c.Bounty.Mob = "jxm_xe5eeab16"; c.Bounty.Need = 20; c.Bounty.N = 7;
            c.Sumon = Chars.NewSumon(); c.Sumon.Streak = 3;
            var t = c.Sumon.Task; t.On = true; t.Kind = "kill"; t.Map = "jx605"; t.Mob = "jxm_210"; t.Need = 10; t.Hub = "jx100";
            new Game(c, 3);
            Assert.That(c.Bounty.On, Is.False, "truy nã quái đã bỏ bị hủy");
            Assert.That(c.Sumon.Task.On, Is.False, "việc sư môn ở map không còn bãi bị hủy");
            Assert.That(c.Sumon.Streak, Is.EqualTo(3), "không mất chuỗi sư môn");
            // Việc còn quái, còn bãi thì giữ nguyên
            var c2 = Chars.NewChar("Thử", new NewLook { Species = "cao" }, BotConfig.DefaultBot(), Economy.SIM_EPOCH);
            c2.Bounty.On = true; c2.Bounty.Map = "jx105"; c2.Bounty.Mob = "jxm_328"; c2.Bounty.Need = 20; c2.Bounty.N = 7;
            new Game(c2, 3);
            Assert.That(c2.Bounty.On, Is.True); Assert.That(c2.Bounty.N, Is.EqualTo(7));
        }
    }
}
