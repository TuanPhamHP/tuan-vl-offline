// Sát khí (Data/SatKhi.cs, Sim/Game.SatKhi.cs; docs/thiet-ke/sat-khi.md): bảng tiêu hao theo cấp của 22 chiêu trấn phái, tích theo từng nguồn,
// trần 10, không tung khi thiếu ô, cấm ở chiến trường, lôi đài, phó bản xóa hay khóa, Đấu hồn, Nghịch Lân, luyện cấp 6–10, offline trừ, AI
// đối thủ, luật auto
using System.Linq;
using System.Reflection;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class SatKhiTests
    {
        /// <summary>Bảng chung cost_momentum {{1,5},{2,6},{10,6},{11,8},{15,8},{16,10},{20,10}} và bảng Loan Phụng Cửu Thiên {{1,5},{20,10}}, lấy floor</summary>
        static readonly double[] GEN = { 5, 6, 6, 6, 6, 6, 6, 6, 6, 6, 8, 8, 8, 8, 8, 10, 10, 10, 10, 10 };
        static readonly double[] LP = { 5, 5, 5, 5, 6, 6, 6, 6, 7, 7, 7, 7, 8, 8, 8, 8, 9, 9, 9, 10 };
        const BindingFlags NP = BindingFlags.NonPublic | BindingFlags.Instance, NS = BindingFlags.NonPublic | BindingFlags.Static;

        bool jx2Was;
        [SetUp]
        public void Nap()
        {
            jx2Was = World.JX2_ONLY; World.JX2_ONLY = true;
            if (!Jx2Items.LoadDefault()) Assert.Ignore("chưa có Jx2Data/items.tsv");
        }
        [TearDown] public void Restore() => World.JX2_ONLY = jx2Was;

        /// <summary>Thiếu Lâm tục gia (chiêu trấn phái Dịch Cân Kinh jx32) cấp 90, mọi chiêu cấp cao nhất; TestBoost cho 10 điểm sát khí</summary>
        static Game NewGame()
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 3); g.Events.Clear();
            Assert.IsTrue(g.TestBoost("thieulam", "jx2")); c.Lvl = 90; g.Refresh(); return g;
        }
        static void Set(Game g, double v) => g.C.Mats[SatKhi.K_SK] = v;
        static void Tick(Game g, double dt) => typeof(Game).GetMethod("SkTick", NP).Invoke(g, new object[] { dt });
        static void Kill(Game g, bool big) => typeof(Game).GetMethod("SkKill", NP).Invoke(g, new object[] { big });
        static void KillPc(Game g) => typeof(Game).GetMethod("SkKillPc", NP).Invoke(g, null);
        static Actor Mob(Game g, MobDef d, bool elite)
        {
            var mk = typeof(Game).GetMethod("MkMob", NP);
            return (Actor)mk.Invoke(g, new object[] { d, 80.0, g.Player.X + 1, g.Player.Y, elite, true });
        }
        static void KillMob(Game g, Actor m) => typeof(Game).GetMethod("KillMob", NP).Invoke(g, new object[] { m });
        /// <summary>Tung jx32 ngay (chiêu quanh thân) từ trạng thái đứng yên, hết hồi chiêu</summary>
        static string Cast(Game g) { g.Player.State = "idle"; g.Cds = new JsMap<double>(); return g.Cast("jx32"); }

        [Test]
        public void BangTieuHao()
        {
            var sk = Skills.SKILLS.Where(s => s.Sk > 0).ToList();
            Assert.AreEqual(22, sk.Count, "22 chiêu trấn phái, mỗi lưu phái một chiêu");
            foreach (var s in sk)
            {
                Assert.AreEqual(20, Skills.MaxLv(s), s.Name);
                var tab = s.Id == "jx1196" ? LP : GEN;
                for (int l = 1; l <= 20; l++)
                {
                    var a = Skills.At(s, l);
                    Assert.AreEqual(tab[l - 1], a.Sk, s.Name + " cấp " + l);
                    Assert.AreEqual(0, a.Mp, s.Name + ": không tốn nội lực");
                    Assert.GreaterOrEqual(a.Cd, 1, s.Name + ": hồi chiêu tối thiểu của lõi (0 là đòn thường)");
                    Assert.Less(a.Cd, 60, s.Name + ": bỏ hồi chiêu 60 giây");
                }
                Assert.AreEqual(s.Id, SatKhi.TranOf(s.Branch), s.Name + ": chiêu trấn phái của nhánh");
            }
            Assert.IsNull(Skills.SKILL["jx1900"].Sk, "Linh Kiếm (chiêu con tự phát) không thu sát khí");
            foreach (var m in TranPhai.MASTERS) Assert.Greater(Skills.SKILL[m.Skill].Sk ?? 0, 0, m.Name + ": chiêu trấn phái của sư phụ tiêu sát khí");
            Assert.IsTrue(sk.Exists(s => s.Id == "jx89"), "Vạn Tướng Thần Công (tăng sức) cũng tiêu sát khí");
        }

        [Test]
        public void TichTheoNguonVaTran()
        {
            var g = NewGame(); Assert.IsTrue(g.SkOn); Assert.AreEqual(10, g.Sk, "TestBoost: quà sư phụ 10 điểm");
            Set(g, 0);
            Tick(g, 359.9); Assert.AreEqual(0, g.Sk); Tick(g, 0.2); Assert.AreEqual(1, g.Sk, "online +1 mỗi 360 giây");
            for (int i = 0; i < 99; i++) Kill(g, false);
            Assert.AreEqual(1, g.Sk, "99 quái thường chưa đủ"); Kill(g, false); Assert.AreEqual(2, g.Sk, "100 quái +1");
            Kill(g, true); Assert.AreEqual(3, g.Sk, "boss, tinh anh +1 mỗi con");
            KillPc(g); Assert.AreEqual(3, g.Sk); KillPc(g); Assert.AreEqual(4, g.Sk, "hạ 2 người +1");
            Set(g, 10); Kill(g, true); Tick(g, 360); Assert.AreEqual(10, g.Sk, "trần 10");
            // Hạ quái thật qua KillMob: boss, tinh anh tính +1
            Set(g, 0); var boss = World.MOBS.Values().First(d => d.Boss == true);
            KillMob(g, Mob(g, boss, false)); Assert.AreEqual(1, g.Sk, "hạ boss");
            KillMob(g, Mob(g, World.MOBS["jxm_360"], true)); Assert.AreEqual(2, g.Sk, "hạ tinh anh");
            KillMob(g, Mob(g, World.MOBS["jxm_360"], false)); Assert.AreEqual(2, g.Sk); Assert.AreEqual(1, g.C.Mats[SatKhi.K_MOB], "quái thường vào bộ đếm 100");
        }

        [Test]
        public void ChuaHocTranPhaiKhongTich()
        {
            var g = NewGame(); g.C.Skills["jx32"] = 0; g.C.Mats.Delete(SatKhi.K_SK);
            Assert.IsFalse(g.SkOn);
            Tick(g, 3600); Kill(g, true); Assert.AreEqual(0, g.Sk);
            Assert.IsFalse(g.C.Mats.Has(SatKhi.K_SK), "chưa học thì không ghi gì");
        }

        [Test]
        public void TungChieuTonTheoCap()
        {
            var g = NewGame(); var c = g.C;
            c.Skills["jx32"] = 1; Set(g, 4); Assert.AreEqual("sk", g.CanCast("jx32"), "cấp 1 tốn 5, có 4");
            Set(g, 5); Assert.AreEqual("ok", g.CanCast("jx32")); Assert.AreEqual("ok", Cast(g)); Assert.AreEqual(0, g.Sk, "trừ 5");
            c.Skills["jx32"] = 12; Set(g, 10); Assert.AreEqual("ok", Cast(g)); Assert.AreEqual(2, g.Sk, "cấp 11 tới 15 tốn 8");
            c.Skills["jx32"] = 20; Set(g, 9); g.Cds = new JsMap<double>(); Assert.AreEqual("sk", g.CanCast("jx32")); Set(g, 10); Assert.AreEqual("ok", Cast(g)); Assert.AreEqual(0, g.Sk, "cấp 16 tới 20 tốn 10");
            // Không hồi chiêu 60 giây: đủ ô là tung lại được ngay sau hồi chiêu tối thiểu
            Set(g, 10); Assert.AreEqual("ok", Cast(g)); Assert.Less(g.Cds["jx32"], 60);
        }

        [Test]
        public void CamChienTruongLoiDai()
        {
            var g = NewGame(); Set(g, 10);
            g.Bf = new Game.BattleState();
            Assert.AreEqual("skban", g.CanCast("jx32"), "chiến trường cấm trấn phái");
            Set(g, 5); Tick(g, 360); Kill(g, true); KillPc(g); KillPc(g); Assert.AreEqual(5, g.Sk, "chiến trường không tích");
            g.Bf = null; g.Duel = new DuelState();
            Assert.AreEqual("skban", g.CanCast("jx32"), "lôi đài cấm trấn phái");
            Tick(g, 360); Kill(g, true); Assert.AreEqual(5, g.Sk, "lôi đài không tích");
            g.Duel = null; Set(g, 10); Assert.AreEqual("ok", g.CanCast("jx32"));
        }

        [Test]
        public void PhoBanXoaHayKhoa()
        {
            var g = NewGame(); g.C.Skills["jx32"] = 1; Set(g, 7);
            g.Dungeon = new DungeonState { Id = LuongSon.ID }; Tick(g, 0.05);
            Assert.AreEqual(0, g.Sk, "Lương Sơn xóa về 0 lúc vào"); Kill(g, true); Tick(g, 360); Assert.AreEqual(0, g.Sk, "khóa tăng");
            g.Dungeon = null; Tick(g, 0.05); Set(g, 7);
            g.Dungeon = new DungeonState { Id = DiaHuyenCung.ID }; Tick(g, 0.05);
            Assert.AreEqual(7, g.Sk, "Địa Huyền Cung giữ ô"); Kill(g, true); Assert.AreEqual(7, g.Sk, "nhưng khóa tăng");
            Assert.AreEqual("ok", g.CanCast("jx32"), "trong phó bản vẫn tung được bằng ô mang vào");
            g.Dungeon = null; Tick(g, 0.05);
            var yv = new DungeonState { Id = YenVan.ID }; g.Dungeon = yv; Tick(g, 0.05); Assert.AreEqual(7, g.Sk, "Kiếm Đãng Yến Vân giữ ô");
            g.Dungeon = null; Tick(g, 0.05); Set(g, 6);
            g.Dungeon = new DungeonState { Id = "tangkiem" }; Tick(g, 0.05); Assert.AreEqual(0, g.Sk, "Tàng Kiếm xóa");
            // Đại lao không tích
            g.Dungeon = null; Tick(g, 0.05); Set(g, 3); g.C.Pk = new PkState { Mode = "luyen", Jail = 100 };
            Tick(g, 360); Kill(g, true); Assert.AreEqual(3, g.Sk, "đại lao không tích");
        }

        [Test]
        public void OfflineVaSaveCu()
        {
            var g = NewGame(); Set(g, 10);
            Assert.AreEqual(0, g.SkOffline(359)); Assert.AreEqual(10, g.Sk);
            Assert.AreEqual(4, g.SkOffline(360 * 4 + 10)); Assert.AreEqual(6, g.Sk, "−1 mỗi 360 giây");
            g.SkOffline(1e6); Assert.AreEqual(0, g.Sk);
            // Save đã học trấn phái trước khi có sát khí: nhận 10 điểm; đã có khóa thì giữ số cũ
            var c = g.C; c.Mats.Delete(SatKhi.K_SK); var g2 = new Game(c, 4); Assert.AreEqual(10, g2.Sk);
            Set(g2, 3); var g3 = new Game(c, 5); Assert.AreEqual(3, g3.Sk);
        }

        [Test]
        public void HocCap1NhanQuaSuPhu()
        {
            var g = NewGame(); var c = g.C; c.Skills["jx32"] = 0; c.Mats.Delete(SatKhi.K_SK); c.Xp = 1e15; c.Money = 1e15;
            Assert.IsNull(g.LearnWhy("jx32")); Assert.IsTrue(g.Learn("jx32"));
            Assert.AreEqual(1, c.Skills["jx32"]); Assert.AreEqual(10, g.Sk, "học cấp 1: sư phụ cho 10 điểm");
        }

        [Test]
        public void LuyenCap6Den10()
        {
            var g = NewGame(); var c = g.C; c.Skills["jx32"] = 5; g.Refresh();
            Assert.AreEqual("luyen", g.LearnWhy("jx32"), "cấp 6 tới 10 không học ở sư phụ");
            Assert.IsTrue(g.SkPracticing("jx32"));
            c.Mats[SatKhi.K_PRACTICE + "jx32"] = 98; Set(g, 10);
            Assert.AreEqual("ok", Cast(g)); Assert.AreEqual(99, g.SkPractice("jx32"), "mỗi lần tung +1"); Assert.AreEqual(5, c.Skills["jx32"]);
            Set(g, 10); Assert.AreEqual("ok", Cast(g)); Assert.AreEqual(6, c.Skills["jx32"], "đủ 100 điểm lên cấp 6"); Assert.AreEqual(0, g.SkPractice("jx32"));
            // Đủ điểm mà chưa đủ cấp nhân vật (cấp 7 cần cấp 89): chờ, lên cấp nhân vật thì chiêu lên
            c.Lvl = 88; c.Mats[SatKhi.K_PRACTICE + "jx32"] = 99; Set(g, 10); Cast(g);
            Assert.AreEqual(6, c.Skills["jx32"]); Assert.AreEqual(100, g.SkPractice("jx32"));
            c.Lvl = 89; typeof(Game).GetMethod("SkPracticeCheck", NP).Invoke(g, null);
            Assert.AreEqual(7, c.Skills["jx32"]);
            // Cấp 10 trở đi không luyện nữa (sách trấn phái lo cấp 11 tới 20)
            c.Skills["jx32"] = 10; Assert.IsFalse(g.SkPracticing("jx32")); Assert.AreEqual("tran", g.LearnWhy("jx32"));
            // Thử võ công không tốn, không luyện
        }

        [Test]
        public void DauHonNghichLan()
        {
            var g = NewGame(); var c = g.C;
            Assert.IsTrue(Shops.Usable(SatKhi.DAU_HON)); Assert.AreEqual("jx2goods:318", ItemLooks.Goods(SatKhi.DAU_HON).Art); Assert.AreEqual("jx2goods:319", ItemLooks.Goods(SatKhi.NGHICH_LAN).Art);
            c.Mats[Shops.MatKey(SatKhi.DAU_HON, false)] = 2; c.Mats[Shops.MatKey(SatKhi.NGHICH_LAN, true)] = 1;
            Set(g, 10); Assert.AreEqual(SatKhi.SAY_FULL, g.UseGoodsWhy(SatKhi.DAU_HON), "đủ 10 thì không dùng được");
            Set(g, 3); Assert.IsNull(g.UseGoodsWhy(SatKhi.DAU_HON)); Assert.IsTrue(g.UseGoods(SatKhi.DAU_HON));
            Assert.AreEqual(10, g.Sk, "Đấu hồn đặt bằng 10"); Assert.AreEqual(1, g.GoodsHave(SatKhi.DAU_HON, false));
            Set(g, 3); Assert.IsTrue(g.UseGoods(SatKhi.NGHICH_LAN)); Assert.AreEqual(4, g.Sk, "Nghịch Lân +1"); Assert.AreEqual(0, g.GoodsHave(SatKhi.NGHICH_LAN, true));
            g.Bf = new Game.BattleState(); Assert.IsNotNull(g.UseGoodsWhy(SatKhi.DAU_HON), "chiến trường không có sát khí"); g.Bf = null;
            g.Dungeon = new DungeonState { Id = DiaHuyenCung.ID }; Assert.IsNotNull(g.UseGoodsWhy(SatKhi.DAU_HON), "phó bản khóa tăng"); g.Dungeon = null;
            c.Skills["jx32"] = 0; Assert.IsNotNull(g.UseGoodsWhy(SatKhi.DAU_HON), "chưa học trấn phái");
            // Nguồn: Lương Sơn (3 dòng), Sự kiện tháng (bảng 1, 2), Ngự Các [Đ]
            Assert.AreEqual(3, LuongSonCardsGen.TABLES.Values.Sum(t => t.Count(x => x.Id == SatKhi.DAU_HON)));
            Assert.IsTrue(SuKienThang.AWARD1.Any(a => a.Id == SatKhi.DAU_HON) && SuKienThang.AWARD2.Any(a => a.Id == SatKhi.DAU_HON));
            Assert.IsFalse(SuKienThang.DROP1.Any(d => d.Name == "Đấu Hồn") || SuKienThang.DROP2.Any(d => d.Name == "Đấu Hồn"));
            Assert.Contains(SatKhi.DAU_HON, Shops.NGU_CAC_GOODS); Assert.AreEqual(15, Shops.LsTOf(SatKhi.DAU_HON), "chủ dự án chốt 27/12/2026: 15 linh thạch một viên");
        }

        [Test]
        public void DoiThuMay()
        {
            var sd = Skills.At(Skills.SKILL["jx32"], 16);
            var ok = typeof(Game).GetMethod("PkQiOk", NS);
            var k = new PkMind(); Assert.AreEqual(SatKhi.FOE_START, k.Sk, "bot giang hồ PK hiện thân với 10 ô");
            Assert.IsTrue((bool)ok.Invoke(null, new object[] { k, sd }));
            k.Sk = 9; Assert.IsFalse((bool)ok.Invoke(null, new object[] { k, sd }), "thiếu ô thì không tung");
            Assert.IsFalse((bool)ok.Invoke(null, new object[] { null, sd }));
            // Boss NPC: không có sát khí, giữ giãn cách 60 giây
            var n = (SkillDef)typeof(Game).GetMethod("NpcSk", NS).Invoke(null, new object[] { sd });
            Assert.IsNull(n.Sk); Assert.GreaterOrEqual(n.Cd, SatKhi.NPC_CD); Assert.AreEqual(10, sd.Sk, "bản gốc không đổi");
            Assert.IsFalse(Game.BsmKit(BossSuMon.BOSSES[0]).Exists(x => x.Sk > 0));
        }

        [Test]
        public void LuatAuto()
        {
            var g = NewGame(); var b = new LacKiem.Bot.Bot(g); var sd = Skills.At(Skills.SKILL["jx32"], 20); var ok = typeof(LacKiem.Bot.Bot).GetMethod("SkOk", NP);
            bool Ok(int n, bool big) => (bool)ok.Invoke(b, new object[] { sd, n, big });
            Set(g, 9); g.Player.Hp = g.Player.St.HpMax;
            Assert.IsTrue(Ok(1, true), "boss, tinh anh"); Assert.IsTrue(Ok(3, false), "đông từ 3 quái"); Assert.IsFalse(Ok(2, false), "quái thường lẻ tẻ giữ ô");
            Set(g, 10); Assert.IsTrue(Ok(1, false), "đủ 10 sắp tràn");
            Set(g, 9); g.Player.Hp = g.Player.St.HpMax * 0.4; Assert.IsTrue(Ok(1, false), "Dịch Cân Kinh là chiêu phòng thân khi máu dưới 50%");
            Assert.IsFalse(g.C.Bot.DauHon, "Dùng Đấu hồn khi đánh boss mặc định tắt");
        }
    }
}
