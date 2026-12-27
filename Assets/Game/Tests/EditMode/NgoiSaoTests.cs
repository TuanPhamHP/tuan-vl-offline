// Ngôi Sao May Mắn, Nữ Oa Bảo Hạp, Võ Lâm Bảo Hạp (Data/NgoiSao.cs, Sim/Game.NgoiSao.cs; docs/thiet-ke/ngoi-sao-bao-hap.md): số theo server, sao chỉ
// cháy trong bảy đại thành và mất phần còn lại khi rời thành, quà mốc 16 sao và 100 Nữ Oa, hộp online 3 phút tới 100 hộp mỗi ngày, hộp từ truy nã lớn
// và bánh sự kiện cuối tuần, đổi hộp ở Lễ quan, mở chìa theo trần tuần.
using System;
using System.Linq;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class NgoiSaoTests
    {
        bool jx2Was;
        [SetUp] public void Jx2() { jx2Was = World.JX2_ONLY; World.JX2_ONLY = true; }
        [TearDown] public void Restore() => World.JX2_ONLY = jx2Was;

        /// <summary>12 giờ GMT+7 của ngày y/mo/d</summary>
        static double Ms(int y, int mo, int d) => new DateTimeOffset(y, mo, d, 12, 0, 0, TimeSpan.FromHours(7)).ToUnixTimeMilliseconds();
        /// <summary>Nhân vật Võ Đang đạo gia cấp lvl, kỹ năng cấp 55 (jx145) đủ cấp 7, thứ Ba 15/12/2026</summary>
        static Game Hero(double lvl = 85, double epoch = 0)
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 3);
            Assert.IsTrue(g.TestBoost("vodang", "daogia")); c.Lvl = lvl; c.Skills["jx145"] = 7; c.Epoch = epoch > 0 ? epoch : Ms(2026, 12, 15); g.Refresh();
            return g;
        }
        static double Have(Game g, string id) => g.GoodsHave(id, true) + g.GoodsHave(id, false);
        static void Give(Game g, string id, double n) => g.C.Mats[Shops.MatKey(id, false)] = n;
        static double TotXp(LacKiem.Sim.Char c) { double s = c.Xp; for (int l = 1; l < c.Lvl; l++) s += World.XpNeed(l, c.Rebirth); return s; }
        static void At(Game g, string npcId)
        {
            var n = World.Npc(npcId); Assert.IsNotNull(n, npcId);
            g.Enter(n.Map, new Pt(n.X + 1, n.Y)); g.Player.X = g.Player.Px = n.X + 1; g.Player.Y = g.Player.Py = n.Y;
        }
        static void Run(Game g, double secs) { for (int i = 0; i < Math.Round(secs / 0.05); i++) { g.Tick(0.05); g.Events.Clear(); } }

        [Test]
        public void DuLieuTheoServer()
        {
            // tLuckyRewardExp: 16 mức, cả ngày 4 lần mỗi sao là 272 triệu kinh nghiệm JX2
            Assert.AreEqual(16, NgoiSao.SAO_XP.Length); Assert.AreEqual(272e6, NgoiSao.SAO_XP.Sum() * NgoiSao.SAO_TICKS);
            Assert.AreEqual(16, NgoiSao.SAO_MAX); Assert.AreEqual(100, NgoiSao.NU_OA_MAX); Assert.AreEqual(100, NgoiSao.ON_MAX); Assert.AreEqual(180, NgoiSao.ON_SEC);
            // Đổi hộp: 10, 100, 999 hộp; vàng 11, 123, 1.200; xu 3, 30, 349 (volambaohap/head.lua)
            var ex = NgoiSao.EXCHANGES;
            Assert.AreEqual(new[] { 10.0, 100, 999, 999, 10, 100, 999, 999, 399, 99, 449 }, ex.Select(e => e.Boxes).ToArray());
            Assert.AreEqual(new[] { 11.0, 123, 1200, 869 }, ex.Take(4).Select(e => e.Vang).ToArray());
            Assert.AreEqual(new[] { 3.0, 30, 349, 249, 99, 24, 249 }, ex.Skip(4).Select(e => e.Xu).ToArray());
            Assert.AreEqual(KinhMach.TU_LINH_TIEN, ex[ex.Length - 1].Out, "Tụ Linh Tiên Đơn 449 hộp, 249 xu (vlbh_exchange_TLTDon_xu)");
            Assert.AreEqual(new[] { 1e6, 10e6, 120e6 }, NgoiSao.KEYS.Select(k => k.Xp).ToArray()); Assert.AreEqual(new[] { 0.0, 200, 3500 }, NgoiSao.KEYS.Select(k => k.Merit).ToArray());
            // Thẻ món, ô atlas 440 tới 445, Ngự Các 50 xu và 2 xu (1 xu = 2 linh thạch)
            int cell = NgoiSao.CELL;
            foreach (var kv in NgoiSao.LOOKS) { Assert.AreSame(kv.Value, ItemLooks.Goods(kv.Key), kv.Key); Assert.That(Jx2Goods.Cell(kv.Value.Art), Is.InRange(440, 459), kv.Key); }
            Assert.AreEqual(cell, Jx2Goods.Cell(NgoiSao.LOOKS[NgoiSao.SAO].Art)); Assert.AreEqual(cell + 5, Jx2Goods.Cell(NgoiSao.LOOKS[NgoiSao.KEY_VANG].Art));
            Assert.AreEqual(100, Shops.LsTOf(NgoiSao.SAO)); Assert.AreEqual(4, Shops.LsTOf(NgoiSao.NU_OA));
            CollectionAssert.Contains(Shops.NGU_CAC_GOODS, NgoiSao.SAO); CollectionAssert.Contains(Shops.NGU_CAC_GOODS, NgoiSao.NU_OA);
            Assert.IsTrue(Shops.Usable(NgoiSao.SAO) && Shops.Usable(NgoiSao.NU_OA) && Shops.Usable(NgoiSao.KEY_VANG)); Assert.IsFalse(Shops.Usable(NgoiSao.HOP));
            // Lễ quan ở Tuyền Châu giữ vai đổi Bảo Hạp; bảy đại thành
            var npc = World.Npc(NgoiSao.NPC); Assert.AreEqual(NgoiSao.ROLE, npc.Role); Assert.AreEqual("jx100", npc.Map);
            Assert.AreEqual(7, Jx2Maps.TOWNS.Length); foreach (var t in Jx2Maps.TOWNS) Assert.IsTrue(NgoiSao.IsCity(t.Id), t.Id);
        }

        [Test]
        public void SaoChayTrongThanhRoiThanhLaTat()
        {
            var g = Hero(); var c = g.C; Give(g, NgoiSao.SAO, 3);
            var field = World.WildOf("jx100").First();
            g.Enter(field.Id); Assert.AreEqual("Ngôi Sao May Mắn chỉ có thể sử dụng ở 7 đại thành thị!", g.UseGoodsWhy(NgoiSao.SAO));
            At(g, NgoiSao.NPC); Assert.IsNull(g.UseGoodsWhy(NgoiSao.SAO));
            double x0 = TotXp(c), tick = g.NsSaoTickXp(1); Assert.That(tick, Is.GreaterThan(0));
            Assert.IsTrue(g.UseGoods(NgoiSao.SAO)); Assert.AreEqual(1, g.NsSaoToday()); Assert.IsTrue(g.NsSaoRunning); Assert.AreEqual(2, Have(g, NgoiSao.SAO));
            Assert.AreEqual("Bạn đang sử dụng 1 Ngôi Sao May Mắn khác rồi!", g.UseGoodsWhy(NgoiSao.SAO));
            Run(g, 14.9); Assert.AreEqual(x0, TotXp(c), 1e-6, "chưa đủ 15 giây");
            Run(g, 0.2); Assert.AreEqual(x0 + tick, TotXp(c), 1e-6, "giây 15");
            Run(g, 46); Assert.AreEqual(x0 + 4 * tick, TotXp(c), 1e-6, "đủ bốn lần"); Assert.IsFalse(g.NsSaoRunning);
            // Sao thứ hai: nhận một lần rồi rời thành thì tắt, mất ba lần còn lại
            double x1 = TotXp(c); Assert.IsTrue(g.UseGoods(NgoiSao.SAO)); Run(g, 16);
            g.Enter(field.Id); Run(g, 0.1); Assert.IsFalse(g.NsSaoRunning); Run(g, 60);
            Assert.AreEqual(x1 + g.NsSaoTickXp(2), TotXp(c), 1e-6);
        }

        [Test]
        public void SaoThu16CoQuaMoc()
        {
            var g = Hero(); var c = g.C; At(g, NgoiSao.NPC); Give(g, NgoiSao.SAO, 2);
            c.Mats[NgoiSao.K_SAO_DAY] = Economy.DayOf(c.Epoch); c.Mats[NgoiSao.K_SAO_N] = 15;
            double m0 = c.Money, off0 = c.Mats[Economy.OFFLINE_S], tl0 = c.Mats[KinhMach.K_TU_LINH_S], tq0 = Have(g, TuiQua.ID), skt0 = Have(g, SuKienThang.HOP);
            Assert.IsTrue(g.UseGoods(NgoiSao.SAO)); Assert.AreEqual(16, g.NsSaoToday());
            Assert.AreEqual(m0 + TrangBiBo.Money(6), c.Money, "6 vàng"); Assert.AreEqual(off0 + 3600, c.Mats[Economy.OFFLINE_S], "60 phút Bạch Câu Hoàn");
            Assert.AreEqual(tl0 + 3600, c.Mats[KinhMach.K_TU_LINH_S], "60 phút Tụ Linh");
            Assert.AreEqual(tq0 + 10, Have(g, TuiQua.ID), "mốc 16 của ksg_system: 10 Túi Quà Võ Lâm");
            Assert.AreEqual(skt0 + 50 * SuKienThang.BOX_MUL, Have(g, SuKienThang.HOP), "50 Hộp Quà Sự Kiện nhân BOX_MUL");
            Run(g, 61); Assert.AreEqual("Mỗi ngày chỉ có thể sử dụng 16 Ngôi Sao May Mắn.", g.UseGoodsWhy(NgoiSao.SAO));
            // Sang ngày thì dùng lại được
            c.Epoch += 86400e3; Assert.IsNull(g.UseGoodsWhy(NgoiSao.SAO));
        }

        [Test]
        public void NuOaTramHopMoiNgay()
        {
            var g = Hero(72); Give(g, NgoiSao.NU_OA, 150);
            Assert.AreEqual("Đẳng cấp 73 trở lên mới sử dụng được vật phẩm này.", g.UseGoodsWhy(NgoiSao.NU_OA));
            g = Hero(); var c = g.C; Give(g, NgoiSao.NU_OA, 150);
            double x0 = TotXp(c), m0 = c.Money, merit0 = c.Merit, xp1 = g.NsXp(NgoiSao.NU_OA_XP);
            Assert.AreEqual(100, g.UseGoodsN(NgoiSao.NU_OA, 150)); Assert.AreEqual(50, Have(g, NgoiSao.NU_OA)); Assert.AreEqual(100, g.NsNuOaToday());
            Assert.That(TotXp(c) - x0, Is.GreaterThan(90 * xp1), "mỗi hộp 1 triệu kinh nghiệm JX2 quy đổi");
            Assert.AreEqual(merit0 + 200, c.Merit, "mỗi hộp 2 công trạng");
            Assert.AreEqual(m0 + TrangBiBo.Money(30), c.Money, "hộp thứ 100: 30 vàng");
            foreach (var (id, n) in NgoiSao.NU_OA_100) Assert.AreEqual(n, Have(g, id), id);
            Assert.AreEqual("Bạn đã sử dụng tối đa số Nữ Oa Bảo Hạp trong ngày, không thể sử dụng thêm!", g.UseGoodsWhy(NgoiSao.NU_OA));
        }

        [Test]
        public void HopOnlineBaPhutToiDaTramHop()
        {
            var g = Hero(79); g.AddOnline(600); Assert.AreEqual(0, Have(g, NgoiSao.HOP), "cấp 79 chưa nhận khi online (Rec_VLBH cấp 80)");
            g = Hero(); g.C.Skills["jx145"] = 6; g.AddOnline(600); Assert.AreEqual(0, Have(g, NgoiSao.HOP), "kỹ năng 55 chưa đủ cấp");
            g = Hero();
            g.AddOnline(179); Assert.AreEqual(0, Have(g, NgoiSao.HOP));
            g.AddOnline(1); Assert.AreEqual(1, Have(g, NgoiSao.HOP)); Assert.AreEqual(1, g.BhOnToday());
            for (int i = 0; i < 400; i++) g.AddOnline(90);
            Assert.AreEqual(100, Have(g, NgoiSao.HOP)); Assert.AreEqual(100, g.BhOnToday());
            g.C.Epoch += 86400e3; g.AddOnline(180); Assert.AreEqual(101, Have(g, NgoiSao.HOP), "sang ngày đếm lại");
        }

        [Test]
        public void HopTuTruyNaVaBanhCuoiTuan()
        {
            // Lệnh truy nã lớn đầu tiên trong ngày (lần thứ 5): 100 hộp, mỗi ngày một lần
            var g = Hero(); var c = g.C;
            var bn = World.NpcOfRole("jx100", "bounty"); g.Enter("jx100"); g.Player.X = bn.X; g.Player.Y = bn.Y + 1;
            for (int a = 1; a <= 10; a++)
            {
                Assert.IsTrue(g.AcceptBounty(), "nhận lần " + a); c.Bounty.N = c.Bounty.Need; g.Player.X = bn.X; g.Player.Y = bn.Y + 1;
                Assert.IsTrue(g.TurnInBounty(), "trả lần " + a);
                Assert.AreEqual(a >= 5 ? 100 : 0, Have(g, NgoiSao.HOP), "sau lần " + a);
            }
            // Bánh sự kiện ngày thứ Năm: lần thứ 2, 4… được 1 hộp, tối đa 60 lần một ngày; thứ Ba không có
            foreach (var (day, want) in new[] { (15, 0.0), (17, 30.0) })
            {
                g = Hero(85, Ms(2026, 12, day)); g.SktExpire(); var mo = g.SktNow; Give(g, mo.Cake(1), 80);
                Assert.That(g.SktUse(0, 70), Is.Not.Null); Assert.AreEqual(want, Have(g, NgoiSao.HOP), "ngày " + day);
            }
        }

        [Test]
        public void DoiHopVaMoChiaTheoTranTuan()
        {
            var g = Hero(); var c = g.C; Give(g, NgoiSao.HOP, 25); Give(g, TrangBiBoCt.XU, 10); c.Money = TrangBiBo.Money(100);
            Assert.AreEqual("Phải đứng gần Lễ quan ở Tuyền Châu.", g.BhExWhy(0, 1));
            At(g, NgoiSao.NPC);
            Assert.AreEqual(2, g.BhExCan(0)); Assert.IsTrue(g.BhEx(0, 2));
            Assert.AreEqual(5, Have(g, NgoiSao.HOP)); Assert.AreEqual(2, Have(g, NgoiSao.KEY_DONG)); Assert.AreEqual(TrangBiBo.Money(78), c.Money, 1e-6);
            Assert.IsNotNull(g.BhExWhy(4, 1), "5 hộp chưa đủ đổi bằng xu");
            Give(g, NgoiSao.HOP, 10); Assert.IsTrue(g.BhEx(4, 1)); Assert.AreEqual(7, Have(g, TrangBiBoCt.XU)); Assert.AreEqual(3, Have(g, NgoiSao.KEY_DONG));
            c.Skills["jx145"] = 6; Assert.IsNotNull(g.BhExWhy(0, 1), "đổi hộp cần kỹ năng 55 đủ cấp"); c.Skills["jx145"] = 7;
            // Mở chìa: kinh nghiệm JX2 quy đổi, quân công chỉ khi đã vào phe; trần tuần 1,8 tỷ
            double x0 = TotXp(c); Assert.AreEqual(3, g.UseGoodsN(NgoiSao.KEY_DONG, 3));
            Assert.AreEqual(x0 + 3 * g.NsXp(1e6), TotXp(c), 1); Assert.AreEqual(3e6, g.BhWeekXp());
            c.Side = Points.SIDE_TONG; Give(g, NgoiSao.KEY_VANG, 1); double merit0 = c.Merit;
            Assert.AreEqual(1, g.BhOpen(2, 1)); Assert.AreEqual(merit0 + 3500, c.Merit); Assert.AreEqual(3500, g.BhWeekMerit());
            c.Mats[NgoiSao.K_WEEK_XP] = NgoiSao.WEEK_XP - 5e5; Give(g, NgoiSao.KEY_BAC, 2); double x1 = TotXp(c);
            Assert.AreEqual(1, g.BhOpen(1, 2), "chìa thứ hai chạm trần tuần"); Assert.AreEqual(x1 + g.NsXp(5e5), TotXp(c), 1);
            Assert.AreEqual("Đã nhận được tối đa mức điểm kinh nghiệm trong tuần, không thể nhận thêm nữa!", g.BhOpenWhy(1));
            // Sang tuần (thứ Hai) thì trần về 0
            c.Epoch = Ms(2026, 12, 21); Assert.AreEqual(0, g.BhWeekXp()); Assert.IsNull(g.BhOpenWhy(1));
            Give(g, NgoiSao.HOP, 1); Assert.AreEqual("Mang tới Lễ quan ở Tuyền Châu để đổi chìa khóa, Quân Công.", g.UseGoodsWhy(NgoiSao.HOP));
        }
    }
}
