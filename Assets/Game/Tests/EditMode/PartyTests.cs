// Tổ đội người chơi ảo (Data/Bots.cs, Data/ChatCmd.cs, Sim/Game.Party.cs; chủ dự án 22/12/2026)
using System.Collections.Generic;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class PartyTests
    {
        static readonly Dictionary<string, string> SECTS = new Dictionary<string, string> { ["ngami"] = "Nga Mi", ["thieulam"] = "Thiếu Lâm", ["duongmon"] = "Đường Môn" };

        [Test]
        public void HieuLenhChat()
        {
            var r = ChatCmd.Parse("pt đi tàng kiếm", SECTS); Assert.AreEqual("party", r.Kind); Assert.AreEqual("tangkiem", r.Dest);
            r = ChatCmd.Parse("PT 6", SECTS); Assert.AreEqual("party", r.Kind); Assert.AreEqual(6, r.N);
            r = ChatCmd.Parse("lập đội", SECTS); Assert.AreEqual("party", r.Kind);
            r = ChatCmd.Parse("mời nga mi", SECTS); Assert.AreEqual("invite", r.Kind); Assert.AreEqual("ngami", r.Sect);
            r = ChatCmd.Parse("moi nm", SECTS); Assert.AreEqual("ngami", r.Sect);
            r = ChatCmd.Parse("mời Kiếm Gãy", SECTS); Assert.AreEqual("invite", r.Kind); Assert.AreEqual("kiem gay", r.Name);
            Assert.AreEqual("kick", ChatCmd.Parse("kick sợ vợ", SECTS).Kind);
            Assert.AreEqual("disband", ChatCmd.Parse("Giải tán!", SECTS).Kind);
            Assert.AreEqual("follow", ChatCmd.Parse("theo tôi", SECTS).Kind);
            Assert.AreEqual("hold", ChatCmd.Parse("đứng yên", SECTS).Kind);
            Assert.AreEqual("list", ChatCmd.Parse("đội", SECTS).Kind);
            Assert.AreEqual("go", ChatCmd.Parse("vào tàng kiếm", SECTS).Kind);
            Assert.AreEqual("help", ChatCmd.Parse("giup", SECTS).Kind);
            Assert.AreEqual("none", ChatCmd.Parse("hôm nay trời đẹp", SECTS).Kind);
        }

        [Test]
        public void LapDoiDuHePhaiMoiKickGiaiTan()
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 5);
            c.Stat.Time = 3600 * 30; c.Lvl = 50;
            g.Chat("pt");
            Assert.AreEqual(Bots.PARTY_DEFAULT, g.Allies.Count);
            var sects = new HashSet<string>(); foreach (var a in g.Allies) sects.Add(g.AllyDef(a).Sect);
            Assert.AreEqual(g.Allies.Count, sects.Count, "mỗi bot một phái khác nhau");
            foreach (var a in g.Allies) { Assert.Greater(a.St.HpMax, 100); Assert.AreEqual(g.BotLvl(g.AllyDef(a)), a.Lvl); }
            int n0 = g.Allies.Count; g.Chat("mời nga mi");
            Assert.AreEqual(n0 + 1, g.Allies.Count); Assert.AreEqual("ngami", g.AllyDef(g.Allies[g.Allies.Count - 1]).Sect);
            string victim = g.AllyDef(g.Allies[0]).Name; g.Chat("kick " + victim);
            Assert.AreEqual(n0, g.Allies.Count); Assert.IsFalse(g.Allies.Exists(a => a.Name == victim));
            g.Chat("giải tán"); Assert.AreEqual(0, g.Allies.Count);
            // Bot lên cấp theo giờ chơi
            var b = Bots.ALL[0]; Assert.Greater(Bots.LvlAt(b, 3600 * 40), Bots.LvlAt(b, 0));
        }

        [Test]
        public void BotTuDanhQuai()
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 5);
            c.Stat.Time = 3600 * 30; g.StartTest("thieulam"); g.Events.Clear();
            g.Chat("pt");
            var t = g.Mobs.Find(m => m.Def.Id == "honhan"); g.Mobs.RemoveAll(m => m != t);
            t.X = g.Player.X + 3; t.Y = g.Player.Y; t.Path.Clear();
            // Người chơi đứng choáng: mọi sát thương lên hình nhân là của bot
            g.Player.Buffs.Add(new Buff { Id = "test", Name = "test", T = 999, Dur = 999, Stun = true });
            g.Attack(t.Id); double hp0 = t.Hp; bool cast = false;
            for (int i = 0; i < 400; i++) { g.Tick(0.05); g.Events.Clear(); foreach (var a in g.Allies) cast |= a.State == "cast"; }
            Assert.IsTrue(cast, "bot phải ra chiêu"); Assert.Less(t.Hp, hp0, "bot phải gây sát thương");
            foreach (var a in g.Allies) Assert.Less(System.Math.Sqrt((a.X - g.Player.X) * (a.X - g.Player.X) + (a.Y - g.Player.Y) * (a.Y - g.Player.Y)), Bots.ASSIST_R + 3, "bot ở quanh người chơi");
        }

        [Test]
        public void BotGianCachXuatChieuTinhTuLucDutDongTac()
        {
            // Chủ dự án 25/12/2026: giãn cách xuất chiêu tính từ lúc dứt động tác cho mọi nhân vật, cả bot tổ đội: trong lúc bot ra đòn chiêu
            // có hồi chiêu thì hồi chiêu của chiêu đó đứng yên, dứt động tác mới trôi
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 5);
            c.Stat.Time = 3600 * 30; g.StartTest("thieulam"); g.Events.Clear();
            g.Chat("pt");
            var t = g.Mobs.Find(m => m.Def.Id == "honhan"); g.Mobs.RemoveAll(m => m != t);
            t.X = g.Player.X + 3; t.Y = g.Player.Y; t.Path.Clear();
            g.Player.Buffs.Add(new Buff { Id = "test", Name = "test", T = 999, Dur = 999, Stun = true });
            g.Attack(t.Id);
            var F = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
            var ally = (System.Collections.IDictionary)typeof(Game).GetField("ally", F).GetValue(g);
            JsMap<double> CdsOf(Actor a) { var s = ally[a.Id]; return (JsMap<double>)s.GetType().GetField("Cds").GetValue(s); }
            int held = 0, ran = 0;
            var last = new Dictionary<double, (string Id, double Cd)>(); var done = new Dictionary<double, (string Id, double Cd)>();
            for (int i = 0; i < 600; i++)
            {
                g.Tick(0.05); g.Events.Clear();
                foreach (var a in g.Allies)
                {
                    if (!ally.Contains(a.Id)) continue;
                    var cds = CdsOf(a); string id = a.State == "cast" ? a.CastId : null; double cd = id != null ? cds[id] : 0;
                    // chiêu vừa dứt động tác ở nhịp trước: nhịp này hồi chiêu đã trôi
                    if (done.TryGetValue(a.Id, out var f)) { if (cds[f.Id] < f.Cd - 1e-9) ran++; done.Remove(a.Id); }
                    if (last.TryGetValue(a.Id, out var o) && o.Id != null && o.Cd > 0)
                    {
                        // vẫn đang ra đòn đúng chiêu đó: hồi chiêu không đổi
                        if (id == o.Id && a.StateT > 0.05) { Assert.AreEqual(o.Cd, cd, 1e-9, a.Name + " đang ra đòn " + id); held++; }
                        else if (id != o.Id) done[a.Id] = (o.Id, cds[o.Id]);
                    }
                    last[a.Id] = (id, cd);
                }
            }
            Assert.Greater(held, 10, "có bot ra đòn chiêu có hồi chiêu"); Assert.Greater(ran, 0, "dứt động tác thì hồi chiêu trôi");
        }

        [Test]
        public void BotCapThapLaTanThuVanDanhQuai()
        {
            // Chủ dự án 23/12/2026: lập đội lúc cấp 8 thì bot đứng im (chiêu phái JX2 mở từ cấp 10, bot cấp thấp không có chiêu nào)
            // Giang hồ bật như trong game: lập đội lấy bot giang hồ đang online, cấp gần người chơi nhất
            var c = Chars.NewChar("Thử", new NewLook { Gender = "nam" }, BotConfig.DefaultBot(), Economy.SIM_EPOCH + 13 * 3600e3); c.Lvl = 8;
            var g = new Game(c, 5); g.GhOn = true; g.Refresh();
            var field = World.MAPS.Find(m => m.Town != true && World.Open(m.Id) && m.Camps != null && m.Camps.Count > 0 && m.Min <= 10);
            Assert.IsNotNull(field, "phải có bãi cho cấp thấp"); g.Enter(field.Id);
            for (int i = 0; i < 20 * 5; i++) { g.Tick(0.05); g.Events.Clear(); }
            g.Chat("pt");
            Assert.Greater(g.Allies.Count, 0);
            Assert.IsTrue(g.Allies.Exists(a => a.Lvl < Skills.SECT_JOIN_LVL), "người chơi cấp 8 thì đội có bot dưới cấp bái sư");
            foreach (var a in g.Allies) if (a.Lvl < Skills.SECT_JOIN_LVL) Assert.AreEqual("tanthu", g.AllyChar(a).Sect, "bot dưới cấp bái sư là Tân Thủ");
            var t = g.Mobs.Find(m => m.Hp > 0); Assert.IsNotNull(t, "map đầu phải có quái");
            g.Mobs.RemoveAll(m => m != t);
            var at = PathFind.NearestFree(g.Map, new Pt(g.Player.X + 3, g.Player.Y)); t.X = at.X; t.Y = at.Y; t.Path.Clear();
            g.Player.Buffs.Add(new Buff { Id = "test", Name = "test", T = 999, Dur = 999, Stun = true });
            // Quái bị dời khỏi bãi nên đánh chưa chết là nó bỏ về bãi, hồi đầy máu: xét máu thấp nhất trong trận, không xét máu lúc cuối
            g.Attack(t.Id); double hp0 = t.Hp, low = hp0; bool cast = false;
            for (int i = 0; i < 400 && t.Hp > 0; i++) { g.Tick(0.05); g.Events.Clear(); foreach (var a in g.Allies) cast |= a.State == "cast"; low = System.Math.Min(low, t.Hp); }
            Assert.IsTrue(cast, "bot Tân Thủ phải ra chiêu"); Assert.Less(low, hp0, "bot Tân Thủ phải gây sát thương");
        }

        /* ---------- Bảng Tổ Đội (docs/thiet-ke/giao-dien/to-doi.md mục 4) ---------- */

        static Game Bare(double lvl = 50)
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 5);
            c.Stat.Time = 3600 * 30; c.Lvl = lvl; g.Refresh(); return g;
        }

        static List<double> Ids(Game g) { var r = new List<double>(); foreach (var a in g.Allies) r.Add(a.Id); return r; }

        [Test]
        public void BangToDoiKichDungNguoi()
        {
            var g = Bare(); g.FormParty(4); Assert.AreEqual(4, g.Allies.Count);
            var before = Ids(g); var victim = g.Allies[1]; string name = victim.Name;
            Assert.IsFalse(g.KickAlly(-12345), "id không có trong đội thì không kích ai");
            Assert.AreEqual(4, g.Allies.Count);
            double rev = g.Rev;
            Assert.IsTrue(g.KickAlly(victim.Id));
            Assert.AreEqual(3, g.Allies.Count); Assert.Greater(g.Rev, rev, "kích xong bảng phải dựng lại");
            Assert.IsFalse(g.Allies.Exists(a => a.Id == victim.Id || a.Name == name), "đúng người bị kích rời đội");
            before.Remove(victim.Id); CollectionAssert.AreEqual(before, Ids(g), "những người còn lại giữ nguyên, đúng thứ tự");
            Assert.IsNull(g.AllyDef(victim), "người bị kích không còn hồ sơ đồng đội");
            Assert.IsFalse(g.KickAlly(victim.Id), "kích lại người đã rời đội thì không có gì");
        }

        [Test]
        public void BangToDoiLapNhanhKhiDaCoDoiThiGoiThem()
        {
            // Luyện công: đội 4 người (3 đồng đội) bấm "Đủ 8 người" thì gọi thêm 4, ba người cũ giữ nguyên chỗ
            var g = Bare(); g.FormParty(3); var old = Ids(g); Assert.AreEqual(3, old.Count);
            Assert.AreEqual(Bots.PARTY_MAX - 1 - 3, g.FormParty(Bots.PARTY_MAX - 1));
            Assert.AreEqual(Bots.PARTY_MAX - 1, g.Allies.Count);
            CollectionAssert.AreEqual(old, Ids(g).GetRange(0, 3), "không thay người cũ");
            // Đã đủ người tối thiểu thì nút "Đội {n} người" không gọi thêm ai
            Assert.AreEqual(0, g.FormParty(Game.PartyNeed(null) - 1)); Assert.AreEqual(Bots.PARTY_MAX - 1, g.Allies.Count);

            // Tàng Kiếm từ đội 4 người: gọi đủ số tối thiểu của nơi đó thì thêm đúng một người đủ cấp
            g = Bare(); g.FormParty(3); old = Ids(g);
            int need = Game.PartyNeed(TangKiem.ROLE); Assert.AreEqual(TangKiem.MIN_PARTY, need);
            Assert.AreEqual(need - 1 - 3, g.FormParty(need - 1, TangKiem.ROLE));
            Assert.AreEqual(need - 1, g.Allies.Count); CollectionAssert.AreEqual(old, Ids(g).GetRange(0, 3));
            Assert.GreaterOrEqual(g.Allies[g.Allies.Count - 1].Lvl, g.PartyLvlNeed(TangKiem.ROLE));

            // Địa Huyền Cung (trần cấp 99): người gọi thêm nằm trong khoảng cấp mà PartyLvlNeed, PartyLvlCap báo
            g = Bare(85); g.C.Stat.Time = 40 * 3600; g.FormParty(2, DiaHuyenCung.ROLE); old = Ids(g);
            g.FormParty(Bots.PARTY_MAX - 1, DiaHuyenCung.ROLE);
            CollectionAssert.AreEqual(old, Ids(g).GetRange(0, old.Count));
            Assert.Greater(g.Allies.Count, old.Count, "đủ bot cấp 80 tới 99 để gọi thêm");
            foreach (var a in g.Allies)
            {
                Assert.GreaterOrEqual(a.Lvl, g.PartyLvlNeed(DiaHuyenCung.ROLE)); Assert.LessOrEqual(a.Lvl, Game.PartyLvlCap(DiaHuyenCung.ROLE));
            }
            Assert.AreEqual(DiaHuyenCung.PARTY_MIN, Game.PartyNeed(DiaHuyenCung.ROLE)); Assert.AreEqual(Bots.PARTY_DEFAULT + 1, Game.PartyNeed(null));
        }

        [Test]
        public void BangToDoiMoiTheoIdKhiGiangHoTat()
        {
            var g = Bare(); Assert.IsFalse(g.GhPool);
            var b = Bots.ALL.Find(x => x.Sect == "ngami");
            Assert.IsNull(g.InviteBlock(b.Id)); Assert.IsTrue(g.InviteById(b.Id));
            Assert.AreEqual(1, g.Allies.Count); Assert.AreEqual(b, g.AllyDef(g.Allies[0]));
            Assert.AreEqual("in", g.InviteBlock(b.Id)); Assert.IsFalse(g.InviteById(b.Id)); Assert.AreEqual(1, g.Allies.Count);
            Assert.AreEqual("none", g.InviteBlock("khong-co-ai"));
            g.FormParty(Bots.PARTY_MAX - 1);
            var free = Bots.ALL.Find(x => !g.InParty(x));
            Assert.AreEqual("full", g.InviteBlock(free.Id)); Assert.IsFalse(g.InviteById(free.Id)); Assert.AreEqual(Bots.PARTY_MAX - 1, g.Allies.Count);
        }

        [Test]
        public void BangToDoiLyDoMoiKhopGhInviteWhy()
        {
            // Giang hồ bật: mã lý do của bảng Tổ Đội theo đúng điều kiện của GhInviteWhy (bảng Hảo hữu)
            var c = Chars.NewChar("Thử", new NewLook { Gender = "nam" }, BotConfig.DefaultBot(), Economy.SIM_EPOCH + 13 * 3600e3); c.Lvl = 40;
            var g = new Game(c, 3); g.GhOn = true; g.Refresh();
            for (int i = 0; i < 20 * 5; i++) { g.Tick(0.05); g.Events.Clear(); }
            Assert.IsTrue(g.GhPool);
            var x = g.Gh.Find(o => o.On && !o.Stall && g.GhPartyOf(o) == null); Assert.IsNotNull(x);
            Assert.IsTrue(g.InviteById(x.Def.Id)); Assert.AreEqual(1, g.Allies.Count);
            foreach (var o in g.Gh)
            {
                string code = g.InviteBlock(o.Def.Id), why = g.GhInviteWhy(o.Def.Id);
                Assert.AreEqual(why == null, code == null, o.Def.Name + ": " + why);
                if (code == "in") StringAssert.Contains("trong đội", why);
                if (code == "off") StringAssert.Contains("không online", why);
                if (code == "stall") StringAssert.Contains("bày sạp", why);
                if (code == "busy") StringAssert.Contains("đội khác", why);
            }
            Assert.AreEqual("in", g.InviteBlock(x.Def.Id));
        }

        [Test]
        public void BangToDoiDoiCheDo()
        {
            var g = Bare(); g.FormParty(2); double rev = g.Rev;
            g.SetPartyMode("hold"); Assert.AreEqual("hold", g.PartyMode); Assert.Greater(g.Rev, rev);
            g.SetPartyMode("lung tung"); Assert.AreEqual("hold", g.PartyMode, "giá trị lạ thì bỏ qua");
            g.SetPartyMode("follow"); Assert.AreEqual("follow", g.PartyMode);
            g.Chat("đứng yên"); Assert.AreEqual("hold", g.PartyMode, "lệnh chat đi qua cùng lệnh");
            Assert.IsNull(g.PartyBusy());
        }

        /// <summary>
        /// Buff bot Nga Mi kiếm đặt lên người chơi nhân thời gian theo dòng kéo dài hỗ trợ trên đồ của bot, như người chơi tự tung (ThuongHai.BuffTimeK;
        /// chủ dự án chốt 30/12/2026: cơ chế như nhau mọi phe)
        /// </summary>
        [Test]
        public void BuffBotNhanThoiGianTheoDoNguoiTung()
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 5); c.Stat.Time = 3600 * 30;
            Assert.IsTrue(g.InviteById("bot12")); var a = g.Allies[g.Allies.Count - 1]; Assert.AreEqual(Bots.BUFFER, g.AllyDef(a).Branch);
            var p = g.Player; p.X = p.Px = a.X; p.Y = p.Py = a.Y;
            var sd = Skills.At(Skills.SKILL["jx86"], 1); a.St.AtkBuffT = 1; Assert.AreEqual(2, ThuongHai.BuffTimeK(sd, a.St), 1e-9);
            typeof(Game).GetMethod("AllyResolve", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).Invoke(g, new object[] { a, sd, null, a.X, a.Y });
            var b = p.Buffs.Find(x => x.Id == "jx86"); Assert.IsNotNull(b, "bot hỗ trợ buff cả người chơi");
            Assert.AreEqual(sd.Buff.Dur * 2, b.T.Value, 1e-9, "thời gian nhân dòng kéo dài hỗ trợ của bot");
            Assert.AreEqual(sd.Buff.Dur * 2, a.Buffs.Find(x => x.Id == "jx86").T.Value, 1e-9, "bot tự nhận cũng vậy");
        }
    }
}
