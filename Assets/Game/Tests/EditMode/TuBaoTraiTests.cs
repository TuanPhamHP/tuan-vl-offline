// Tụ Bảo Trai (Data/TuBaoTrai.cs, Sim/Game.TuBaoTrai.cs; docs/thiet-ke/tu-bao-trai.md): bảng 28 dòng server cộng hai vật phẩm danh vọng, quay bằng
// Huyền Thạch và Thiên Kiêu Lệnh, danh vọng mỗi lượt, mốc tích lũy, đặt lại khi nhận mốc 10.000 và khi sang tháng, nguồn Huyền Thạch
using System;
using System.Linq;
using LacKiem.Bot;
using Char = LacKiem.Sim.Char;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Save;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class TuBaoTraiTests
    {
        bool jx2Was;
        [SetUp] public void Jx2() { jx2Was = World.JX2_ONLY; World.JX2_ONLY = true; }
        [TearDown] public void Restore() { World.JX2_ONLY = jx2Was; TuBaoTrai.BY_PERIOD.Clear(); }

        const double DT = 0.05;
        static Game NewGame()
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot());
            var g = new Game(c, 1); Assert.IsTrue(g.TestBoost("vodang")); c.Lvl = 90; g.Refresh(); return g;
        }
        static void Stand(Game g, string id)
        {
            var n = World.Npc(id); Assert.IsNotNull(n, id);
            if (g.Map.Def.Id != n.Map) g.Enter(n.Map, new Pt(n.X, n.Y));
            g.Player.X = g.Player.Px = n.X; g.Player.Y = g.Player.Py = n.Y + 1; g.Player.Path.Clear(); g.Events.Clear();
            Assert.IsTrue(g.NearNpc(id), "đứng cạnh " + id);
        }
        /// <summary>Ván đứng cạnh Chủ thương hội Tuyền Châu</summary>
        static Game AtShop() { var g = NewGame(); Stand(g, ThuongHoi.NPCS[0]); Assert.IsTrue(g.NearThuongHoi()); return g; }
        static string Lk(string id) => Shops.MatKey(id, true);
        static double Lock(Game g, string id) => g.GoodsHave(id, true);
        static double Free(Game g, string id) => g.GoodsHave(id, false);
        /// <summary>Lấp hành trang bằng món hàng chưa có (mỗi loại một ô) tới khi chỉ còn `left` ô trống</summary>
        static void Fill(Char c, int left)
        {
            foreach (var id in Shops.HELD)
            {
                if (Chars.BagFree(c) <= left) break;
                if (c.Mats[Shops.MatKey(id, false)] >= 1 || c.Mats[Shops.MatKey(id, true)] >= 1) continue;
                c.Mats[Shops.MatKey(id, false)] = 1;
            }
            Assert.AreEqual(left, Chars.BagFree(c));
        }

        [Test]
        public void DuLieu()
        {
            var t = TuBaoTrai.AWARDS;
            // 28 dòng server, hai dòng thêm là hai vật phẩm danh vọng Tụ Bảo Trai
            Assert.AreEqual(TuBaoTrai.SERVER_ROWS + 2, t.Length);
            var srv = t.Where(a => !a.Extra).ToArray(); Assert.AreEqual(28, srv.Length);
            Assert.AreEqual(100000, srv.Sum(a => a.FreeW), 1e-9, "tổng cột miễn phí của award.txt");
            Assert.AreEqual(100000, srv.Sum(a => a.PaidW), 1e-9, "tổng cột trả phí của award.txt");
            Assert.AreEqual(28, srv.Select(a => a.Jx2).Distinct().Count(), "mỗi dòng server một mã");
            // Vài dòng đối chiếu thẳng với award.txt
            var hn = t.First(a => a.Jx2 == "2/1/30912"); Assert.AreEqual(20, hn.N); Assert.AreEqual(56690, hn.FreeW); Assert.AreEqual(29570, hn.PaidW);
            Assert.IsTrue(hn.FreeBind && !hn.PaidBind, "freeBind 4 khóa, Bind 1 không khóa");
            var giay = t.First(a => a.Jx2 == "2/1/31397"); Assert.AreEqual(10, giay.N); Assert.AreEqual(5, giay.FreeLimit); Assert.AreEqual(70, giay.FreeTiming);
            Assert.AreEqual(15, giay.PaidLimit); Assert.AreEqual(18, giay.PaidTiming); Assert.IsFalse(giay.FreeBind, "mảnh Kim Xà ở cột miễn phí không khóa (freeBind 1)");
            Assert.AreEqual(350, t.First(a => a.Jx2 == "2/1/50020").PaidTiming);
            // Hai vật phẩm danh vọng: trọng số dương ở cả hai cột, Tín Vật (+100) hiếm hơn Hàng hóa bị mất (+10)
            var tv = t.Single(a => a.Extra && a.Id == DanhVong.TIN_VAT); var hh = t.Single(a => a.Extra && a.Id == DanhVong.HANG_HOA);
            Assert.IsTrue(tv.FreeW > 0 && tv.PaidW > 0 && hh.FreeW > 0 && hh.PaidW > 0);
            Assert.Less(tv.FreeW, hh.FreeW); Assert.Less(tv.PaidW, hh.PaidW);
            Assert.AreEqual(DanhVong.ITEM_BIG, DanhVong.ItemGain(tv.Id).Gain); Assert.AreEqual(DanhVong.ITEM_SMALL, DanhVong.ItemGain(hh.Id).Gain);
            // Mọi dòng có trọng số ở ít nhất một cột và trao được: món hàng có thẻ món, hay bình thuốc có bậc trong Economy.POTS
            foreach (var a in t)
            {
                Assert.IsTrue(a.FreeW > 0 || a.PaidW > 0, a.Name);
                Assert.IsTrue((a.Id != null) != (a.Pot != null), a.Name + ": trao món hàng hay bình thuốc");
                if (a.Id != null) Assert.IsNotNull(ItemLooks.Goods(a.Id), a.Name + " → " + a.Id);
                else foreach (var part in a.Pot.Split(',')) { var kv = part.Split(':'); Assert.IsNotNull(Economy.Pot(kv[0], int.Parse(kv[1])), a.Name + " → " + part); }
                Assert.IsTrue(a.W(false) >= 0 && a.W(true) >= 0);
            }
            // Mốc tích lũy theo g_tbTuBaoTrai_AccumulateAward
            CollectionAssert.AreEqual(new double[] { 100, 500, 1000, 2000, 3000, 5000, 8000, 10000 }, TuBaoTrai.MILESTONES.Select(m => m.At).ToArray());
            Assert.AreEqual(TuBaoTrai.MAX, TuBaoTrai.MILESTONES.Last().At);
            var ms = TuBaoTrai.MILESTONES;
            Assert.AreEqual(LatVat.QC_HH, ms[0].Id); Assert.AreEqual(2, ms[0].N); Assert.AreEqual(4, ms[2].N);
            Assert.AreEqual(Gem.Pouch(5), ms[1].Id); Assert.AreEqual(Gem.Pouch(6), ms[3].Id); Assert.AreEqual(2, ms[4].N); Assert.AreEqual(Gem.Pouch(7), ms[5].Id);
            Assert.AreEqual(7, ms[6].Pearl); Assert.AreEqual(9, ms[7].Kx.Length);
            foreach (var m in ms)
            {
                if (m.Id != null) Assert.IsNotNull(ItemLooks.Goods(m.Id), m.Name);
                else if (m.Pearl > 0) Assert.IsNotNull(ItemLooks.Goods(ThuongHai.Unid(m.Pearl, false)), m.Name);
                else foreach (var k in m.Kx) Assert.IsNotNull(KimXa.Piece(k), m.Name + " " + k);
            }
            // Huyền Thạch: món hàng mới, tên và lời dẫn của other.txt, icon ô atlas riêng
            var ht = ItemLooks.Goods(TuBaoTrai.HUYEN_THACH); Assert.IsNotNull(ht); Assert.AreEqual("Huyền Thạch", ht.Name);
            Assert.AreEqual(TuBaoTrai.CELL, Jx2Goods.Cell(ht.Art)); CollectionAssert.Contains(Shops.HELD, TuBaoTrai.HUYEN_THACH);
            Assert.AreEqual("12/2026", TuBaoTrai.PeriodName(2026 * 12 + 12)); Assert.AreEqual("1/2027", TuBaoTrai.PeriodName(2027 * 12 + 1));
        }

        [Test]
        public void QuayHuyenThach()
        {
            var g = AtShop(); var c = g.C; var t = TuBaoTrai.AWARDS;
            StringAssert.Contains("Huyền Thạch", g.TbtSpinWhy(false), "chưa có Huyền Thạch");
            c.Mats[Lk(TuBaoTrai.HUYEN_THACH)] = 30;
            Assert.IsNull(g.TbtSpinWhy(false));
            for (int k = 0; k < 20; k++)
            {
                var before = t.Select(a => a.Id != null ? (Lock(g, a.Id), Free(g, a.Id)) : (0.0, 0.0)).ToArray();
                Assert.AreEqual(1, g.TbtSpin(false, 1));
                int row = g.TbtLastRows.Single(); var a = t[row];
                Assert.Greater(a.FreeW, 0, a.Name + ": chỉ ra dòng có trọng số cột miễn phí");
                if (a.Id != null)
                {
                    // Dòng khác có thể trùng món (Túi Đá Quý), so đúng món vừa ra theo khóa của cột miễn phí
                    if (a.FreeBind) Assert.AreEqual(before[row].Item1 + a.N, Lock(g, a.Id), 1e-9, a.Name + " ra bản khóa");
                    else Assert.AreEqual(before[row].Item2 + a.N, Free(g, a.Id), 1e-9, a.Name + " ra bản không khóa");
                }
            }
            Assert.AreEqual(10, g.HuyenThachHave(), "mỗi lượt tốn 1 Huyền Thạch");
            Assert.AreEqual(0, g.TbtCount(), "quay Huyền Thạch không tính lượt tích lũy");
            Assert.AreEqual(10, g.TbtSpin(false, TuBaoTrai.MULTI)); Assert.AreEqual(0, g.HuyenThachHave());
            Assert.AreEqual(0, g.TbtSpin(false, 1), "hết Huyền Thạch");
            // Đứng xa Chủ thương hội thì không quay được
            c.Mats[Lk(TuBaoTrai.HUYEN_THACH)] = 1; g.Player.X = g.Player.Px = g.Player.X + 30;
            Assert.AreEqual(TuBaoTrai.SAY_FAR, g.TbtSpinWhy(false));
        }

        [Test]
        public void QuayThienKieuLenh()
        {
            var g = AtShop(); var c = g.C; var t = TuBaoTrai.AWARDS;
            Assert.AreEqual(TuBaoTrai.SAY_TKL, g.TbtSpinWhy(true));
            c.Mats[Shops.LOCK + ThuongHai.TKL] = 2; c.Mats[ThuongHai.TKL] = 13;
            // Lượt đầu dùng lệnh khóa: món ra khóa dù cột trả phí không khóa
            var lk0 = t.Select(a => a.Id != null ? Lock(g, a.Id) : 0).ToArray();
            Assert.AreEqual(1, g.TbtSpin(true, 1));
            Assert.AreEqual(1, c.Mats[Shops.LOCK + ThuongHai.TKL]); Assert.AreEqual(13, c.Mats[ThuongHai.TKL], "1 lệnh một lượt, lệnh khóa trước");
            Assert.AreEqual(1, g.TbtCount(), "quay Thiên Kiêu Lệnh tính lượt");
            var a0 = t[g.TbtLastRows.Single()]; Assert.Greater(a0.PaidW, 0);
            if (a0.Id != null) Assert.AreEqual(lk0[g.TbtLastRows[0]] + a0.N, Lock(g, a0.Id), 1e-9, a0.Name + " khóa vì dùng lệnh khóa");
            Assert.AreEqual(1, g.TbtSpin(true, 1)); Assert.AreEqual(0, c.Mats[Shops.LOCK + ThuongHai.TKL]);
            // Hết lệnh khóa: lệnh thường, món theo cột trả phí (không khóa)
            for (int k = 0; k < 3; k++)
            {
                var fr = t.Select(a => a.Id != null ? Free(g, a.Id) : 0).ToArray();
                Assert.AreEqual(1, g.TbtSpin(true, 1)); var a = t[g.TbtLastRows.Single()];
                if (a.Id != null && !a.PaidBind) Assert.AreEqual(fr[g.TbtLastRows[0]] + a.N, Free(g, a.Id), 1e-9, a.Name + " không khóa");
            }
            Assert.AreEqual(10, c.Mats[ThuongHai.TKL]); Assert.AreEqual(5, g.TbtCount());
            // Quay 10 lượt: đủ 10 lệnh thì quay đủ, tốn 10 lệnh, cộng 10 lượt
            Assert.AreEqual(TuBaoTrai.MULTI, g.TbtSpin(true, TuBaoTrai.MULTI)); Assert.AreEqual(10, g.TbtLastRows.Count);
            Assert.AreEqual(0, c.Mats[ThuongHai.TKL]); Assert.AreEqual(15, g.TbtCount());
            StringAssert.Contains("15 lần", g.TbtLastText);
            // Còn 3 lệnh mà bấm 10 lượt thì quay 3
            c.Mats[ThuongHai.TKL] = 3; Assert.AreEqual(3, g.TbtSpin(true, TuBaoTrai.MULTI)); Assert.AreEqual(18, g.TbtCount());
        }

        [Test]
        public void DanhVongMoiLuot()
        {
            var g = AtShop(); var c = g.C; int f = TuBaoTrai.DV;
            Assert.AreEqual(5, DanhVong.FACTIONS[f].Pop, "Tụ Bảo Trai là pop 5");
            c.Mats[Lk(TuBaoTrai.HUYEN_THACH)] = 50; c.Mats[ThuongHai.TKL] = 50;
            // Chưa mở: vẫn quay được, không cộng danh vọng, nhật ký nhắc chuỗi dẫn nhập
            g.Events.Clear(); Assert.AreEqual(1, g.TbtSpin(false, 1)); Assert.AreEqual(1, g.TbtSpin(true, 1));
            Assert.AreEqual(0, g.DvPoints(f)); Assert.IsFalse(g.DvOpen(f));
            Assert.AreEqual(2, g.Events.Count(e => e is LogEvent l && l.Text == TuBaoTrai.SAY_DV_LOCKED), "nhắc mở danh vọng ở Lâm Gia Thành");
            // Mở danh vọng (cờ của chuỗi dẫn nhập): Huyền Thạch +5, Thiên Kiêu Lệnh +10 mỗi lượt
            c.Mats[DanhVong.KeyOpen(f)] = 1; c.Mats[DanhVong.Key(f)] = 2000;
            g.TbtSpin(false, 1); Assert.AreEqual(2005, g.DvPoints(f));
            g.TbtSpin(true, 1); Assert.AreEqual(2015, g.DvPoints(f));
            g.TbtSpin(true, TuBaoTrai.MULTI); Assert.AreEqual(2115, g.DvPoints(f));
            g.TbtSpin(false, TuBaoTrai.MULTI); Assert.AreEqual(2165, g.DvPoints(f));
            // Trần chung 40.000 vẫn giữ
            c.Mats[DanhVong.Key(f)] = DanhVong.CAP - 3; g.TbtSpin(true, 1); Assert.AreEqual(DanhVong.CAP, g.DvPoints(f));
            g.TbtSpin(true, 1); Assert.AreEqual(DanhVong.CAP, g.DvPoints(f));
        }

        [Test]
        public void NhanMocVaDatLai()
        {
            var g = AtShop(); var c = g.C;
            Assert.AreEqual(0, g.TbtCount()); StringAssert.Contains("100", g.TbtClaimWhy(0));
            // Ghi kỳ đang chạy và 100 lượt
            c.Mats[TuBaoTrai.K_VER] = g.TbtPeriodNow; c.Mats[TuBaoTrai.K_N] = 100;
            Assert.IsTrue(g.TbtReady(0)); Assert.IsTrue(g.TbtAnyReady());
            double qc = Free(g, LatVat.QC_HH); Assert.IsTrue(g.TbtClaim(0), g.TbtClaimWhy(0));
            Assert.AreEqual(qc + 2, Free(g, LatVat.QC_HH), 1e-9, "2 Quân Công Huy Hoàng không khóa");
            Assert.IsTrue(g.TbtClaimed(0)); Assert.AreEqual(TuBaoTrai.SAY_GOT, g.TbtClaimWhy(0)); Assert.IsFalse(g.TbtClaim(0));
            StringAssert.Contains("500", g.TbtClaimWhy(1)); Assert.IsFalse(g.TbtAnyReady());
            // Đủ 10.000 lượt: không quay được nữa (cả Huyền Thạch) tới khi nhận mốc cuối
            c.Mats[TuBaoTrai.K_N] = TuBaoTrai.MAX; c.Mats[ThuongHai.TKL] = 5; c.Mats[Lk(TuBaoTrai.HUYEN_THACH)] = 5;
            Assert.AreEqual(TuBaoTrai.SAY_MAX, g.TbtSpinWhy(true)); Assert.AreEqual(TuBaoTrai.SAY_MAX, g.TbtSpinWhy(false));
            double pearl = Free(g, ThuongHai.Unid(7, false)); Assert.IsTrue(g.TbtClaim(6)); Assert.AreEqual(pearl + 1, Free(g, ThuongHai.Unid(7, false)), 1e-9);
            int bag = c.Bag.Count; Assert.IsTrue(g.TbtClaim(7), g.TbtClaimWhy(7));
            Assert.AreEqual(bag + 1, c.Bag.Count); var kx = c.Bag.Last(); Assert.IsTrue(KimXa.Is(kx)); CollectionAssert.Contains(TuBaoTrai.MILESTONES[7].Kx, kx.T);
            // Nhận mốc cuối thì lượt và mọi mốc đặt lại, quay tiếp được
            Assert.AreEqual(0, g.TbtCount()); Assert.IsFalse(g.TbtClaimed(0)); Assert.IsFalse(g.TbtClaimed(7));
            Assert.IsNull(g.TbtSpinWhy(true)); Assert.AreEqual(1, g.TbtSpin(true, 1)); Assert.AreEqual(1, g.TbtCount());
            // Hành trang không đủ 3 ô trống thì chưa nhận mốc
            c.Mats[TuBaoTrai.K_N] = 600; Fill(c, 2);
            StringAssert.Contains("3 chỗ trống", g.TbtClaimWhy(1)); Assert.IsNull(g.TbtSpinWhy(true), "còn 2 ô thì vẫn quay được");
            Fill(c, 1); StringAssert.Contains("2 chỗ trống", g.TbtSpinWhy(true));
        }

        [Test]
        public void SangThangDatLai()
        {
            var g = AtShop(); var c = g.C;
            c.Mats[ThuongHai.TKL] = 20; Assert.AreEqual(12, g.TbtSpin(true, 12));
            double p0 = g.TbtPeriodNow; Assert.AreEqual(p0, c.Mats[TuBaoTrai.K_VER]); Assert.AreEqual(12, g.TbtCount());
            c.Mats[TuBaoTrai.K_N] = 120; Assert.IsTrue(g.TbtClaim(0));
            // Sang tháng (GMT+7): lượt, mốc đã nhận coi như trống; lần quay đầu của kỳ mới ghi kỳ mới
            c.Epoch += 32 * 86400e3; Assert.AreEqual(p0 + 1, g.TbtPeriodNow);
            Assert.AreEqual(0, g.TbtCount()); Assert.IsFalse(g.TbtClaimed(0)); StringAssert.Contains("100", g.TbtClaimWhy(0));
            Assert.AreEqual(1, g.TbtSpin(true, 1)); Assert.AreEqual(p0 + 1, c.Mats[TuBaoTrai.K_VER]); Assert.AreEqual(1, g.TbtCount());
            Assert.AreEqual(0, c.Mats[TuBaoTrai.K_GOT]);
            // Không đổi hình dạng save: tiến độ ở c.Mats, lưu rồi nạp lại giữ nguyên
            var c2 = SaveFile.Parse(SaveFile.Serialize(c), c.Epoch); Assert.AreEqual(1, c2.Mats[TuBaoTrai.K_N]); Assert.AreEqual(p0 + 1, c2.Mats[TuBaoTrai.K_VER]);
        }

        [Test]
        public void NguongXuatHienVaGioiHan()
        {
            var g = AtShop(); var c = g.C; c.Mats[ThuongHai.TKL] = 100;
            // Bảng thật: 18 lượt đầu của kỳ không ra dòng có ngưỡng xuất hiện ở cột trả phí (mảnh Kim Xà 18, Bao đá quý cấp 6 100, Túi Hỏa Phụng 350)
            Assert.AreEqual(18, g.TbtSpin(true, 18));
            Assert.IsFalse(g.TbtLastRows.Any(r => TuBaoTrai.AWARDS[r].PaidTiming > 0));
            // Bảng riêng của kỳ (BY_PERIOD): dòng 0 nặng 1.000 có ngưỡng 5 và giới hạn 2, dòng 1 nặng 1
            TuBaoTrai.BY_PERIOD[(int)g.TbtPeriodNow] = new[]
            {
                new TbtAward { Name = "Bạch Câu Hoàn", Id = Economy.PILL, PaidW = 1000, PaidTiming = 5, PaidLimit = 2 },
                new TbtAward { Name = "Đại Bạch Câu hoàn", Id = Economy.PILL_DAI, PaidW = 1 },
            };
            c.Mats.Delete(TuBaoTrai.KCnt(true));
            Assert.AreEqual(5, g.TbtSpin(true, 5)); Assert.IsTrue(g.TbtLastRows.All(r => r == 1), "chưa đủ 5 lượt thì dòng có ngưỡng chưa ra");
            Assert.AreEqual(10, g.TbtSpin(true, 10)); Assert.AreEqual(0, g.TbtLastRows[0], "đủ ngưỡng thì dòng nặng ra");
            Assert.AreEqual(2, g.TbtLastRows.Count(r => r == 0), "giới hạn 2 lần mỗi kỳ"); Assert.AreEqual(2, g.TbtLimitN(true, 0));
        }

        [Test]
        public void NguonHuyenThach()
        {
            var g = NewGame(); var c = g.C; double day = Economy.DayOf(c.Epoch);
            // Lương Sơn: việc 1 (sơ diễn), 2 (trung dũng) được 1 Huyền Thạch khóa, việc 3 (đoạt quân) không
            Stand(g, "jx100_ls");
            for (int i = 0; i < 3; i++) { c.Mats[LuongSon.K_TASK + i + "_ngay"] = day; c.Mats[LuongSon.K_TASK + i + "_giu"] = 1; c.Mats[LuongSon.K_TASK + i + "_xong"] = 1; }
            Assert.IsTrue(g.LsTaskClaim(0), g.LsTaskClaimWhy(0)); Assert.AreEqual(1, Lock(g, TuBaoTrai.HUYEN_THACH));
            Assert.IsTrue(g.LsTaskClaim(1)); Assert.AreEqual(2, Lock(g, TuBaoTrai.HUYEN_THACH));
            Assert.IsTrue(g.LsTaskClaim(2)); Assert.AreEqual(2, Lock(g, TuBaoTrai.HUYEN_THACH), "đoạt quân không có Huyền Thạch");
            // Vạn Kiếm Trũng: thông quan ngày, lật bài ngày có; hai việc tuần không
            Stand(g, VanKiemTrung.NPC_ID);
            for (int i = 0; i < 4; i++) { c.Mats["vkt_nv" + i + "_giu"] = 1; c.Mats["vkt_nv" + i + "_n"] = VanKiemTrungCards.TASKS[i].Times; }
            for (int i = 0; i < 4; i++) Assert.IsTrue(g.VktTaskClaim(i), g.VktTaskClaimWhy(i));
            Assert.AreEqual(4, Lock(g, TuBaoTrai.HUYEN_THACH));
            // Địa Huyền Cung: chỉ đại phá
            Stand(g, DiaHuyenCung.NPC_ID);
            for (int i = 0; i < 3; i++) { c.Mats[DiaHuyenCung.K_TASK + i + "_ngay"] = day; c.Mats[DiaHuyenCung.K_TASK + i + "_giu"] = 1; c.Mats[DiaHuyenCung.K_TASK + i + "_xong"] = 1; }
            for (int i = 0; i < 3; i++) Assert.IsTrue(g.DhcTaskClaim(i), g.DhcTaskClaimWhy(i));
            Assert.AreEqual(5, Lock(g, TuBaoTrai.HUYEN_THACH)); Assert.AreEqual(0, Free(g, TuBaoTrai.HUYEN_THACH), "Huyền Thạch nhận từ việc luôn khóa");
            // Có Huyền Thạch thì quay được ở Chủ thương hội, món ra theo cột miễn phí
            Stand(g, ThuongHoi.NPCS[2]); Assert.AreEqual(5, g.TbtSpin(false, 10)); Assert.AreEqual(0, g.HuyenThachHave()); Assert.AreEqual(0, g.TbtCount());
        }
    }
}
