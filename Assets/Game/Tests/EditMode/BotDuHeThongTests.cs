// Bot đủ hệ thống như nhân vật chính (chủ dự án chốt 02/01/2027), vòng 1: trùng sinh riêng của mọi bot giang hồ, phe cố định, cùng một nhân
// vật đầy đủ khi PK, vào đội, vào chiến trường
using System.Linq;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Save;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class BotDuHeThongTests
    {
        const double H = 3600e3, AT21 = Economy.SIM_EPOCH + 13 * H;
        bool jx2Was;
        [SetUp] public void Nap() { jx2Was = World.JX2_ONLY; World.JX2_ONLY = true; if (!Jx2Items.LoadDefault()) Assert.Ignore("chưa có Jx2Data/items.tsv"); }
        [TearDown] public void Bo() => World.JX2_ONLY = jx2Was;

        static Game NewGame(double lvl = 60, double rebirth = 0)
        {
            var c = Chars.NewChar("Thiếu hiệp", new NewLook { Gender = "nam" }, BotConfig.DefaultBot(), AT21);
            c.Lvl = lvl; c.Rebirth = rebirth; var g = new Game(c, 3) { GhOn = true }; Run(g, 0.1); return g;
        }
        static void Run(Game g, double secs) { for (int i = 0, n = (int)(secs / 0.05); i < n; i++) { g.Tick(0.05); g.Events.Clear(); } }
        static GhBot Rec(Game g, string name) { var d = GiangHo.ALL.First(x => x.Name == name); return g.C.Gh.Bots.First(b => b.Id == d.Id); }

        [Test]
        public void PheCoDinhVaTrungSinhGieo()
        {
            Assert.AreEqual(50, GiangHo.ALL.Count(d => GiangHo.SideOf(d) == Points.SIDE_TONG), "nửa Tống nửa Liêu");
            var g = NewGame(60, 2);
            foreach (var b in g.C.Gh.Bots)
            {
                var d = GiangHo.ALL.First(x => x.Id == b.Id);
                Assert.AreEqual(GiangHo.SideOf(d), b.Side, b.Id);
                Assert.IsTrue(b.Rebirth >= 1 && b.Rebirth <= 3, b.Id + " trùng sinh " + b.Rebirth);
            }
            Assert.Greater(g.C.Gh.Bots.Select(b => b.Rebirth).Distinct().Count(), 1, "trùng sinh khác nhau theo bot");
            // Thế giới cũ chưa có trùng sinh, phe: gieo một lần khi nạp
            foreach (var b in g.C.Gh.Bots) { b.Side = null; b.Rebirth = 0; }
            g.C.Mats.Delete(GiangHo.K_TS);
            var c2 = SaveFile.Parse(SaveFile.Serialize(g.C), AT21); var g2 = new Game(c2, 3) { GhOn = true }; Run(g2, 0.1);
            Assert.IsTrue(g2.C.Gh.Bots.All(b => b.Side != null && b.Rebirth >= 1));
        }

        [Test]
        public void BotTrungSinhKhiDuCap()
        {
            var g = NewGame(); var b = g.C.Gh.Bots.First(x => !(x.Quit > 0)); double rb = b.Rebirth;
            // Cấp trùng sinh như người chơi: lần đầu 115, mỗi lần sau thêm 1 (bot gieo trùng sinh 1..3 nên cần 116..118)
            Assert.Less(Economy.RebirthLevel(rb), Bots.LVL_MAX); b.Lvl = Economy.RebirthLevel(rb) - 0.001;
            var c = SaveFile.Parse(SaveFile.Serialize(g.C), AT21); c.Epoch = AT21 + 72 * H;
            var g2 = new Game(c, 3) { GhOn = true }; Run(g2, 0.1);
            var b2 = g2.C.Gh.Bots.First(x => x.Id == b.Id);
            Assert.AreEqual(rb + 1, b2.Rebirth, "tới cấp trùng sinh thì trùng sinh"); Assert.Less(b2.Lvl, Economy.RebirthLevel(rb), "về cấp thấp rồi lên lại");
        }

        [Test]
        public void ChienTruongTheoPheVaCapRieng()
        {
            var g = NewGame(); g.C.Sect = "vodang"; g.C.Branch = "daogia"; g.C.Side = Points.SIDE_TONG;
            g.C.Skills = new JsMap<double> { [Skills.Basic("vodang", "daogia").Id] = 1 }; g.Refresh();
            Assert.IsTrue(g.EnterBattle(), g.BattleWhy());
            Assert.AreEqual(ChienTruong.ALLY_N, g.Allies.Count); var foes = g.Mobs.Where(m => m.Kind == "bf").ToList(); Assert.AreEqual(ChienTruong.FOE_N, foes.Count);
            foreach (var a in g.Allies)
            {
                var r = Rec(g, a.Name); Assert.AreEqual(Points.SIDE_TONG, r.Side, a.Name + " đồng đội phải cùng phe Tống");
                Assert.AreEqual(System.Math.Max(Skills.SECT_JOIN_LVL, System.Math.Floor(r.Lvl)), a.Lvl, a.Name + " cấp riêng");
                Assert.AreEqual(r.Rebirth, g.AllyChar(a).Rebirth, a.Name + " trùng sinh riêng");
            }
            foreach (var m in foes) Assert.AreEqual(Points.SIDE_LIEU, Rec(g, m.Name).Side, m.Name + " địch phải là phe Liêu");
        }

        [Test]
        public void VaoDoiGiuNhanVatDayDu()
        {
            var g = NewGame(); g.Enter(World.HOME); Run(g, 2);
            var on = g.Gh.FirstOrDefault(x => x.On && !x.Stall && x.S.Lvl >= 20 && !string.IsNullOrEmpty(x.Def.Branch) && g.GhInviteWhy(x.Def.Id) == null);
            Assert.IsNotNull(on, "không có bot online để mời");
            Assert.IsTrue(g.GhInvite(on.Def.Id));
            var c = g.AllyChar(g.Allies.Last());
            Assert.AreEqual(on.S.Rebirth, c.Rebirth, "đồng đội mang trùng sinh riêng");
            Assert.IsTrue(c.Equip.Values().Any(it => it != null && it.T != null && Jx2Items.Get(it.T)?.Line == "sm"), "đồng đội mặc đồ sư môn như lúc PK");
            Assert.AreEqual(g.GhPower(on), Chars.CharPower(c), 1e-6, "lực chiến trên bảng khớp nhân vật trong đội");
        }

        [Test]
        public void DungHeThongTheoHang()
        {
            // Đợt 2a: cường hóa Kim Xà, Dung Luyện, thuốc và món ăn, tâm pháp [Siêu], mật tịch chung bị động, Thái Dịch, đá theo hạng
            FighterSpec Spec(int tier, bool arena = false) => new FighterSpec { Name = "Ảo", Gender = "nam", Sect = "vodang", Branch = "daogia", Lvl = 110, Rebirth = 9, Tier = tier, Seed = 7, Arena = arena };
            var f = Chars.BuildFighter(Spec(2)); var t = FighterBuild.TIERS[2];
            Assert.IsTrue(KimXa.SLOTS.All(sl => f.Equip[sl] == null || f.Equip[sl].Plus == t.KxPlus), "Kim Xà cường hóa theo hạng");
            for (int p = 0; p < DungLuyen.SLOT.Length; p++) Assert.AreEqual(System.Math.Min(t.DlCap, DungLuyen.CapOf(0, DungLuyen.MAX_RANK)), f.Mats[DungLuyen.LvlKey(p)], "Dung Luyện vị trí " + p);
            Assert.Greater(f.Mats[LatVat.K_TNT_END], 0); Assert.Greater(f.Mats[LatVat.K_BB_END], 0); Assert.IsTrue(LatVat.K_FOOD_END.All(k => f.Mats[k] > 0), "hạng cao ăn đủ ba món");
            Assert.IsTrue(f.Skills.Keys().Any(MatTich99.IsTamPhap), "tâm pháp [Siêu] từ cấp 99");
            Assert.AreEqual(t.ChungThanh, f.Skills["jx495"]); Assert.AreEqual(t.ChungThanh, f.Skills["jx496"]);
            Assert.AreEqual(ThaiDich.MAX, f.Mats[ThaiDich.K_N], "Thái Dịch đủ 100 lần ở hạng cao nhất");
            // Lôi đài không thuốc, món ăn; hạng thấp nhất vẫn có đá, Thái Dịch, Kim Xà, mật tịch chung
            var a = Chars.BuildFighter(Spec(2, true)); Assert.AreEqual(0, a.Mats[LatVat.K_TNT_END]); Assert.IsTrue(LatVat.K_FOOD_END.All(k => a.Mats[k] == 0));
            var low = Chars.BuildFighter(Spec(0)); Assert.Greater(low.Mats[ThaiDich.K_N], 0); Assert.Greater(low.Skills["jx495"], 0);
            Assert.IsTrue(Items.SLOTS.Any(sl => low.Equip[sl]?.Gem != null && low.Equip[sl].Gem.Count > 0), "người mới cũng có đá");
            // Chỉ số hạng cao hơn hẳn hạng thấp
            Assert.Greater(Chars.CharPower(f), Chars.CharPower(low) * 1.2);
        }
    }
}
