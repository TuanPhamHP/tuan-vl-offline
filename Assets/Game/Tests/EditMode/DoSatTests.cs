// Lớp hoạt động đồ sát của bộ não PK chung (Sim/Game.GiangHo.DoSat.cs, docs/thiet-ke/pk-ai.md mục 4): bot giang hồ dựng như người chơi cùng
// cấp, gọi đồng bọn đánh hội đồng nhưng không quá DoSat.GANG người, chạy khi sắp chết rồi quay lại báo thù, hạ được người chơi thì nghỉ
// DoSat.SATED giây.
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
    public class DoSatTests
    {
        const double DT = 0.05, H = 3600e3, AT21 = Economy.SIM_EPOCH + 13 * H;

        static string FieldFor(double lv)
        {
            foreach (var m in World.MAPS)
                if (World.Open(m.Id) && m.Town != true && m.Camps != null && m.Camps.Count > 0 && m.Min <= lv && lv <= m.Max) return m.Id;
            return null;
        }

        /// <summary>Người chơi cấp 60 (thử võ công không dùng được ở đây vì Thử võ công tắt giang hồ) đứng ở map ngoài hợp cấp, giang hồ bật</summary>
        /// <summary>Mốc đồng hồ giờ thật (ms) lúc h giờ GMT+7, cùng ngày với AT21</summary>
        static double At(int h) => AT21 + ((h - Economy.HourOf(AT21) + 24) % 24) * H;

        static Game Field(double seed = 3, double epoch = AT21)
        {
            var c = Chars.NewChar("Thiếu hiệp", new NewLook { Gender = "nam" }, BotConfig.DefaultBot(), epoch); c.Lvl = 40;
            var g = new Game(c, seed); g.GhOn = true; Assert.IsTrue(g.TestBoost("vodang", "daogia"));
            g.Enter(FieldFor(60) ?? FieldFor(50)); g.GhViewCap = 30; g.Tick(DT); g.Events.Clear();
            return g;
        }

        /// <summary>Đưa các bot ở chế độ mode, cấp gần 60 lên map người chơi, chạy tới khi đủ n con hiện thân (đặt cạnh người chơi)</summary>
        static List<Actor> Bring(Game g, string mode, int n)
        {
            var bots = g.Gh.Where(x => Game.BotPkMode(x.Def) == mode).OrderBy(x => x.Def.Id).Take(n).ToList();
            Assert.AreEqual(n, bots.Count, "dàn bot phải có đủ người chế độ " + mode);
            foreach (var b in bots) { b.S.Lvl = 58; b.S.Fr = 0; }
            for (int i = 0; i < 20 * 40; i++)
            {
                foreach (var b in bots) { b.On = true; b.S.Quit = 0; b.Act = "luyen"; b.Stall = false; b.S.Map = g.Map.Def.Id; b.ActT = 1e12; }
                g.Tick(DT); g.Events.Clear(); g.Player.Hp = g.Player.St.HpMax;
                var got = g.Pcs.Where(a => bots.Exists(b => g.PcBotId(a) == b.Def.Id)).ToList();
                if (got.Count == n) return got;
            }
            Assert.Fail("bot không hiện thân"); return null;
        }

        static void Near(Game g, Actor a, double d = 6)
        {
            var at = PathFind.NearestFree(g.Map, new Pt(a.X + d, a.Y)) ?? new Pt(a.X + d, a.Y); g.Player.X = at.X; g.Player.Y = at.Y; g.Player.Path = new List<Pt>();
        }

        [Test]
        public void BotDaBaiSuDungNhuNguoiChoi()
        {
            // Bot đã bái sư là nhân vật đầy đủ (Chars.BuildFighter): có bộ não PK chung từ lúc hiện thân, mặc đồ bộ sư môn của nhánh
            var g = Field(); var a = Bring(g, "dosat", 1)[0];
            var k = g.PkMindOf(a); Assert.IsNotNull(k, "bot đã bái sư có bộ não PK"); Assert.IsNotNull(k.Char);
            Assert.AreEqual(g.PcDef(a).Branch, k.Char.Branch);
            if (Jx2Items.Loaded) Assert.IsTrue(k.Char.Equip.Values().Exists(it => it?.T != null && Jx2Items.Get(it.T)?.Line == "sm"), "mặc đồ bộ sư môn");
            Assert.Greater(a.St.HpMax, 10000, "sinh lực như người chơi cùng cấp có đồ bộ");
        }

        /// <summary>
        /// Bốn bot Đồ sát đứng sát người chơi trong 30 giây: số bot cùng đánh nhiều nhất, có gọi đồng bọn không, bot gọi có nói câu trên kênh
        /// Lân cận không (câu gọi đồng bọn của DoSatTalk)
        /// </summary>
        static (int most, bool called, bool said) Gang(Game g)
        {
            var bots = Bring(g, "dosat", 4); g.GhChatK = 1;
            foreach (var a in bots) { a.X = g.Player.X + 4; a.Y = g.Player.Y; }
            int most = 0; bool called = false, said = false; string caller = null;
            for (int i = 0; i < 20 * 30; i++)
            {
                g.Tick(DT);
                foreach (var e in g.Events)
                {
                    if (e is not LogEvent l) continue;
                    int gi = l.Text.IndexOf(" gọi "); if (l.Text.Contains("tới đánh hội đồng") && gi > 0) { called = true; caller ??= l.Text.Substring(0, gi); }
                    if (caller != null && l.Tone == "ln" && l.Text.StartsWith(caller + ": ")) said = true;
                }
                g.Events.Clear(); g.Player.Hp = g.Player.St.HpMax;
                most = Math.Max(most, g.Pcs.Count(a => g.PcHostile(a) && a.Hp > 0));
            }
            return (most, called, said);
        }

        [Test]
        public void DemChiMotBotDanhNguoiChoi()
        {
            // Chủ dự án chốt 27/12/2026: từ 23:00 tới 07:00 (giờ GMT+7 của đồng hồ giờ thật trong game) tối đa DoSat.NIGHT_GANG bot đánh người
            // chơi, không gọi đồng bọn. 23:00 đúng là đêm, 06:59 vẫn là đêm, 07:00 là ngày
            var g = Field(5, At(DoSat.NIGHT_FROM)); Assert.IsTrue(g.DsNight, "23:00 là đêm");
            var (most, called, _) = Gang(g);
            Assert.IsTrue(g.DsNight, "30 giây sau vẫn là đêm");
            Assert.IsFalse(called, "ban đêm không gọi đồng bọn");
            Assert.Greater(most, 0, "ban đêm vẫn có bot gây sự");
            Assert.LessOrEqual(most, DoSat.NIGHT_GANG, "ban đêm tối đa một bot đánh người chơi");
            Assert.IsTrue(Field(5, At(DoSat.NIGHT_TO) - 60e3).DsNight, "06:59 vẫn là đêm");
        }

        [Test]
        public void BayGioSangLaiDanhHoiDong()
        {
            // 07:00 hết khung đêm: lại gọi đồng bọn, cùng lúc tới DoSat.GANG bot như ban ngày
            var g = Field(5, At(DoSat.NIGHT_TO)); Assert.IsFalse(g.DsNight, "07:00 là ngày");
            var (most, called, said) = Gang(g);
            Assert.IsTrue(called, "ban ngày bot gây sự gọi đồng bọn");
            Assert.IsTrue(said, "bot gọi đồng bọn nói câu trên kênh Lân cận");
            Assert.GreaterOrEqual(most, 2, "có lúc từ hai bot cùng đánh");
            Assert.LessOrEqual(most, DoSat.GANG);
        }

        [Test]
        public void AutoBoQuaiDanhTraKePk()
        {
            // Chủ dự án chốt 26/12/2026: auto của người chơi bỏ quái, quay sang đánh trả bot đang PK mình
            var g = Field(11); var a = Bring(g, "dosat", 1)[0];
            var bot = new LacKiem.Bot.Bot(g); bot.Start();
            bool hostile = false, onPk = false; double hp0 = 0;
            for (int i = 0; i < 20 * 40 && !onPk; i++)
            {
                if (!hostile) { var at = PathFind.NearestFree(g.Map, new Pt(g.Player.X + 6, g.Player.Y)); if (at != null) { a.X = at.X; a.Y = at.Y; } }
                bot.Tick(DT); g.Tick(DT); g.Events.Clear(); g.Player.Hp = g.Player.St.HpMax;
                if (!hostile && g.PcHostile(a)) { hostile = true; hp0 = a.Hp; }
                if (hostile && g.Order != null && g.Order.Target == a.Id) onPk = true;
            }
            Assert.IsTrue(hostile, "bot Đồ sát gây sự");
            Assert.IsTrue(onPk, "auto quay sang đánh kẻ PK");
            for (int i = 0; i < 20 * 6; i++) { bot.Tick(DT); g.Tick(DT); g.Events.Clear(); g.Player.Hp = g.Player.St.HpMax; }
            Assert.Less(a.Hp, a.St.HpMax, "auto đánh trúng kẻ PK");
        }

        [Test]
        public void NguoiChoiGucThiBotDangPkKhongBiGanVeCho()
        {
            // Chủ dự án chốt 27/12/2026: người chơi gục thì bot giang hồ đang PK không bị gắn Returning như quái về chỗ (cờ đó làm nó chỉ nhận 20% sát
            // thương). Bot đang bị choáng lúc người chơi gục là ca từng giữ cờ, vì DsTick không chạy nên PkStop chưa gỡ
            var g = Field(11); var a = Bring(g, "dosat", 1)[0]; bool hostile = false;
            for (int i = 0; i < 20 * 40 && !hostile; i++)
            {
                var at = PathFind.NearestFree(g.Map, new Pt(g.Player.X + 3, g.Player.Y)); if (at != null) { a.X = at.X; a.Y = at.Y; }
                g.Tick(DT); g.Events.Clear(); g.Player.Hp = g.Player.St.HpMax; hostile = g.PcHostile(a);
            }
            Assert.IsTrue(hostile && g.Mobs.Contains(a), "bot Đồ sát đang giao chiến");
            a.Target = g.Player.Id; a.Buffs.Add(new Buff { Id = "thu-choang", Name = "Choáng", Dur = 3, T = 3, Good = false, Stun = true });
            var sd = Skills.At(Skills.SKILL[Skills.Basic(g.PkMindOf(a).Char.Sect, g.PkMindOf(a).Char.Branch).Id], 1);
            g.Zones.Add(new Zone { Id = 9e8, X = g.Player.X, Y = g.Player.Y, R = 2, T = 0, Dur = 1.5, Every = 0.25, Next = 0, Owner = a.Id, Skill = sd, Coef = 1, Friendly = false });
            g.Player.Hp = 1;
            for (int i = 0; i < 20 && !g.Dead; i++) { if (g.Player.Hp > 0) g.Player.Hp = 1; g.Tick(DT); g.Events.Clear(); }
            Assert.IsTrue(g.Dead, "người chơi gục");
            Assert.AreNotEqual(true, a.Returning, "bot đang PK không bị gắn về chỗ");
        }

        [Test]
        public void GayHoiDongKhongQuaBaNguoi()
        {
            // Bốn bot Đồ sát quanh người chơi: bot gây sự gọi đồng bọn tới (đánh hội đồng), nhưng cùng lúc không quá DoSat.GANG người
            var g = Field(5); var bots = Bring(g, "dosat", 4);
            foreach (var a in bots) { a.X = g.Player.X + 4; a.Y = g.Player.Y; }
            int most = 0; bool called = false;
            for (int i = 0; i < 20 * 30; i++)
            {
                g.Tick(DT);
                foreach (var e in g.Events) if (e is LogEvent l && l.Text.Contains("tới đánh hội đồng")) called = true;
                g.Events.Clear(); g.Player.Hp = g.Player.St.HpMax;
                most = Math.Max(most, g.Pcs.Count(a => g.PcHostile(a)));
            }
            Assert.IsTrue(called, "bot gây sự gọi đồng bọn");
            Assert.GreaterOrEqual(most, 2, "có lúc từ hai bot cùng đánh");
            Assert.LessOrEqual(most, DoSat.GANG, "không quá GANG bot cùng đánh một người");
        }

        [Test]
        public void SapChetThiChayRoiQuayLaiBaoThu()
        {
            // Bot đang đánh mà máu dưới ngưỡng, hết bình: khinh công hay chạy bộ ra xa, thoát thì nuôi thù; hồi đủ máu, qua DoSat.BACK giây thì quay lại
            var g = Field(7); var a = Bring(g, "dosat", 1)[0]; Near(g, a);
            bool hostile = false;
            for (int i = 0; i < 20 * 20 && !hostile; i++) { g.Tick(DT); g.Events.Clear(); g.Player.Hp = g.Player.St.HpMax; a.Hp = a.St.HpMax; hostile = g.PcHostile(a); }
            Assert.IsTrue(hostile, "bot Đồ sát gây sự");
            for (int i = 0; i < 20 * 4; i++) { g.Tick(DT); g.Events.Clear(); g.Player.Hp = g.Player.St.HpMax; }
            var k = g.PkMindOf(a); k.Body.FoePots = k.Body.PotMax; a.Hp = a.St.HpMax * 0.12;
            bool fled = false; double far = 0;
            for (int i = 0; i < 20 * 15; i++)
            {
                g.Tick(DT); g.Events.Clear(); g.Player.Hp = g.Player.St.HpMax; g.Order = null; g.Player.Path = new List<Pt>();
                if (a.Hp > 0) a.Hp = Math.Min(a.Hp, a.St.HpMax * 0.12);
                fled |= g.PcFleeing(a);
                far = Math.Max(far, Math.Sqrt((a.X - g.Player.X) * (a.X - g.Player.X) + (a.Y - g.Player.Y) * (a.Y - g.Player.Y)));
                if (!g.PcHostile(a)) break;
            }
            Assert.IsTrue(fled, "sắp chết, hết bình thì chạy");
            Assert.Greater(far, DoSat.SAFE * 0.7, "chạy ra xa người chơi");
            Assert.IsFalse(g.PcHostile(a), "ra xa thì thôi giao chiến");
            Assert.IsTrue(g.PcGrudge(a), "chạy thoát thì nuôi thù");
            Assert.Greater(k.Fled, 0);
            // Chưa hết DoSat.BACK giây thì chưa quay lại dù đứng gần
            Near(g, a); a.Hp = a.St.HpMax;
            for (int i = 0; i < 20 * 5; i++) { g.Tick(DT); g.Events.Clear(); g.Player.Hp = g.Player.St.HpMax; Assert.IsFalse(g.PcHostile(a), "vừa chạy thoát thì chưa quay lại ngay"); }
            bool back = false;
            for (int i = 0; i < 20 * (int)(DoSat.BACK + 10) && !back; i++) { g.Tick(DT); g.Events.Clear(); g.Player.Hp = g.Player.St.HpMax; a.Hp = a.St.HpMax; Near(g, a); back = g.PcHostile(a); }
            Assert.IsTrue(back, "hồi máu xong thì quay lại báo thù");
            Assert.Greater(k.Returns, 0, "đếm lần quay lại báo thù");
        }

        [Test]
        public void HaNguoiChoiXongThiNghi()
        {
            // Cả bọn hạ được người chơi thì nghỉ DoSat.SATED giây mới gây sự lại, không canh chỗ người chơi hồi sinh
            var g = Field(9); var bots = Bring(g, "dosat", 2); Near(g, bots[0], 4);
            bool hostile = false;
            for (int i = 0; i < 20 * 20 && !hostile; i++) { g.Tick(DT); g.Events.Clear(); hostile = g.Pcs.Exists(a => g.PcHostile(a)); }
            Assert.IsTrue(hostile, "bot Đồ sát gây sự");
            for (int i = 0; i < 20 * 120 && !g.Dead; i++) { g.Tick(DT); g.Events.Clear(); g.Player.Hp = Math.Min(g.Player.Hp, g.Player.St.HpMax * 0.2); }
            Assert.IsTrue(g.Dead, "người chơi máu thấp bị hạ");
            g.Revive(true); g.Player.Hp = g.Player.St.HpMax;
            for (int i = 0; i < 20 * (int)(DoSat.SATED - 20); i++)
            {
                g.Tick(DT); g.Events.Clear(); g.Player.Hp = g.Player.St.HpMax;
                Assert.IsFalse(g.Pcs.Exists(a => g.PcHostile(a)), "vừa hạ người chơi thì cả bọn nghỉ");
                if (i % 40 == 0 && g.Pcs.Count > 0) Near(g, g.Pcs[0], 5);
            }
        }
    }
}
