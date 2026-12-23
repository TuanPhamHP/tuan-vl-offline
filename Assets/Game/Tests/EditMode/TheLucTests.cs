// Linh Điền, Luyện Đan, Thế Lực (docs/thiet-ke/the-luc.md; Sim/Game.TheLuc.cs): mở ở cấp 10, đồng hồ ngày, nhịp nhỏ hay lớn cùng kết quả,
// sâu bệnh, trộm, luyện đan, lương, lên cấp, lưu rồi tải giữa mẻ, dữ liệu sai, linh thạch và kho không âm.
using System;
using System.Collections.Generic;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Save;
using LacKiem.Sim;
using NUnit.Framework;
using static LacKiem.Data.TheLuc;

namespace LacKiem.Tests
{
    public class TheLucTests
    {
        const double NOW = Economy.SIM_EPOCH;

        static Game NewG(double lvl = 10, string name = "Thử")
        {
            var c = Chars.NewChar(name, new NewLook { Gender = "nam" }, BotConfig.DefaultBot(), NOW); c.Lvl = lvl;
            var g = new Game(c, 3); g.Tick(0.05); g.Events.Clear(); return g;
        }

        /// <summary>Chạy tới khi đủ ngày Thế Lực, mỗi nhịp dt giây; each gọi đầu mỗi ngày mới (cả ngày hiện tại)</summary>
        static void Days(Game g, double days, double dt = 1, Action<Game> each = null)
        {
            double target = g.TL.Day + days, last = -1;
            while (g.TL.Day < target)
            {
                if (each != null && g.TL.Day != last) { last = g.TL.Day; each(g); }
                g.Tick(dt); g.Events.Clear();
                Assert.GreaterOrEqual(g.TL.Lt, 0, "linh thạch không âm");
                foreach (var k in g.TL.Store.Keys()) Assert.Greater(g.TL.Store[k], 0, "kho không âm, không giữ khóa 0");
            }
        }

        [Test]
        public void MoTuCapMuoiVoiKhoiDau()
        {
            var g = NewG(9); Assert.IsNull(g.TL, "dưới cấp 10 chưa có Thế Lực");
            StringAssert.Contains("cấp 10", g.TlWhy());
            g.C.Lvl = 10; g.Tick(0.05);
            var t = g.TL; Assert.IsNotNull(t);
            Assert.AreEqual(START_LT, t.Lt); Assert.AreEqual(START_SEEDS, g.TlCount(SeedKey(START_SEED)));
            Assert.AreEqual(1, t.Lvl); Assert.AreEqual(1, t.Craft); Assert.AreEqual(1, t.Furnace);
            Assert.AreEqual(4, t.Plots.Count); Assert.AreEqual(CANDIDATES, t.Candidates.Count);
            CollectionAssert.AreEqual(new[] { "hoi_khi_dan" }, t.Recipes);
            foreach (var d in t.Candidates) { Assert.That(d.Root, Is.InRange(STAT_MIN, STAT_MAX)); Assert.AreEqual(LOYAL_START, d.Loyal); StringAssert.Contains(" ", d.Name); }
        }

        [Test]
        public void NgayChiChayKhiDangMoGame()
        {
            var g = NewG(); g.Away = true;
            for (int i = 0; i < 20 * 120; i++) g.Tick(0.05);
            Assert.AreEqual(0, g.TL.Day, "chạy bù vắng mặt thì ngày Thế Lực đứng yên");
            g.Away = false; for (int i = 0; i < 20 * 61; i++) g.Tick(0.05);
            Assert.AreEqual(1, g.TL.Day, "đang mở game thì 60 giây một ngày");
        }

        /// <summary>Kịch bản cố định cho hai lần chạy: gieo, chiêu mộ, giao việc, khai lò khi lò trống, bán bớt</summary>
        static void Script(Game g)
        {
            var t = g.TL;
            if (t.Day == 0)
            {
                t.Lt = 3000;
                foreach (var c in new List<TlDisciple>(t.Candidates)) g.TlRecruit(c.Id);
                if (t.Disciples.Count > 0) g.TlSetJob(t.Disciples[0].Id, "trong");
                if (t.Disciples.Count > 1) g.TlSetJob(t.Disciples[1].Id, "hai");
                foreach (var p in t.Plots) { g.TlSow(p.Id, "thanh_linh_thao"); g.TlSetOrder(p.Id, "thanh_linh_thao", 0); }
            }
            if (t.Brew == null && g.TlBrewWhy("hoi_khi_dan", 0, "van") == null) g.TlBrewStart("hoi_khi_dan", 0, "van");
            var pill = PillKey("hoi_khi_dan", 0); if (g.TlCount(pill) > 6) g.TlSell(pill, 3);
        }

        static string Snap(Game g) { var t = Json.DeepClone(g.TL); t.Secs = 0; return Json.Stringify(t); }

        [Test]
        public void NhipNhoHayNhipLonCungKetQua()
        {
            // Thay cho bế quan (đã bỏ): một hàm xử lý ngày, chơi từng nhịp 0,05 giây hay mỗi nhịp đúng một ngày đều ra cùng kết quả
            var a = NewG(); var b = NewG();
            Days(a, 120, 0.05, Script); Days(b, 120, SECONDS_PER_DAY, Script);
            Assert.AreEqual(120, a.TL.Day); Assert.AreEqual(Snap(a), Snap(b));
            Assert.Greater(a.TL.CraftExp + (a.TL.Craft - 1) * 50, 0, "kịch bản có luyện đan");
            Assert.IsTrue(a.TL.Log.Exists(l => l.Kind == "dien" && l.Text.Contains(" thu ")), "đệ tử có thu hoạch (nhật ký 30 ngày cuối)");
            Assert.AreEqual(2, a.TL.Disciples.Count, "đủ lương thì đệ tử ở lại");
        }

        [Test]
        public void SauBenhKhongChuaThiChetMatHet()
        {
            var g = NewG(); var p = g.TL.Plots[0];
            Assert.IsNull(g.TlSow(p.Id, "tu_linh_hoa")); double lt = g.TL.Lt;
            p.State = "sick"; p.Sick = 0; double age = p.Age;
            Days(g, 3, SECONDS_PER_DAY); Assert.AreEqual("sick", p.State); Assert.AreEqual(age, p.Age, "đang bệnh thì không tăng tuổi");
            Days(g, 1, SECONDS_PER_DAY); Assert.AreEqual("empty", p.State, "ngày thứ 4 không chữa thì chết");
            Assert.AreEqual(lt, g.TL.Lt, "cây chết mất hết, không trả lại tiền hạt");
            // Chữa thì lớn tiếp
            var q = g.TL.Plots[1]; g.TlSow(q.Id, "thanh_linh_thao"); q.State = "sick";
            Assert.IsNull(g.TlCure(q.Id)); Assert.AreEqual("grow", q.State); Assert.IsNotNull(g.TlCure(q.Id), "chữa hai lần chỉ tính một");
        }

        [Test]
        public void ThuHoachTheoBacVaNhoBoCayChuaChin()
        {
            var g = NewG(); var p = g.TL.Plots[0];
            g.TlSow(p.Id, "thanh_linh_thao");
            StringAssert.Contains("chưa chín", g.TlHarvest(p.Id));
            Assert.IsNull(g.TlHarvest(p.Id, true)); Assert.AreEqual("empty", p.State, "nhổ bỏ cây chưa chín, không nhận gì");
            Assert.AreEqual(0, g.TlCount(HerbKey("thanh_linh_thao", 0)));
            g.TlSow(p.Id, "thanh_linh_thao"); p.State = "grow"; p.Age = 0;
            Days(g, 9, SECONDS_PER_DAY, x => { if (p.State == "sick") x.TlCure(p.Id); });
            Assert.AreEqual("ripe", p.State); Assert.AreEqual(9, p.Age);
            Assert.AreEqual(1, GradeOf(p.Age, 3), "tuổi gấp 3 ngày chín là Lâu Năm");
            int n = p.Stolen ? AfterTheft(3) : 3;
            Assert.IsNull(g.TlHarvest(p.Id)); Assert.AreEqual(n, g.TlCount(HerbKey("thanh_linh_thao", 1)));
            Assert.IsNotNull(g.TlHarvest(p.Id), "thu hai lần chỉ tính một");
        }

        [Test]
        public void TromNuaSanLuongVaCanhGac()
        {
            Assert.AreEqual(1, AfterTheft(3)); Assert.AreEqual(1, AfterTheft(2)); Assert.AreEqual(1, AfterTheft(1));
            // Cây sản lượng 1 không bị trộm; cây chín để lâu bị trộm nhiều nhất một lần
            var g = NewG(); g.TL.Lt = 1e6;
            var a = g.TL.Plots[0]; var b = g.TL.Plots[1];
            g.TlSow(a.Id, "truc_co_qua"); g.TlSow(b.Id, "thanh_linh_thao");
            a.State = b.State = "ripe"; a.Age = 10; b.Age = 3;
            Days(g, 2000, SECONDS_PER_DAY);
            Assert.IsFalse(a.Stolen, "Trúc Cơ Quả sản lượng 1 không bị trộm");
            Assert.IsTrue(b.Stolen, "để 2000 ngày thì gần như chắc bị trộm (2% mỗi ngày)");
        }

        [Test]
        public void LuyenDanTyLeVaPham()
        {
            var g = NewG();
            var (rate, q) = g.TlOdds("hoi_khi_dan", 0, "van");
            Assert.AreEqual(60, rate, "50 + 5 × (1 − 1) + 10 văn hỏa");
            Assert.AreEqual(35, g.TlOdds("hoi_khi_dan", 0, "vo").rate, "võ hỏa −15");
            double sum = 0; foreach (var x in q) sum += x; Assert.AreEqual(1, sum, 1e-9);
            Assert.AreEqual(0.57, q[0], 1e-9, "văn hỏa cấp 1 bậc Thường: điểm 3..102, dưới 60 là 57 lần trên 100");
            // Thiếu nguyên liệu, khai lò, bấm lần hai
            StringAssert.Contains("Thiếu", g.TlBrewWhy("hoi_khi_dan", 0, "van"));
            g.TL.Store[HerbKey("thanh_linh_thao", 0)] = 6;
            Assert.IsNull(g.TlBrewStart("hoi_khi_dan", 0, "van")); Assert.AreEqual(3, g.TlCount(HerbKey("thanh_linh_thao", 0)));
            StringAssert.Contains("đang luyện", g.TlBrewStart("hoi_khi_dan", 0, "van"), "khai lò hai lần chỉ tính một");
            StringAssert.Contains("Chưa học", NewG().TlBrewWhy("tu_linh_dan", 0, "van"));
            StringAssert.Contains("Cần nghề", new Func<string>(() => { var h = NewG(); h.TL.Recipes.Add("truc_co_dan"); return h.TlBrewWhy("truc_co_dan", 0, "van"); })());
        }

        [Test]
        public void LuuRoiTaiGiuaMeKhongDoiKetQua()
        {
            var a = NewG(); a.TL.Store[HerbKey("thanh_linh_thao", 2)] = 3;
            Assert.IsNull(a.TlBrewStart("hoi_khi_dan", 2, "vo"));
            var saved = SaveFile.Serialize(a.C);
            var b = new Game(SaveFile.Parse(saved, NOW), 3);
            Days(a, 1, SECONDS_PER_DAY); Days(b, 1, SECONDS_PER_DAY);
            Assert.IsNull(a.TL.Brew); Assert.IsNull(b.TL.Brew);
            Assert.AreEqual(Snap(a), Snap(b), "nạp lại giữa mẻ ra đúng kết quả đã định lúc khai lò");
            Assert.AreEqual(Json.Stringify(a.TL.Store), Json.Stringify(b.TL.Store));
            // Thành thì có đan và uy vọng, thất bại thì nửa kinh nghiệm
            bool ok = a.TL.Log.Exists(l => l.Text.Contains("thành"));
            Assert.AreEqual(ok ? 10 : 5, a.TL.CraftExp);
            Assert.AreEqual(ok, a.TL.Uy >= UY_BREW);
        }

        [Test]
        public void KinhNghiemLenCapNghe()
        {
            var g = NewG(); g.TL.Lt = 1e6;
            for (int i = 0; i < 40 && g.TL.Craft < 3; i++)
            {
                g.TL.Store[HerbKey("thanh_linh_thao", 0)] = 3; g.TlBrewStart("hoi_khi_dan", 0, "van"); Days(g, 1, SECONDS_PER_DAY);
            }
            Assert.GreaterOrEqual(g.TL.Craft, 3, "mỗi mẻ 10 hay 5 kinh nghiệm, cấp 2 cần 50, cấp 3 thêm 100");
            Assert.AreEqual(10, CRAFT_MAX);
        }

        [Test]
        public void LuongTrungThanhVaRoiDi()
        {
            var g = NewG(); var t = g.TL;
            var c = t.Candidates[0]; Assert.IsNull(g.TlRecruit(c.Id)); var d = t.Disciples[0];
            Assert.AreEqual(UY_RECRUIT, t.Uy); Assert.AreEqual(START_LT - RecruitFee(c.Root, c.Wit, c.Body), t.Lt);
            Assert.IsNotNull(g.TlRecruit(c.Id), "chiêu mộ hai lần chỉ tính một");
            double lt = t.Lt; Days(g, 5, SECONDS_PER_DAY);
            Assert.AreEqual(lt - 5 * WAGE, t.Lt); Assert.AreEqual(LOYAL_START + WAGE_UP, d.Loyal, "đủ lương 5 ngày +1");
            t.Lt = 0; Days(g, 1, SECONDS_PER_DAY); Assert.AreEqual(LOYAL_START + WAGE_UP - WAGE_MISS, d.Loyal, "thiếu lương −5");
            Days(g, 11, SECONDS_PER_DAY); Assert.AreEqual(1, t.Disciples.Count);
            Days(g, 1, SECONDS_PER_DAY); Assert.AreEqual(0, t.Disciples.Count, "trung thành về 0 thì rời đi");
            Assert.AreEqual(0, t.Lt);
        }

        [Test]
        public void ThuongDanMoiNamNgay()
        {
            var g = NewG(); var t = g.TL; t.Lt = 1e5; g.TlRecruit(t.Candidates[0].Id); var d = t.Disciples[0];
            var k = PillKey("hoi_khi_dan", 1); t.Store[k] = 3; d.Loyal = 50;
            Assert.IsNull(g.TlGift(d.Id, k)); Assert.AreEqual(53, d.Loyal);
            StringAssert.Contains("vừa được thưởng", g.TlGift(d.Id, k));
            Days(g, 5, SECONDS_PER_DAY); Assert.IsNull(g.TlGift(d.Id, k));
            d.Loyal = 99; Days(g, 5, SECONDS_PER_DAY); g.TlGift(d.Id, k); Assert.AreEqual(LOYAL_MAX, d.Loyal, "trung thành tối đa 100");
        }

        [Test]
        public void LenCapTheLucVaCapKhoa()
        {
            var g = NewG(); var t = g.TL;
            StringAssert.Contains("uy vọng", g.TlLevelUpWhy());
            t.Uy = 50; StringAssert.Contains("linh thạch", g.TlLevelUpWhy());
            t.Lt = 600; Assert.IsNull(g.TlLevelUp());
            Assert.AreEqual(2, t.Lvl); Assert.AreEqual(8, t.Plots.Count); Assert.AreEqual(100, t.Lt); Assert.AreEqual(50, t.Uy, "uy vọng không bị trừ");
            t.Uy = 1e6; t.Lt = 1e6; StringAssert.Contains("chưa mở", g.TlLevelUpWhy(), "cấp 3 trở lên khóa ở bản đầu");
            Assert.IsNull(g.TlUpgradeFurnace()); Assert.AreEqual(2, t.Furnace);
            StringAssert.Contains("chưa mở", g.TlUpgradeFurnace(), "lò cấp 3 mở sau");
            Assert.AreEqual(65, g.TlOdds("hoi_khi_dan", 0, "van").rate, "lò cấp 2 +5");
        }

        [Test]
        public void HaiThuocVaBiThuong()
        {
            var g = NewG(); var t = g.TL; t.Lt = 1e6;
            g.TlRecruit(t.Candidates[0].Id); var d = t.Disciples[0]; g.TlSetJob(d.Id, "hai");
            Assert.AreEqual(JOB_NEW, d.Job, "đổi việc có hiệu lực từ ngày sau");
            Days(g, 300, SECONDS_PER_DAY);
            Assert.AreEqual("hai", d.Job);
            Assert.Greater(g.TlCount(HerbKey("thanh_linh_thao", 0)), 100, "300 ngày hái thuốc ra nhiều Thanh Linh Thảo bậc Thường");
            Assert.IsTrue(t.Log.Exists(l => l.Text.Contains("hái về")));
        }

        [Test]
        public void LayDanRaTui()
        {
            var g = NewG(); var k = PillKey("hoi_khi_dan", 2); g.TL.Store[k] = 4;
            Assert.IsNull(g.TlTakeOut(k, 3));
            Assert.AreEqual(1, g.TlCount(k)); Assert.AreEqual(3, g.C.Mats[BagId("hoi_khi_dan", 2)]);
            Assert.AreEqual(("hoi_khi_dan", 2), BagSplit(BagId("hoi_khi_dan", 2)));
            g.TL.Store[PillKey("tu_linh_dan", 0)] = 1; Assert.IsNotNull(g.TlTakeOut(PillKey("tu_linh_dan", 0), 1), "đan chưa có công dụng để trong kho");
            Assert.IsNotNull(g.TlTakeOut(k, 5), "không lấy quá số trong kho");
        }

        [Test]
        public void HoiKhiDanTrongTuiVaKhiHetBinh()
        {
            var g = NewG(); var p = g.Player; var row = g.C.Pots["mp"]; for (int i = 0; i < row.Count; i++) row[i] = 0;
            g.TL.Store[PillKey("hoi_khi_dan", 2)] = 2; g.TlTakeOut(PillKey("hoi_khi_dan", 2), 2);
            var id = BagId("hoi_khi_dan", 2);
            Assert.AreEqual("Hồi Khí Đan (Thượng phẩm)", ItemLooks.Goods(id).Name); StringAssert.Contains("48%", Shops.UseLine(id, false));
            p.Mp = 0; Assert.IsNull(g.UseGoodsWhy(id)); Assert.IsTrue(g.UseGoods(id));
            Assert.AreEqual(Math.Min(p.St.MpMax, p.St.MpMax * 0.48), p.Mp, 1e-6); Assert.AreEqual(MP_CD, g.MpCd);
            StringAssert.Contains("đang hồi", g.UseGoodsWhy(id), "chung hồi chiêu với bình nội lực");
            // Hết bình nội lực: nút thuốc nhanh, auto (UsePot) dùng viên còn lại
            g.MpCd = 0; p.Mp = 0; Assert.IsTrue(g.UsePot("mp")); Assert.AreEqual(0, g.C.Mats[id]);
            g.MpCd = 0; p.Mp = 0; Assert.IsFalse(g.UsePot("mp"), "hết cả bình lẫn đan");
        }

        [Test]
        public void ChamDoKhiCoViec()
        {
            var g = NewG(); var t = g.TL;
            Assert.IsFalse(g.TlAttention(), "mới mở, chưa có việc");
            g.TlSow(t.Plots[0].Id, "thanh_linh_thao"); t.Plots[0].State = "ripe"; Assert.IsTrue(g.TlAttention(), "có ô chín");
            g.TlHarvest(t.Plots[0].Id); Assert.IsTrue(g.TlAttention(), "đủ 3 Thanh Linh Thảo mà lò trống");
            g.TlBrewStart("hoi_khi_dan", 0, "van"); Assert.IsFalse(g.TlAttention());
            t.Lt = 1e4; g.TlRecruit(t.Candidates[0].Id); t.Disciples[0].Loyal = 10; Assert.IsTrue(g.TlAttention(), "đệ tử sắp bỏ đi");
        }

        [Test]
        public void BanTrongKho()
        {
            var g = NewG(); var k = HerbKey("tu_linh_hoa", 2); g.TL.Store[k] = 2; double lt = g.TL.Lt;
            Assert.AreEqual(90, SellPrice(k), "15 × 6 (Trân Phẩm)");
            Assert.IsNull(g.TlSell(k, 2)); Assert.AreEqual(lt + 180, g.TL.Lt); Assert.AreEqual(0, g.TlCount(k));
            Assert.IsNotNull(g.TlSell(SeedKey("thanh_linh_thao"), 1), "hạt không bán được");
            Assert.AreEqual(Math.Floor(300 * 5.0), SellPrice(PillKey("truc_co_dan", 3)));
        }

        [Test]
        public void DuLieuSaiVeGiaTriAnToan()
        {
            var g = NewG(); var t = g.TL;
            t.Lt = -50; t.Plots[0].State = "grow"; t.Plots[0].Crop = "cay_la"; t.Disciples.Add(new TlDisciple { Id = 99, Name = "A", Root = 50, Wit = 50, Body = 50, Loyal = 50, Job = "bay" });
            t.Store["x@0"] = -3;
            var c = SaveFile.Parse(SaveFile.Serialize(g.C), NOW); var h = new Game(c, 3); h.Tick(0.05);
            Assert.AreEqual(0, h.TL.Lt); Assert.AreEqual("empty", h.TL.Plots[0].State); Assert.AreEqual(JOB_NEW, h.TL.Disciples[0].Job);
            Assert.IsFalse(h.TL.Store.Has("x@0"));
            Assert.IsTrue(h.TL.Log.Exists(l => l.Text.Contains("không hợp lệ")), "ghi nhật ký khi sửa");
            // Khối Thế Lực không phải object thì bỏ, Game dựng lại khởi đầu
            var js = SaveFile.Serialize(g.C).Replace("\"theLuc\":{", "\"theLuc\":\"hỏng\",\"x\":{");
            var c2 = SaveFile.Parse(js, NOW); Assert.IsNotNull(c2); Assert.IsNull(c2.TheLuc);
        }

        [Test]
        public void SaveCuChuaCoTheLuc()
        {
            var g = NewG(5); var js = SaveFile.Serialize(g.C); StringAssert.DoesNotContain("theLuc\":{", js);
            var c = SaveFile.Parse(js, NOW); c.Lvl = 30; var h = new Game(c, 3); h.Tick(0.05);
            Assert.IsNotNull(h.TL, "save cũ từ cấp 10 trở lên nhận khởi đầu ngay khi nạp");
        }
    }
}
