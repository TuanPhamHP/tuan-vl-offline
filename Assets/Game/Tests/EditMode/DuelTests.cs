// Lôi đài tỉ thí với đấu thủ máy (Core/Data/Arena.cs, Sim/Game.Duel.cs): điều kiện, chọn phe, thắng, thua, bộ đếm ngày, quân hàm.
using System.Collections.Generic;
using System.Linq;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class DuelTests
    {
        static Game Ready(double seed = 11)
        {
            var c = Chars.SimChar("Đấu sĩ", BotConfig.DefaultBot(), "tho"); c.Lvl = 30; c.Fame = 300; c.Side = Points.SIDE_TONG;
            var g = new Game(c, seed); g.Refresh(); return g;
        }
        static void Run(Game g, int ticks) { for (int i = 0; i < ticks && g.Duel != null; i++) { g.Tick(0.05); g.Events.Clear(); } }

        /// <summary>Đặt thời gian chờ của chiêu (cả khinh công) và thuốc khác 0, như vừa đánh xong ngoài đài</summary>
        internal static void DirtyCds(Game g)
        {
            g.Cds["chieu_thu"] = 12; g.Cds[Skills.QG_ID] = 8; g.HpCd = 5; g.MpCd = 5;
            var pot = (double[])typeof(Game).GetField("potCd", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(g);
            for (int i = 0; i < pot.Length; i++) pot[i] = 30;
            Assert.Greater(g.PotCdLeft("hp"), 0);
        }
        /// <summary>Mọi thời gian chờ của chiêu và thuốc đều về 0</summary>
        internal static void AssertCdsClear(Game g, string when)
        {
            Assert.AreEqual(0, g.Cds.Count, when + ": thời gian chờ chiêu");
            Assert.AreEqual(0, g.HpCd + g.MpCd, 1e-9, when + ": thuốc nhanh");
            foreach (var k in Economy.POT_KINDS) Assert.AreEqual(0, g.PotCdLeft(k), 1e-9, when + ": giãn cách thuốc " + k);
        }

        /// <summary>Chủ dự án chốt 31/12/2026: vào và kết thúc trận lôi đài thì thời gian chờ mọi chiêu (cả khinh công) và mọi loại thuốc về 0</summary>
        [Test]
        public void VaoVaKetThucTranXoaThoiGianCho()
        {
            var g = Ready();
            DirtyCds(g); Assert.IsTrue(g.StartDuel(1)); AssertCdsClear(g, "vào trận");
            DirtyCds(g); Assert.IsTrue(g.ForfeitDuel()); Run(g, 200); Assert.IsNull(g.Duel, "bỏ cuộc phải kết thúc trận");
            AssertCdsClear(g, "kết thúc trận");
        }

        [Test]
        public void DieuKienVaChonPhe()
        {
            var g = Ready(); var c = g.C;
            c.Lvl = 19; StringAssert.Contains("cấp", g.DuelWhy()); c.Lvl = 30;
            c.Fame = 199; StringAssert.Contains("danh vọng", g.DuelWhy()); c.Fame = 300;
            c.Side = ""; StringAssert.Contains("phe", g.DuelWhy()); Assert.IsFalse(g.StartDuel(1));
            Assert.IsFalse(g.ChooseSide("kim")); Assert.IsTrue(g.ChooseSide(Points.SIDE_LIEU)); Assert.IsFalse(g.ChooseSide(Points.SIDE_TONG), "phe chọn rồi không đổi được");
            Assert.AreEqual(Points.SIDE_LIEU, c.Side); Assert.IsNull(g.DuelWhy());
            Assert.IsFalse(g.StartDuel(3)); Assert.IsTrue(g.StartDuel(1)); Assert.IsNotNull(g.DuelWhy(), "đang đấu mà vẫn cho thách tiếp");
        }

        [Test]
        public void DungYenThiThua()
        {
            var g = Ready(); var c = g.C; double deaths = c.Stat.Deaths, xp = c.Xp;
            double x0 = g.Player.X, y0 = g.Player.Y;
            Assert.IsTrue(g.StartDuel(2)); var mob = g.Mobs.Find(m => m.Id == g.Duel.MobId);
            Assert.IsTrue(g.InArena && g.Map.N == Arena.DECK + Arena.RIM * 2 && !g.LeaveArena(), "thách đấu phải đưa lên map lôi đài, đang đấu không rời được");
            // Sàn 16 × 16 ô đi được hết, vành ngoài chặn
            for (int y = 0; y < g.Map.N; y++) for (int x = 0; x < g.Map.N; x++)
            { bool deck = x >= Arena.RIM && y >= Arena.RIM && x < Arena.RIM + Arena.DECK && y < Arena.RIM + Arena.DECK; Assert.AreEqual(deck ? 0 : 1, g.Map.Block[y * (int)g.Map.N + x], $"ô ({x}, {y})"); }
            // Đấu thủ là nhân vật đầy đủ như người chơi thật cùng cấp (vòng 3, 26/12/2026): chỉ số tính bằng CalcStats từ nhân vật của nó
            var fc = g.Duel.Char; var fst = Chars.CalcStats(fc);
            Assert.IsTrue(mob != null && mob.Def.Id.StartsWith("dauthu_") && fc.Lvl == c.Lvl && fc.Sect == g.Duel.Sect && mob.St.HpMax >= fst.HpMax && mob.St.Crit == fst.Crit, "chỉ số đấu thủ phải tính từ nhân vật của nó");
            // Trên đài mỗi bên uống tối đa Arena.POTS bình sinh lực
            g.C.Pots["hp"][0] = 9;
            // Kim Sáng Tán không giãn cách; bỏ hiệu ứng cũ để nút thuốc nhanh uống tiếp (Game.PotNext không uống đè)
            for (int i = 0; i < Arena.POTS; i++) { g.Player.Hp = 1; g.Player.Buffs.RemoveAll(b => b.Id == "thuoc-hp"); Assert.IsTrue(g.UsePot("hp"), "bình thứ " + (i + 1)); }
            g.Player.Hp = 1; g.Player.Buffs.RemoveAll(b => b.Id == "thuoc-hp"); Assert.IsFalse(g.UsePot("hp"), "uống quá số bình cho phép trong trận"); g.Player.Buffs.Clear(); g.Player.Hp = g.Player.St.HpMax;
            // Đếm ngược: đồng hồ trận chưa chạy, đòn đánh vào đấu thủ không tính, đấu thủ chưa đánh
            double hp0 = mob.Hp; for (int i = 0; i < 40; i++) { g.Attack(mob.Id); g.Tick(0.05); g.Events.Clear(); }
            Assert.IsTrue(g.Duel.Wait > 0 && g.Duel.T == Arena.TIME && mob.Hp == hp0 && g.Player.Hp == g.Player.St.HpMax, "đang đếm ngược mà đã đánh nhau");
            g.Stop(); Run(g, (int)((Arena.TIME + 10) * 20));
            Assert.IsNull(g.Duel, "trận không kết thúc sau Arena.TIME + 10 giây"); var r = g.LastDuel;
            var fs = ArenaText.FIGHTERS[r.Sect]; Assert.IsTrue(fs.Any(f => f.Name == r.Name && f.Nick == r.Nick) && r.Line >= 0 && r.Line < ArenaText.RESULT[r.Why].Length, "tên đấu thủ hoặc lời kết quả sai");
            Assert.IsTrue(r != null && !r.Win && (r.Why == "ko" || r.Why == "time") && r.Counted && r.Merit == Arena.LOSE_MERIT && r.Fame == -Arena.LOSE_FAME);
            Assert.IsTrue(c.Fame == 298 && c.Merit == 3 && c.MeritSpend == 0 && g.DuelLeft() == Arena.DAY_FIGHTS - 1, "lôi đài chỉ cho công trạng, điểm tích lũy chiến trường chỉ có từ trận");
            Assert.IsTrue(!g.Dead && g.Player.Hp == g.Player.St.HpMax && c.Stat.Deaths == deaths && c.Xp == xp, "thua lôi đài không được tính là chết");
            Assert.IsFalse(g.Mobs.Exists(m => m.Def.Id.StartsWith("dauthu_")), "đấu thủ phải rời đài");
            // Hết trận vẫn đứng trên đài, thách tiếp được ngay; Rời đài thì về đúng chỗ cũ trong thành
            Assert.IsTrue(g.InArena && g.DuelWhy() == null && g.ArenaScene == 2);
            Assert.IsTrue(g.LeaveArena() && !g.InArena && g.Map.Def.Id == "lacha" && !g.LeaveArena());
            Assert.IsTrue(System.Math.Abs(g.Player.X - x0) < 1 && System.Math.Abs(g.Player.Y - y0) < 1, "Rời đài phải về chỗ cũ");
        }

        [Test]
        public void DauThuTungChieu()
        {
            // Đứng yên cho đấu thủ đánh: trong một trận phải thấy ít nhất một lần tung chiêu của phái (nhật ký "… tung …")
            var g = Ready(21); Assert.IsTrue(g.StartDuel(1)); string name = g.Duel.Name, sect = g.Duel.Sect; int casts = 0;
            for (int i = 0; i < 1200 && g.Duel != null; i++)
            {
                g.Tick(0.05);
                foreach (var e in g.Events) if (e is LogEvent l && l.Text.StartsWith(name + " tung ")) { casts++; StringAssert.Contains(Skills.SectSkills(sect).First(s => l.Text.Contains(s.Name)).Name, l.Text); }
                g.Events.Clear(); g.Player.Hp = g.Player.St.HpMax;
            }
            Assert.Greater(casts, 2, "đấu thủ không tung chiêu nào đáng kể trong một phút");
        }

        [Test]
        public void DauThuNeVungChieu()
        {
            // Đặt một vùng chiêu của người chơi ngay dưới chân đấu thủ: trong vài lần thử nó phải có lần chạy ra khỏi vùng
            int escaped = 0;
            for (int seed = 1; seed <= 6; seed++)
            {
                var g = Ready(seed); g.TestBoost("vodang", "daogia"); g.Refresh(); Assert.IsTrue(g.StartDuel(1), g.DuelWhy());
                Run(g, (int)(Arena.READY * 20) + 2); var mob = g.Mobs.Find(x => x.Id == g.Duel.MobId);
                var sd = Skills.SKILL["jx142"]; double zx = mob.X, zy = mob.Y;
                for (int i = 0; i < 80 && g.Duel != null; i++)
                {
                    // giữ vùng sống suốt lúc thử, người chơi đứng yên ở xa và không chết
                    if (!g.Zones.Exists(z => z.Id == 9001)) g.Zones.Add(new Zone { Id = 9001, X = zx, Y = zy, R = 2, T = 0, Dur = 99, Every = 99, Next = 99, Owner = g.Player.Id, Skill = sd, Coef = 1, Friendly = true });
                    g.Player.Hp = g.Player.St.HpMax; g.Tick(0.05); g.Events.Clear();
                    if (System.Math.Sqrt((mob.X - zx) * (mob.X - zx) + (mob.Y - zy) * (mob.Y - zy)) > 2.3) { escaped++; break; }
                }
            }
            Assert.GreaterOrEqual(escaped, 3, "đấu thủ đứng yên trong vùng chiêu");
        }

        [Test]
        public void DauThuKhongCheTruocKhiDonChieuLon()
        {
            // Trong 25 giây đầu của một trận bản sao Võ Đang Đạo Gia (chiêu JX2), phải có chiêu khống chế (choáng, trói, chậm) tung trước
            // chiêu lớn không khống chế (hồi chiêu dài nhất của nhánh): khống chế rồi mới dồn sát thương
            bool Ctrl(Buff db) => db != null && (db.Stun == true || db.Root == true || db.Slow > 0);
            var big = Skills.Of("vodang", "daogia").Where(s => s.Coef > 0 && s.Kind != "passive" && s.Kind != "buff" && !Ctrl(s.Debuff)).OrderByDescending(s => s.Cd).First();
            var g = Ready(3); g.TestBoost("vodang", "daogia"); g.Refresh(); Assert.IsTrue(g.StartDuel(1, "vodang", "daogia"), g.DuelWhy());
            string name = g.Duel.Name; int ctrlAt = -1, ultAt = -1, n = 0;
            for (int i = 0; i < 500 && g.Duel != null; i++)
            {
                g.Tick(0.05); g.Player.Hp = g.Player.St.HpMax;
                foreach (var e in g.Events) if (e is LogEvent l && l.Text.StartsWith(name + " tung "))
                {
                    n++; var sk = Skills.Of("vodang", "daogia").Concat(Skills.BookOf("vodang", "daogia")).First(s => l.Text.Contains(s.Name));
                    if (ctrlAt < 0 && Ctrl(sk.Debuff)) ctrlAt = n;
                    if (ultAt < 0 && sk.Id == big.Id) ultAt = n;
                }
                g.Events.Clear();
            }
            Assert.IsTrue(ctrlAt > 0 && ultAt > 0 && ctrlAt < ultAt, $"khống chế ở chiêu thứ {ctrlAt}, {big.Name} ở chiêu thứ {ultAt}");
        }

        [Test]
        public void ChonPhaiDauThuDeThu()
        {
            // Ép phái của đấu thủ (thử): phái nào trong năm phái cũng lên đài được và tung được chiêu của mình
            foreach (var sect in Arena.SECTS)
            {
                var g = Ready(31); Assert.IsTrue(g.StartDuel(1, sect), sect); Assert.AreEqual(sect, g.Duel.Sect);
                var mob = g.Mobs.Find(m => m.Id == g.Duel.MobId); Assert.AreEqual("dauthu_" + sect, mob.Def.Id);
                Assert.IsTrue(ArenaText.FIGHTERS[sect].Any(f => f.Name == g.Duel.Name), sect + ": tên đấu thủ không thuộc phái");
                string name = g.Duel.Name; int casts = 0; double hurt = 0;
                for (int i = 0; i < 1000 && g.Duel != null; i++)
                {
                    g.Tick(0.05);
                    foreach (var e in g.Events) { if (e is LogEvent l && l.Text.StartsWith(name + " tung ")) casts++; if (e is DmgEvent dm && dm.ToPlayer) hurt += dm.V; }
                    g.Events.Clear(); g.Player.Hp = g.Player.St.HpMax;
                }
                Assert.IsTrue(casts > 0 && hurt > 0, $"{sect}: tung {casts} chiêu, gây {hurt} sát thương");
            }
            var g2 = Ready(); Assert.IsFalse(g2.StartDuel(1, "tanthu"), "phái lạ mà vẫn cho thách đấu");
        }

        [Test]
        public void ThangBoCuocVaBoDemNgay()
        {
            var g = Ready(); var c = g.C;
            // Thắng: cho đấu thủ còn 1 máu rồi đánh thường
            for (int n = 1; n <= 12; n++)
            {
                Assert.IsTrue(g.StartDuel(1), "trận " + n + ": " + g.DuelWhy()); var mob = g.Mobs.Find(m => m.Id == g.Duel.MobId); mob.Hp = 1; Run(g, 70);
                for (int i = 0; i < 600 && g.Duel != null; i++) { mob.Buffs.Clear(); mob.Hp = System.Math.Min(mob.Hp, 1); mob.St.HpRegen = 0; mob.Mp = 0; mob.St.Patk = mob.St.Matk = mob.St.PatkMin = mob.St.PatkMax = mob.St.MatkMin = mob.St.MatkMax = 0; g.Player.Hp = g.Player.St.HpMax; g.Attack(mob.Id); g.Tick(0.05); g.Events.Clear(); }
                var r = g.LastDuel; Assert.IsTrue(g.Duel == null && r != null && r.Win, "trận " + n + " không thắng: " + r?.Why);
                Assert.AreEqual(n <= 10, r.Counted, "trận " + n); Assert.AreEqual(n <= 10 ? 20 : 0, r.Merit, "trận " + n);
            }
            Assert.IsTrue(c.Merit == 200 && c.Fame == 305 && g.DuelLeft() == 0, $"mười trận thắng mức Ngang sức: công trạng {c.Merit}, danh vọng {c.Fame}");
            // Bỏ cuộc sau khi hết trận tính thưởng: đánh cho vui, không có công trạng và không mất danh vọng
            Assert.IsTrue(g.StartDuel(0) && g.ForfeitDuel()); Run(g, 5);
            Assert.IsTrue(g.LastDuel.Why == "quit" && !g.LastDuel.Counted && g.LastDuel.Fame == 0 && c.Merit == 200 && c.Fame == 305);
            // Qua ngày: bộ đếm về đủ
            c.Epoch += 86400e3; Assert.AreEqual(Arena.DAY_FIGHTS, g.DuelLeft());
        }

        [Test]
        public void ThangQuanHamVaDanhVongKhongAm()
        {
            var g = Ready(); var c = g.C; c.Merit = 14995; c.MeritSpend = 100; c.Fame = 201;
            Assert.IsTrue(g.StartDuel(1)); var mob = g.Mobs.Find(m => m.Id == g.Duel.MobId); mob.Hp = 1; Run(g, 70);
            for (int i = 0; i < 600 && g.Duel != null; i++) { mob.Buffs.Clear(); mob.Hp = System.Math.Min(mob.Hp, 1); mob.St.HpRegen = 0; mob.Mp = 0; mob.St.Patk = mob.St.Matk = mob.St.PatkMin = mob.St.PatkMax = mob.St.MatkMin = mob.St.MatkMax = 0; g.Player.Hp = g.Player.St.HpMax; g.Attack(mob.Id); g.Tick(0.05); g.Events.Clear(); }
            Assert.AreEqual("Hiệu Úy", g.LastDuel.Rank); Assert.IsTrue(c.Merit == 15015 && c.MeritSpend == 100);
            c.Fame = 1; c.Lvl = 30; Assert.IsNotNull(g.DuelWhy());
            // Danh vọng không xuống dưới 0
            c.Fame = 200; g.StartDuel(0); c.Fame = 1; g.ForfeitDuel(); Run(g, 5); Assert.AreEqual(0, c.Fame);
            Assert.AreEqual(6, Points.RANK_MARKS.Length);
            // Lôi Đài Chủ đứng ở chỗ đi tới được trong Lạc Hà Trấn; save ghi lúc đang trên đài thì nạp lại về thành
            var g2 = Ready(); g2.GoNpc(Arena.NPC); for (int i = 0; i < 900 && !g2.NearNpc(Arena.NPC); i++) { g2.Tick(0.05); g2.Events.Clear(); }
            Assert.IsTrue(g2.NearNpc(Arena.NPC), "không đi tới được Lôi Đài Chủ");
            Assert.IsTrue(g2.StartDuel(0)); var saved = LacKiem.Save.SaveFile.Parse(LacKiem.Save.SaveFile.Serialize(g2.C), 1797000000000);
            Assert.AreEqual(Arena.MAP, saved.Map); Assert.AreEqual("lacha", new Game(saved, 3).Map.Def.Id);
            Assert.IsFalse(World.MAP.Has(Arena.MAP), "map lôi đài không được nằm trong danh sách Thần hành");
            foreach (var sect in Arena.SECTS) Assert.AreEqual(8, ArenaText.FIGHTERS[sect].Length, sect);
            Assert.AreEqual(40, Arena.SECTS.SelectMany(x => ArenaText.FIGHTERS[x]).Select(f => f.Name).Distinct().Count(), "40 đấu thủ không trùng tên");
            Assert.AreEqual(Arena.TIERS.Length, ArenaText.TIER_DESC.Length);
            // Đấu thủ lấy từ cả năm phái (mọi nhánh đã dùng chiêu JX2, save bản 17), trừ phái tạm đóng (Skills.CLOSED_SECTS, 02/01/2027)
            CollectionAssert.AreEqual(Arena.SECTS.Where(s => !Skills.Closed(s)).ToList(), Arena.ReadySects());
            var seen = new HashSet<string>();
            for (int seed = 1; seed <= 12; seed++) { var gs = Ready(seed); Assert.IsTrue(gs.StartDuel(0)); CollectionAssert.Contains(Arena.SECTS, gs.Duel.Sect, "hạt " + seed); seen.Add(gs.Duel.Sect); }
            Assert.Greater(seen.Count, 1, "12 trận mà chỉ gặp một phái"); Assert.AreEqual("Kỳ Phùng Địch Thủ", Arena.TIERS[1].Name);
        }
    }
}
