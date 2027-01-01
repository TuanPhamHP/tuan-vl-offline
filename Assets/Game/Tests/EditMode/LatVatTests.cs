// Lặt vặt nhóm B (Data/LatVat.cs, Sim/Game.LatVat.cs; docs/thiet-ke/mon-pho-ban.md mục 2): Ngũ Hoa, Thất Hoa Tụ Nguyên Tán, ba bánh ít, Quân Công
// Chương, Mảnh Thú Cưỡi, Thiên Lý Truyền Âm Phù Chỉ, Linh Thạch Nguyên Thạch, Bảo Rương Thiên Âm Tinh Lực của Địa Huyền Cung
using System;
using System.Linq;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Save;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class LatVatTests
    {
        const double DT = 0.05;
        static Game Hero()
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 3);
            Assert.IsTrue(g.TestBoost("vodang")); c.Lvl = 80; g.Refresh(); return g;
        }
        static void Give(Game g, string id, double n = 1, bool locked = true) => g.C.Mats[Shops.MatKey(id, locked)] = n;
        static double Have(Game g, string id) => g.GoodsHave(id, true) + g.GoodsHave(id, false);
        static double Pot(Game g, string k) => Chars.CalcStats(g.C).Pot[Array.IndexOf(Attrs.ATTR_IDS, k)];
        static void Run(Game g, double sec) { for (double t = 0; t < sec; t += DT) { g.Tick(DT); g.Events.Clear(); } }

        [Test]
        public void DuLieu()
        {
            // 15 thuốc, 3 bánh, 4 Quân Công, mảnh, phù, 7 Nguyên Thạch; tranh ở khối ô cố định 334 tới 358; 3 món ăn cấp 6 ở ô 575 tới 577
            Assert.AreEqual(15 + 3 + 4 + 1 + 1 + 7 + 3, LatVat.LOOKS.Count);
            foreach (var kv in LatVat.LOOKS)
            {
                Assert.AreSame(kv.Value, ItemLooks.Goods(kv.Key), kv.Key);
                int cell = Jx2Goods.Cell(kv.Value.Art);
                Assert.IsTrue(LatVat.FoodOf(kv.Key) >= 0 ? cell == LatVat.FOOD_CELL + LatVat.FoodOf(kv.Key) : cell >= LatVat.CELL && cell <= LatVat.CELL + 24, kv.Key + ": ô " + cell);
                StringAssert.EndsWith(".", kv.Value.Desc, kv.Key);
                Assert.IsNotNull(Shops.UseLine(kv.Key, false), kv.Key);
            }
            Assert.AreEqual(15, LatVat.TNT_LIVE.Length);
            for (int i = 0; i < 15; i++) { Assert.AreEqual(i < 5 ? 1 : 2, LatVat.TNT_LIVE[i].Length); Assert.IsTrue(LatVat.TNT_LIVE[i].All(f => f.V == 50 && LatVat.POT.Contains(f.K))); }
            Assert.AreEqual("Thất Hoa Tụ Nguyên Tán (thân căn)", ItemLooks.Goods(LatVat.TNT[12]).Name);
            CollectionAssert.AreEquivalent(new[] { "phanxa", "thechat" }, LatVat.TNT_LIVE[12].Select(f => f.K).ToArray(), "273 thân căn: thân pháp và gân cốt");
            // Mọi dòng bảng thưởng ghi mã của các món này đều có Id món
            var codes = Enumerable.Range(261, 15).Select(p => (1, 0, p)).Concat(new[] { 1123, 1124, 1125, 9999, 9998, 9977, 30642, 31386, 3508 }.Select(p => (2, 1, p)))
                .Concat(Enumerable.Range(30413, 7).Select(p => (2, 1, p))).ToList();
            foreach (var t in new[] { LuongSonCardsGen.TABLES, DiaHuyenCungCardsGen.TABLES, ThaiNhatThapCardsGen.TABLES })
                foreach (var c in t.Values.SelectMany(x => x))
                    if (codes.Contains((c.G, c.D, c.P))) { Assert.IsNotNull(c.Id, c.Name); Assert.IsTrue(LatVat.IsGoods(c.Id), c.Id); }
            Assert.IsTrue(VanKiemTrungCards.FREE.Concat(VanKiemTrungCards.PAID).Where(c => c.P == 3508).All(c => c.Id == LatVat.PHU));
            // Sự kiện tháng, Túi Quà: các dòng game bỏ trước đây nay là món thật
            Assert.IsFalse(SuKienThang.DROP1.Any(d => d.Name.StartsWith("Quân Công")) || SuKienThang.DROP2.Any(d => d.Name.StartsWith("Quân Công") || d.Name.StartsWith("Bánh ít") || d.Name.StartsWith("Thất Hoa")));
            Assert.AreEqual(4, SuKienThang.AWARD2.Count(a => LatVat.TntOf(a.Id) >= 5));
            Assert.IsTrue(SuKienThang.AWARD2.Any(a => a.Id == LatVat.BANH_NGAI && a.Jx2 == "2/1/1123"));
            // Mốc 5.000 (3 Quân Công Vinh Dự) thêm ngày 31/12/2026
            CollectionAssert.AreEqual(new double[] { 10, 50, 300, 600, 5000 }, SuKienThang.MILESTONES.Where(m => LatVat.QcOf(m.A.Id) > 0).Select(m => m.At).ToArray());
            Assert.IsTrue(SuKienThang.MILESTONES.Select(m => m.At).SequenceEqual(SuKienThang.MILESTONES.Select(m => m.At).OrderBy(x => x)));
            Assert.IsTrue(TuiQua.ITEMS.Any(x => x.Id == LatVat.MANH_NGUA) && !TuiQua.DROPPED.Any(d => d.Name == "Mảnh Thú Cưỡi"));
            Assert.AreEqual(TuiQua.ITEM_TOTAL, TuiQua.ITEMS.Sum(x => x.W) + TuiQua.DROPPED.Sum(d => d.W), 1e-9);
            // Ngự Các: 10, 40, 200 xu là 20, 80, 400 linh thạch, mục Quân Cơ; chợ ủy thác không bày
            Assert.AreEqual(20, Shops.LsTOf(LatVat.QC_CHUONG)); Assert.AreEqual(80, Shops.LsTOf(LatVat.QC_DAI)); Assert.AreEqual(400, Shops.LsTOf(LatVat.QC_HH));
            Assert.AreEqual(0, Shops.LsTOf(LatVat.QC_VD)); Assert.AreEqual("Quân Cơ", Shops.NguCacTab(LatVat.QC_HH));
            Assert.IsFalse(Game.OffGoodsIds().Any(LatVat.IsGoods));
        }

        [Test]
        public void NguHoaThatHoaNhom196()
        {
            var g = Hero(); var c = g.C;
            double co0 = Pot(g, "coluc"), gc0 = Pot(g, "thechat");
            Give(g, LatVat.TNT[0], 2); Assert.IsNull(g.UseGoodsWhy(LatVat.TNT[0])); Assert.IsTrue(g.UseGoods(LatVat.TNT[0]));
            Assert.AreEqual(co0 + 50, Pot(g, "coluc"), 1e-9); Assert.AreEqual(1, Have(g, LatVat.TNT[0]), 1e-9);
            Assert.AreEqual(co0 + 50, g.Player.St.Pot[Array.IndexOf(Attrs.ATTR_IDS, "coluc")], 1e-9, "Refresh đưa chỉ số vào người chơi");
            // Hồi dùng 2 giây
            Assert.IsNotNull(g.UseGoodsWhy(LatVat.TNT[0])); Run(g, 2.1); Assert.IsNull(g.UseGoodsWhy(LatVat.TNT[0]));
            // Trạng thái hiển thị trên HUD còn khoảng 598 giây
            var b = g.Player.Buffs.Single(x => x.Id.StartsWith(LatVat.BUFF_PREFIX));
            Assert.AreEqual(LatVat.BUFF_PREFIX + LatVat.TNT[0], b.Id); Assert.AreEqual(600 - 2.1, b.T.Value, 0.1);
            // Thất Hoa lực căn thay Ngũ Hoa sức mạnh (cùng nhóm 196): sức mạnh vẫn +50, gân cốt +50, tính lại 600 giây
            Give(g, LatVat.TNT[5]); Assert.IsTrue(g.UseGoods(LatVat.TNT[5]));
            Assert.AreEqual(co0 + 50, Pot(g, "coluc"), 1e-9); Assert.AreEqual(gc0 + 50, Pot(g, "thechat"), 1e-9);
            Run(g, 0.1); b = g.Player.Buffs.Single(x => x.Id.StartsWith(LatVat.BUFF_PREFIX));
            Assert.AreEqual(LatVat.BUFF_PREFIX + LatVat.TNT[5], b.Id); Assert.AreEqual(600, b.T.Value, 0.2);
            // Hết 600 giây thì mất, khóa c.Mats về 0, HUD bỏ trạng thái
            Run(g, 600);
            Assert.AreEqual(co0, Pot(g, "coluc"), 1e-9); Assert.AreEqual(0, c.Mats[LatVat.K_TNT_END]); Assert.AreEqual(0, c.Mats[LatVat.K_TNT]);
            Assert.IsFalse(g.Player.Buffs.Any(x => x.Id.StartsWith(LatVat.BUFF_PREFIX)));
            Assert.AreEqual(co0, g.Player.St.Pot[Array.IndexOf(Attrs.ATTR_IDS, "coluc")], 1e-9);
        }

        [Test]
        public void BanhItBatBaoChanGa()
        {
            var g = Hero(); var c = g.C;
            double[] p0 = LatVat.POT.Select(k => Pot(g, k)).ToArray(); double hp0 = Chars.CalcStats(c).HpMax;
            Give(g, LatVat.TNT[1]); Assert.IsTrue(g.UseGoods(LatVat.TNT[1]));
            Give(g, LatVat.BANH_BB); Assert.IsTrue(g.UseGoods(LatVat.BANH_BB));
            // Bát Bảo cộng dồn với Ngũ Hoa: nội công +110, bốn tiềm năng kia +60
            for (int i = 0; i < 5; i++) Assert.AreEqual(p0[i] + 60 + (i == 1 ? 50 : 0), Pot(g, LatVat.POT[i]), 1e-9, LatVat.POT[i]);
            Give(g, LatVat.BANH_GA); Assert.IsTrue(g.UseGoods(LatVat.BANH_GA));
            var st = Chars.CalcStats(c); Assert.Greater(st.HpMax, hp0 * 1.3 - 2, "chân gà: sinh lực tối đa +30%");
            Run(g, 0.1); Assert.AreEqual(3, g.Player.Buffs.Count(x => x.Id.StartsWith(LatVat.BUFF_PREFIX)));
            // Bát Bảo 3 phút, chân gà 10 phút
            Run(g, 181);
            for (int i = 0; i < 5; i++) Assert.AreEqual(p0[i] + (i == 1 ? 50 : 0), Pot(g, LatVat.POT[i]), 1e-9);
            Assert.AreEqual(2, g.Player.Buffs.Count(x => x.Id.StartsWith(LatVat.BUFF_PREFIX)));
            // Giữ qua đổi map và nạp lại save (giờ hết theo c.Clock)
            g.Enter(c.Map); Assert.AreEqual(p0[1] + 50, Pot(g, "noinang"), 1e-9);
            var c2 = SaveFile.Parse(SaveFile.Serialize(c), c.Epoch); var g2 = new Game(c2, 3);
            Assert.AreEqual(p0[1] + 50, Chars.CalcStats(c2).Pot[Array.IndexOf(Attrs.ATTR_IDS, "noinang")], 1e-9);
            Run(g2, 0.1); Assert.AreEqual(2, g2.Player.Buffs.Count(x => x.Id.StartsWith(LatVat.BUFF_PREFIX)), "nạp lại thì HUD dựng lại trạng thái");
            // Chết: trạng thái hiển thị bị xóa rồi dựng lại, hiệu lực vẫn còn [Đ]
            g2.Player.Buffs.Clear(); Run(g2, 0.1); Assert.AreEqual(2, g2.Player.Buffs.Count(x => x.Id.StartsWith(LatVat.BUFF_PREFIX)));
            // Lôi đài không dùng được hai món bánh
            g.Enter(Arena.MAP); Assert.IsTrue(g.InArena); Give(g, LatVat.BANH_BB); Give(g, LatVat.BANH_GA); Give(g, LatVat.TNT[2]);
            Assert.AreEqual(LatVat.ARENA_SAY, g.UseGoodsWhy(LatVat.BANH_BB)); Assert.AreEqual(LatVat.ARENA_SAY, g.UseGoodsWhy(LatVat.BANH_GA));
            Assert.IsNull(g.UseGoodsWhy(LatVat.TNT[2]), "Ngũ Hoa không bị chặn ở lôi đài (server chỉ chặn hai bánh)");

        }

        [Test]
        public void BanhItNgaiHuong()
        {
            var g = Hero(); var c = g.C; Give(g, LatVat.BANH_NGAI, 7);
            Assert.AreEqual(Math.Floor(100000.0 * 80 * 80 / 6400), LatVat.NgaiJx2(80));
            double want = WorldBoss.Xp(LatVat.NgaiJx2(c.Lvl), c.Lvl, c.Rebirth); Assert.Greater(want, 0);
            c.Xp = 0; Assert.IsTrue(g.UseGoods(LatVat.BANH_NGAI)); Assert.AreEqual(want, c.Xp, 1e-6);
            Assert.AreEqual(4, g.UseGoodsN(LatVat.BANH_NGAI, 10), "mỗi ngày tối đa 5 cái");
            StringAssert.Contains("5 cái", g.UseGoodsWhy(LatVat.BANH_NGAI)); Assert.AreEqual(2, Have(g, LatVat.BANH_NGAI), 1e-9);
            c.Epoch += 24 * 3600e3; Assert.IsNull(g.UseGoodsWhy(LatVat.BANH_NGAI)); Assert.AreEqual(0, g.NgaiToday());
        }

        [Test]
        public void QuanCongDoiVinhDu()
        {
            var g = Hero(); var c = g.C; c.Money = 0;
            Give(g, LatVat.QC_CHUONG); Give(g, LatVat.QC_DAI);
            StringAssert.Contains("Quân Công Huy Hoàng", g.UseGoodsWhy(LatVat.QC_CHUONG));
            Give(g, LatVat.QC_HH); StringAssert.Contains("100 vàng", g.UseGoodsWhy(LatVat.QC_DAI));
            c.Money = TrangBiBo.Money(100);
            Assert.IsTrue(g.UseGoods(LatVat.QC_HH));
            Assert.AreEqual(0, Have(g, LatVat.QC_CHUONG) + Have(g, LatVat.QC_DAI) + Have(g, LatVat.QC_HH), 1e-9);
            Assert.AreEqual(1, g.GoodsHave(LatVat.QC_VD, false), 1e-9, "Vinh Dự không khóa như AddItem server"); Assert.AreEqual(0, c.Money, 1e-6);
            Assert.IsNotNull(g.UseGoodsWhy(LatVat.QC_VD), "Vinh Dự chọn ở NPC báo danh, không dùng từ hành trang");
            // Chọn trước: phải có món
            Assert.IsNotNull(g.QcPickWhy(1)); Assert.IsFalse(g.QcChoose(1)); Assert.IsTrue(g.QcChoose(4)); Assert.AreEqual(4, g.QcPick);
        }

        /// <summary>Nhân vật cấp 45 phe Tống ở Biện Kinh, vào trận rồi tua tới hết giờ; mine/theirs: điểm công cộng hai phe</summary>
        static Game Battle(int qc, double mine, double theirs)
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); c.Lvl = 45; c.Sect = "vodang"; c.Branch = "daogia"; c.Side = Points.SIDE_TONG;
            c.Skills = new JsMap<double> { [Skills.Basic("vodang", "daogia").Id] = 1 };
            var g = new Game(c, 11); g.Enter(World.HubOf(ChienTruong.MAP)); g.Refresh();
            if (qc > 0) { Give(g, LatVat.QC[qc], 2); Assert.IsTrue(g.QcChoose(qc)); }
            Assert.IsTrue(g.EnterBattle());
            g.Bf.Phase = "fight"; g.Bf.T = ChienTruong.FIGHT; g.Bf.PubMine = mine; g.Bf.PubTheirs = theirs; g.Bf.Act = 100;
            c.Merit = 0; c.MeritSpend = 0; c.Xp = 0; c.Mats[VanSuc.HUAN_CHUONG] = 0; c.Mats[Shops.MatKey(VanSuc.HUAN_CHUONG, true)] = 0;
            g.Tick(DT); Assert.IsNull(g.Bf, "hết giờ phải kết thúc trận");
            return g;
        }

        /// <summary>Tổng kinh nghiệm nhân vật cấp 45 (c.Xp = 0 lúc vào Battle) đã nhận, cộng cả phần đã dùng để lên cấp</summary>
        static double XpGot(Game g) { double s = g.C.Xp; for (double l = 45; l < g.C.Lvl; l++) s += World.XpNeed(l, 0); return s; }
        /// <summary>Kinh nghiệm trận đầu trong ngày ở cấp 45: kinh nghiệm trận nhân Quân Công Chương cộng 5.000.000 JX2 quy đổi, không dưới XP_DAY_MIN</summary>
        static double XpDay(int qc, int r, double mine) =>
            Math.Max(ChienTruong.XP_DAY_MIN, Js.Round(ChienTruong.Award(r, 100, mine, ChienTruong.ALLY_N + 1, ChienTruong.FOE_N, 0, 1).Xp * World.XpNeed(45, 0) * LatVat.QC_XP[qc]) + WorldBoss.Xp(ChienTruong.XP_DAY_JX2, 45, 0));

        [Test]
        public void QuanCongHetTran()
        {
            // Thắng, không dùng: công trạng gốc, Huân chương 1 không khóa và KSG 2 × (1 + 1) = 4 khóa
            var g0 = Battle(0, 500, 100); var c0 = g0.C;
            Assert.Greater(c0.Merit, 0); Assert.Greater(XpGot(g0), 0);
            // Lần nhận đầu trong ngày thêm 5.000.000 kinh nghiệm JX2 quy theo cấp, không nhân Quân Công Chương (sign_up_npc.lua get_all_award)
            double bonus = WorldBoss.Xp(ChienTruong.XP_DAY_JX2, 45, 0); Assert.Greater(bonus, 0);
            Assert.AreEqual(1, c0.Mats[VanSuc.HUAN_CHUONG], 1e-9); Assert.AreEqual(4, g0.GoodsHave(VanSuc.HUAN_CHUONG, true), 1e-9);
            // Thắng, Quân Công Đại: công trạng ×5, kinh nghiệm ×2 (trận đầu trong ngày), điểm tích lũy không đổi, Huân chương 3 và KSG 2 × (5 + 1)
            var g2 = Battle(2, 500, 100); var c2 = g2.C;
            Assert.AreEqual(c0.Merit * 5, c2.Merit, 1e-6); Assert.AreEqual(c0.MeritSpend, c2.MeritSpend, 1e-6);
            Assert.AreEqual(XpDay(0, 1, 500), XpGot(g0), 2); Assert.AreEqual(XpDay(2, 1, 500), XpGot(g2), 2); Assert.AreEqual(3, c2.Mats[VanSuc.HUAN_CHUONG], 1e-9); Assert.AreEqual(12, g2.GoodsHave(VanSuc.HUAN_CHUONG, true), 1e-9);
            Assert.AreEqual(1, Have(g2, LatVat.QC_DAI), 1e-9, "trừ đúng một cái"); Assert.AreEqual(2, g2.QcPick, "còn món thì giữ lựa chọn");
            // Thua, Vinh Dự: công trạng ×14, Huân chương 4 và KSG 2 × 14; hết món thì về không dùng
            var gl = Battle(0, 100, 500); var g4 = Battle(4, 100, 500);
            Assert.AreEqual(gl.C.Merit * 14, g4.C.Merit, 1e-6); Assert.AreEqual(0, gl.C.Mats[VanSuc.HUAN_CHUONG], 1e-9); Assert.AreEqual(2, gl.GoodsHave(VanSuc.HUAN_CHUONG, true), 1e-9);
            Assert.AreEqual(4, g4.C.Mats[VanSuc.HUAN_CHUONG], 1e-9); Assert.AreEqual(28, g4.GoodsHave(VanSuc.HUAN_CHUONG, true), 1e-9);
            Assert.AreEqual(XpDay(0, -1, 100), XpGot(gl), 2); Assert.AreEqual(XpDay(4, -1, 100), XpGot(g4), 2);
        }

        [Test]
        public void ChienTruongKinhNghiemNgay()
        {
            // Trận đầu trong ngày: kinh nghiệm trận (thắng, tích cực 100, cân bằng 45/40, Binh sĩ) cộng 5.000.000 kinh nghiệm JX2 quy theo cấp
            var g = Battle(0, 500, 100); var c = g.C;
            var aw = ChienTruong.Award(1, 100, 500, ChienTruong.ALLY_N + 1, ChienTruong.FOE_N, 0, 1);
            // Chủ dự án 28/12/2026: cả phần không dưới 5.000.000; đủ lên cấp thì so tổng kinh nghiệm đã nhận
            double want = Math.Max(ChienTruong.XP_DAY_MIN, Js.Round(aw.Xp * World.XpNeed(45, 0)) + WorldBoss.Xp(ChienTruong.XP_DAY_JX2, 45, 0));
            Assert.AreEqual(want, XpGot(g), 1);
            // Chủ dự án 01/01/2027: trận thứ hai, thứ ba cùng ngày cũng nhận đủ kinh nghiệm như trận đầu (kể cả phần 5.000.000)
            for (int k = 2; k <= ChienTruong.FULL_TIMES; k++)
            {
                double xp1 = c.Xp, lv1 = c.Lvl; Assert.IsTrue(g.EnterBattle(), "trận thứ " + k);
                g.Bf.Phase = "fight"; g.Bf.T = ChienTruong.FIGHT; g.Bf.PubMine = 500; g.Bf.PubTheirs = 100; g.Bf.Act = 100;
                g.Tick(DT); Assert.IsNull(g.Bf);
                Assert.IsTrue(c.Lvl > lv1 || c.Xp > xp1, "trận thứ " + k + " vẫn có kinh nghiệm");
            }
        }

        [Test]
        public void ManhThuCuoi()
        {
            // 152 cặp 120% lên 140%, đủ hai con trong bảng ngựa, Tuần Lộc (không có dòng tốc chạy) bỏ
            Assert.AreEqual(152, Mounts.UPGRADE.Count); Assert.AreEqual(1000, Mounts.UPGRADE_COST);
            foreach (var kv in Mounts.UPGRADE) { Assert.AreEqual(1.2, Mounts.SpeedOf(Mounts.Get(kv.Key)), 1e-9, kv.Key); Assert.AreEqual(1.4, Mounts.SpeedOf(Mounts.Get(kv.Value)), 1e-9, kv.Value); }
            Assert.IsNull(Mounts.UPGRADE["ma101"]);
            var g = Hero(); var c = g.C; c.Mounts = new System.Collections.Generic.List<string> { "ma117" }; c.Mount = "ma117";
            Give(g, LatVat.MANH_NGUA, 999); StringAssert.Contains("1.000", g.MountUpgradeWhy("ma117"));
            Give(g, LatVat.MANH_NGUA, 500); Give(g, LatVat.MANH_NGUA, 500, false);
            // Con có hạn không nâng
            Assert.IsTrue(g.GainMountTimed("ma30001", 3600)); StringAssert.Contains("vĩnh viễn", g.MountUpgradeWhy("ma30001"));
            Assert.IsNull(g.UseGoodsWhy(LatVat.MANH_NGUA)); Assert.IsTrue(g.UseGoods(LatVat.MANH_NGUA));
            Assert.AreEqual("ma30204", c.Mount); Assert.IsTrue(c.Mounts.Contains("ma30204") && !c.Mounts.Contains("ma117"));
            Assert.AreEqual(0, Have(g, LatVat.MANH_NGUA), 1e-9);
            StringAssert.Contains("không nâng được", g.MountUpgradeWhy("ma30204"));
        }

        [Test]
        public void PhuChiVaNguyenThach()
        {
            var g = Hero(); Give(g, LatVat.PHU, 3);
            Assert.IsFalse(Shops.Usable(LatVat.PHU)); StringAssert.Contains("không tốn", g.UseGoodsWhy(LatVat.PHU));
            double m0 = g.C.Money; Assert.IsNull(g.SellGoodsWhy(LatVat.PHU, 3)); Assert.IsTrue(g.SellGoods(LatVat.PHU, 3));
            Assert.AreEqual(m0 + 150, g.C.Money, 1e-6);
            // Nguyên Thạch cộng 1 lượt đúng cấp vào Tụ Linh Đỉnh (vòng Bát Quái, BatQuaiTests kiểm kỹ)
            Give(g, LatVat.Nt(4)); Assert.IsTrue(Shops.Usable(LatVat.Nt(4))); Assert.IsNull(g.UseGoodsWhy(LatVat.Nt(4))); Assert.IsTrue(g.UseGoods(LatVat.Nt(4))); Assert.AreEqual(1, g.BqLuot(4));
            Assert.AreEqual("Linh Thạch Nguyên Thạch cấp 7", ItemLooks.Goods(LatVat.Nt(7)).Name);
        }

        [Test]
        public void RuongThienAmTinhLuc()
        {
            // Bảng box1.lua cộng Thất Hoa, Nguyên Thạch 1, 2, 3, 7 theo VNG; áo choàng ngẫu nhiên là nhóm con
            var t = DiaHuyenCungCardsGen.TABLES[DiaHuyenCung.JINGLI_TABLE];
            Assert.AreEqual(15, t.Count(x => LatVat.TntOf(x.Id) >= 0)); Assert.AreEqual(7, t.Count(x => LatVat.NtLv(x.Id) > 0));
            Assert.IsTrue(t.Any(x => x.Sub == "DHC_jingli_ao") && DiaHuyenCungCardsGen.TABLES["DHC_jingli_ao"].All(x => x.Kx != null));
            Assert.AreEqual(1000, t.Where(x => LatVat.TntOf(x.Id) >= 0 && LatVat.TntOf(x.Id) < 5).Sum(x => x.W), 1e-9, "Ngũ Hoa mỗi loại 200 như server");
            var qua = PhoBanQua.Of(DiaHuyenCung.ID, DiaHuyenCung.NORMAL);
            Assert.IsTrue(qua.Any(n => n.Title == "Rương Tinh Lực" && n.Items.Count > 0), "thẻ Hoạt động đọc bảng rương tinh lực");
        }
    }
}
