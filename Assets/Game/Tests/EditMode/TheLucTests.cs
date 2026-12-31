// Linh Điền, Luyện Đan, Thế Lực (docs/thiet-ke/the-luc.md; Sim/Game.TheLuc.cs): mở ở cấp 10, đồng hồ ngày, nhịp nhỏ hay lớn cùng kết quả,
// sâu bệnh, trộm, luyện đan, lương, lên cấp, lưu rồi tải giữa mẻ, dữ liệu sai, linh thạch và kho không âm; Linh thú viên, Linh Phì, dẫn
// dược, ủy thác, tay nghề đệ tử (phần agent thêm).
using System;
using System.Collections.Generic;
using System.Linq;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Present;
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
                if (t.Disciples.Count > 1) g.TlSetJob(t.Disciples[1].Id, "nuoi");
                // Làm ruộng chỉ gieo hạt trong kho, không tự mua (chủ dự án chốt 31/12/2026)
                t.Store[SeedKey("thanh_linh_thao")] = 400;
                foreach (var p in t.Plots) { g.TlSow(p.Id, "thanh_linh_thao"); g.TlSetOrder(p.Id, "thanh_linh_thao", 0); g.TlSetOrderFert(p.Id, true); }
                g.TlBuyBeast("linh_ke"); t.Store[HerbKey("thanh_linh_thao", 0)] = 40; g.TlFillTrough();
            }
            if (t.Day % 4 == 0) { g.TlCollect(); g.TlFillTrough(); }
            foreach (var o in new List<TlOrder>(t.Orders)) g.TlOrderDo(o.Id);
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
        public void KeoHatGieoNhieuOLienTiep()
        {
            // Kéo hạt ở màn Linh điền (TheLucView.ManRuongVe.cs) gọi TlSow lần lượt từng ô kéo qua, đúng luật nút Gieo hạt: hạt trong kho trước,
            // hết hạt thì mỗi ô mua một hạt bằng nguyên khí, không đủ nguyên khí thì báo lý do (giao diện thôi gieo tới khi thả tay); ô đang có
            // cây, cây chưa mở thì không gieo, không tốn gì
            var g = NewG(); var t = g.TL;
            while (t.Plots.Count < 8) t.Plots.Add(new TlPlot { Id = t.NextId++, State = "empty" });
            var c = Crop("tu_linh_hoa"); t.Store[SeedKey(c.Id)] = 2; t.Lt = c.Seed * 3 + 1;
            Assert.IsNull(g.TlSow(t.Plots[2].Id, "thanh_linh_thao")); double lt0 = t.Lt;
            StringAssert.Contains("đang có cây", g.TlSow(t.Plots[2].Id, c.Id));
            StringAssert.Contains("mở khi Lõi tới", g.TlSow(t.Plots[0].Id, "huyet_sam"));
            Assert.AreEqual(lt0, t.Lt); Assert.AreEqual(2, g.TlCount(SeedKey(c.Id)));
            var why = new List<string>();
            foreach (var p in t.Plots) { if (p.State != "empty") { why.Add("có cây"); continue; } var w = g.TlSow(p.Id, c.Id); why.Add(w); if (w != null) break; }
            CollectionAssert.AreEqual(new[] { null, null, "có cây", null, null, null }, why.GetRange(0, 6), "hai ô dùng hạt, ba ô mua hạt");
            StringAssert.Contains("Hết hạt", why[6]); Assert.AreEqual(7, why.Count, "thôi gieo ở ô đầu tiên không gieo được");
            Assert.AreEqual(0, g.TlCount(SeedKey(c.Id))); Assert.AreEqual(1, t.Lt, "ba hạt mua giá gốc");
            Assert.AreEqual("empty", t.Plots[6].State); Assert.AreEqual("empty", t.Plots[7].State);
            foreach (var i in new[] { 0, 1, 3, 4, 5 }) { Assert.AreEqual("grow", t.Plots[i].State); Assert.AreEqual(c.Id, t.Plots[i].Crop); Assert.AreEqual(c.Id, t.Plots[i].OrderCrop); }
            Assert.AreEqual("thanh_linh_thao", t.Plots[2].Crop, "ô đã có cây giữ nguyên");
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
        public void LuongChamChiKhongBoDi()
        {
            var g = NewG(); var t = g.TL; t.AutoFeed = false;
            var c = t.Candidates[0]; Assert.IsNull(g.TlRecruit(c.Id)); var d = t.Disciples[0];
            Assert.AreEqual(UY_RECRUIT, t.Uy); Assert.AreEqual(START_LT - RecruitFee(c.Root, c.Wit, c.Body), t.Lt);
            Assert.IsNotNull(g.TlRecruit(c.Id), "chiêu mộ hai lần chỉ tính một");
            // Canh gác (không cần ruộng) để mỗi ngày làm việc mất DILIGENT_WORK; Nghỉ ngơi thì mỗi ngày còn +REST_DILIGENT
            d.Job = "gac"; double lt = t.Lt; Days(g, 5, SECONDS_PER_DAY);
            Assert.AreEqual(lt - 5 * WAGE, t.Lt); Assert.AreEqual(LOYAL_START + WAGE_UP - 5 * DILIGENT_WORK, d.Loyal, 1e-9, "đủ lương 5 ngày +1");
            t.Lt = 0; Days(g, 1, SECONDS_PER_DAY); Assert.AreEqual(LOYAL_START + WAGE_UP - 6 * DILIGENT_WORK - WAGE_MISS, d.Loyal, 1e-9, "thiếu lương −5");
            // Chăm chỉ về 0 thì lười biếng nhưng không bao giờ bỏ đi (chủ dự án 25/12/2026)
            Days(g, 40, SECONDS_PER_DAY); Assert.AreEqual(0, d.Loyal); Assert.AreEqual(1, t.Disciples.Count, "không bỏ đi");
            Assert.AreEqual(0, t.Lt);
        }

        [Test]
        public void LuoiBiengChoAnTuChoAnLenCap()
        {
            var g = NewG(); var t = g.TL; t.Lt = 1e6; t.AutoFeed = false; g.TlRecruit(t.Candidates[0].Id); var d = t.Disciples[0];
            Assert.AreEqual(1, d.Lvl, "linh dân mới cấp 1");
            d.Kind = "gau"; d.Job = "gac"; d.Loyal = 0.8;
            Days(g, 1, SECONDS_PER_DAY); Assert.AreEqual(0.4, d.Loyal, 1e-9, "một ngày làm việc −0,4 (giảm còn 20% ngày 31/12/2026)"); Assert.AreEqual(1, d.LvExp);
            Days(g, 1, SECONDS_PER_DAY); Assert.AreEqual(0, d.Loyal, 1e-9); Assert.IsTrue(t.Log.Exists(l => l.Text.Contains("lăn ra ngủ")), "báo lười biếng");
            // Không trả lương mấy ngày này để chuỗi đủ lương không cộng chăm chỉ (lười vẫn ở lại)
            double exp = d.LvExp; t.Lt = 0;
            Days(g, 3, SECONDS_PER_DAY); t.Lt = 1e6; Assert.AreEqual(exp, d.LvExp, "lười thì không lên kinh nghiệm");
            Assert.AreEqual(1, t.Disciples.Count);
            // Cho ăn: món trong kho, cộng chăm chỉ theo món; món không ăn được thì từ chối
            string tlt = HerbKey("thanh_linh_thao", 0), noan = GoodKey("ke_noan");
            t.Store[tlt] = 3; d.Loyal = 0;
            Assert.IsNull(g.TlFeed(d.Id, tlt)); Assert.AreEqual(5, d.Loyal); Assert.AreEqual(2, t.Store[tlt]);
            Assert.IsNotNull(g.TlFeedWhy(d.Id, SeedKey(START_SEED)), "hạt giống không ăn được");
            d.Loyal = LOYAL_MAX; StringAssert.Contains("chăm chỉ đã đầy", g.TlFeedWhy(d.Id, tlt));
            // Tự cho ăn: dưới 50 thì mỗi ngày ăn một món giá bán thấp nhất (Thanh Linh Thảo trước Linh Kê Noãn); Nghỉ ngơi thêm 5 mỗi ngày
            d.Job = "nghi"; d.Loyal = 40; d.Paid = 0; t.Store[noan] = 1; t.AutoFeed = true;
            Days(g, 1, SECONDS_PER_DAY); Assert.AreEqual(50, d.Loyal, "ăn +5 rồi Nghỉ ngơi +5"); Assert.AreEqual(1, t.Store[tlt]); Assert.AreEqual(1, t.Store[noan]);
            Days(g, 1, SECONDS_PER_DAY); Assert.AreEqual(55, d.Loyal, "đủ 50 thì không tự ăn, Nghỉ ngơi vẫn +5"); Assert.AreEqual(1, t.Store[tlt]); Assert.AreEqual(1, t.Store[noan]);
            // Nghỉ ngơi hồi cả con đang lười, con đang bị thương; không vượt trần
            t.AutoFeed = false; d.Loyal = 0; d.Hurt = 3; Days(g, 1, SECONDS_PER_DAY); Assert.AreEqual(REST_DILIGENT, d.Loyal); Assert.AreEqual(1, d.Hurt, "nghỉ ngơi hồi thương gấp đôi");
            d.Loyal = LOYAL_MAX - 2; d.Hurt = 0; Days(g, 1, SECONDS_PER_DAY); Assert.AreEqual(LOYAL_MAX, d.Loyal);
            // Lên cấp: cấp n lên n + 1 cần 10 × n ngày làm việc
            d.Job = "gac"; d.Loyal = LOYAL_MAX; d.Lvl = 1; d.LvExp = 0;
            Days(g, LvNeed(1), SECONDS_PER_DAY); Assert.AreEqual(2, d.Lvl); Assert.AreEqual(0, d.LvExp);
            Assert.AreEqual(0, LvBonus(1)); Assert.AreEqual(0.57, LvBonus(LV_MAX), 1e-9, "cấp 20 thêm 57% cơ hội ra thêm 1");
        }

        [Test]
        public void KyNangBiDongTheoViecVaCap()
        {
            Assert.AreEqual(24, PERKS.Length, "6 việc × 4 mốc (Hái thuốc gộp vào Làm ruộng ngày 31/12/2026)");
            Assert.AreEqual(0, PerksOf(JOB_HAI_OLD).Count); Assert.IsNull(Job(JOB_HAI_OLD));
            foreach (var j in new[] { "trong", "nuoi", "phu", "gac", "khai", "giao" })
                CollectionAssert.AreEqual(new[] { 5, 10, 15, 20 }, PerksOf(j).ConvertAll(x => x.Lvl), "mốc của việc " + j);
            Assert.AreEqual(0, PerksOf("nghi").Count);
            var g = NewG(); var t = g.TL; t.Lt = 1e6; t.AutoFeed = false; g.TlRecruit(t.Candidates[0].Id); var d = t.Disciples[0];
            // Chỉ có tác dụng khi làm đúng việc và đủ cấp
            d.Job = "khai"; d.Lvl = 9; Assert.IsTrue(Game.TlPerk(d, "khai5")); Assert.IsFalse(Game.TlPerk(d, "khai10"));
            d.Job = "gac"; Assert.IsFalse(Game.TlPerk(d, "khai5"), "đổi việc thì mất kỹ năng của việc cũ");
            // Đào nhanh: ngày nào cũng một chuyến
            d.Job = "khai"; d.Lvl = 10; d.Hurt = 0; d.Trip = 0; d.Loyal = LOYAL_MAX;
            Days(g, 1, SECONDS_PER_DAY); Assert.AreEqual(0, d.Trip);
            // Thú mau lớn: Linh Kê non lớn 2 ngày tuổi mỗi ngày, tới tuổi trưởng thành thì dừng
            d.Job = "nuoi"; d.Lvl = 20; d.Hurt = 0; d.Loyal = LOYAL_MAX; Assert.IsNull(g.TlBuyBeast("linh_ke")); t.Trough = TROUGH_MAX;
            Days(g, 1, SECONDS_PER_DAY); Assert.AreEqual(2, t.Beasts[0].Age);
            Days(g, 2, SECONDS_PER_DAY); Assert.AreEqual(Beast("linh_ke").Grow, t.Beasts[0].Age);
            // Phụ lò +2%, +3%: cộng vào thưởng phụ luyện
            d.Job = "phu"; d.Lvl = 4; double b0 = g.TlHelpBonus(); d.Lvl = 15;
            Assert.AreEqual(b0 + PERK_HELP_5 + PERK_HELP_15, g.TlHelpBonus());
            d.Loyal = 0; Assert.AreEqual(0, g.TlHelpBonus(), "lười biếng thì không phụ lò");
            // Lên cấp 5 thì báo kỹ năng vừa mở
            d.Job = "gac"; d.Loyal = LOYAL_MAX; d.Lvl = 4; d.LvExp = LvNeed(4) - 1;
            Days(g, 1, SECONDS_PER_DAY); Assert.AreEqual(5, d.Lvl);
            Assert.IsTrue(t.Log.Exists(l => l.Text.Contains("học được " + Perk("gac5").Name)), "báo kỹ năng mở ở cấp 5");
        }

        [Test]
        public void NguoiTrongChamOTheoKyNang()
        {
            var g = NewG(); var t = g.TL; t.Lt = 1e6; t.Lvl = 56;
            for (int i = 0; i < 2; i++) t.Disciples.Add(new TlDisciple { Id = 900 + i, Kind = "trau", Name = "Trâu " + i, Job = "trong", Lvl = 1, Loyal = LOYAL_MAX, Pot = 90, GiftDay = -1 });
            var a = t.Disciples[0]; var b = t.Disciples[1];
            Assert.AreSame(a, g.TlFarmerOf(0)); Assert.AreSame(a, g.TlFarmerOf(FARM_PLOTS - 1)); Assert.AreSame(b, g.TlFarmerOf(FARM_PLOTS));
            Assert.IsNull(g.TlFarmerOf(2 * FARM_PLOTS), "ô ngoài phần hai con chăm");
            // Kỹ năng Thêm 1 ô ở cấp 5: con đầu chăm thêm một ô, phần của con sau lùi theo
            a.Lvl = 5; Assert.AreSame(a, g.TlFarmerOf(FARM_PLOTS)); Assert.AreSame(b, g.TlFarmerOf(FARM_PLOTS + 1));
            // Con lười không chăm ô nào, con sau nhận phần đầu
            a.Loyal = 0; Assert.AreSame(b, g.TlFarmerOf(0));
        }

        [Test]
        public void LinhThuLoaiTenVaCongTheoLoai()
        {
            Assert.AreEqual(10, KINDS.Length);
            foreach (var k in KINDS) { Assert.IsNotNull(Job(k.Job), "việc hợp của " + k.Id); Assert.AreEqual(8, k.Suf.Length); }
            // Tên không trùng: hết tên của một loài thì thêm số
            var all = new HashSet<string>(); for (int i = 0; i < 96; i++) { var n = NameOf("meo", i, all); Assert.IsTrue(all.Add(n), "tên trùng " + n); }
            StringAssert.EndsWith(" 7", NameOf("meo", 7, all), "hết 96 tên thì thêm số");
            Assert.AreEqual(KindOf(123), KindOf(123), "loài cố định theo id");
            // Ứng viên mỗi lượt: loài hợp lệ, tên không trùng với nhau và với con đang có
            var g = NewG(); var t = g.TL; t.Lt = 1e7;
            for (int r = 0; r < 30; r++)
            {
                if (t.Disciples.Count < 2 && t.Candidates.Count > 0) g.TlRecruit(t.Candidates[0].Id);
                Assert.IsNull(g.TlReroll());
                var names = new HashSet<string>(); foreach (var d in t.Disciples) names.Add(d.Name);
                foreach (var d in t.Candidates) { Assert.IsNotNull(Kind(d.Kind)); Assert.IsTrue(names.Add(d.Name), "tên trùng trong lượt: " + d.Name); }
            }
            // Làm việc hợp loài: kinh nghiệm ×1,25 (8 ngày đủ 10 kinh nghiệm), thưởng phụ luyện +2
            // Làm ruộng cần hạt trong kho, không thì về Nghỉ ngơi (31/12/2026)
            var x = t.Disciples[0]; x.Kind = "trau"; x.Job = "trong"; x.NextJob = null; x.Loyal = LOYAL_MAX; x.Lvl = 1; x.LvExp = 0; x.Hurt = 0; x.Rest = 0; t.AutoFeed = false;
            t.Store[SeedKey("thanh_linh_thao")] = 100;
            Assert.IsTrue(Game.TlFit(x)); Days(g, 8, SECONDS_PER_DAY); Assert.AreEqual(2, x.Lvl); Assert.AreEqual(0, x.LvExp, 1e-9);
            x.Job = "phu"; x.Kind = "gau"; double b0 = g.TlHelpBonus(); x.Kind = "rong"; Assert.AreEqual(b0 + FIT_HELP, g.TlHelpBonus());
        }

        [Test]
        public void SaveCuLinhDanThanhLinhThu()
        {
            var g = NewG(); var t = g.TL; t.Lt = 1e6; g.TlRecruit(t.Candidates[0].Id); var d = t.Disciples[0];
            t.V = 7; d.Kind = null; d.Name = "Nguyễn Văn An"; d.Job = "khai"; d.Lvl = 6; d.Loyal = 42; d.Root = 55;
            var h = new Game(SaveFile.Parse(SaveFile.Serialize(g.C), NOW), 3); h.Tick(0.05); var e = h.TL.Disciples[0];
            Assert.AreEqual(STATE_V, h.TL.V); Assert.AreEqual(KindOf(e.Id), e.Kind, "loài lấy theo id");
            Assert.AreNotEqual("Nguyễn Văn An", e.Name); CollectionAssert.Contains(NAME_PRE, e.Name.Split(' ')[0], "tên theo loài");
            Assert.IsTrue(e.Job == "khai" && e.Lvl == 6 && e.Loyal == 42 && e.Root == 55, "giữ việc, cấp, chăm chỉ, chỉ số");
            Assert.IsTrue(h.TL.Log.Exists(l => l.Text.Contains("mọc tai mọc đuôi")), "báo một dòng");
            foreach (var c in h.TL.Candidates) Assert.IsNotNull(Kind(c.Kind), "ứng viên cũng có loài");
        }

        [Test]
        public void TranhLinhThuCoDuTrongPack()
        {
            string root; try { root = TestUtil.RepoRoot(); } catch (System.IO.DirectoryNotFoundException) { Assert.Ignore("không tìm thấy gốc repo"); return; }
            var dir = System.IO.Path.Combine(root, "Assets", "Game", "Art", "TieuTheGioi", "Pack2");
            if (!System.IO.Directory.Exists(dir)) { Assert.Ignore("không có thư mục tranh đảo"); return; }
            var keys = new List<string> { "huy_hieu_cap", "an_luoi", "nut_cho_an", "nut_tu_cho_an", "zzz", "may_len_cap", "toa_to_linh_thu_1", "trong_to_linh_thu" };
            // Bản 2 (giao-dien/tieu-the-gioi-2.md mục 6): tay liền trong khung lam, không còn tranh _tay
            foreach (var k in KINDS) foreach (var s in new[] { "", "_dung", "_di_0", "_di_1", "_lam", "_luoi" }) keys.Add("linhthu_" + k.Id + s);
            // Việc chưa có tranh đồ nghề (TtgKeys.CHO_TRANH, như do_giao) có đường lùi ở giao diện, chờ agent thiết kế
            foreach (var j in JOBS) if (j.Id != "nghi" && !TtgKeys.ChoTranh("do_" + j.Id)) keys.Add("do_" + j.Id);
            foreach (var p in PERKS) keys.Add($"kn_{p.Job}_{p.Lvl}");
            foreach (var k in keys) Assert.IsTrue(System.IO.File.Exists(System.IO.Path.Combine(dir, k + ".png")), "thiếu tranh " + k);
        }

        [Test]
        public void SaveCuCoCapVaTuChoAn()
        {
            var g = NewG(); var t = g.TL; t.Lt = 1e6; g.TlRecruit(t.Candidates[0].Id);
            t.V = 6; t.AutoFeed = false; t.Disciples[0].Lvl = 0; t.Disciples[0].LvExp = -3;
            var h = new Game(SaveFile.Parse(SaveFile.Serialize(g.C), NOW), 3); h.Tick(0.05);
            Assert.AreEqual(STATE_V, h.TL.V); Assert.IsTrue(h.TL.AutoFeed, "bản cũ: tự cho ăn bật");
            Assert.AreEqual(1, h.TL.Disciples[0].Lvl, "bản cũ chưa có cấp: cấp 1"); Assert.AreEqual(0, h.TL.Disciples[0].LvExp);
        }

        [Test]
        public void ThuongDanMoiNamNgay()
        {
            var g = NewG(); var t = g.TL; t.Lt = 1e5; g.TlRecruit(t.Candidates[0].Id); var d = t.Disciples[0];
            var k = PillKey("hoi_khi_dan", 1); t.Store[k] = 3; d.Loyal = 50;
            Assert.IsNull(g.TlGift(d.Id, k)); Assert.AreEqual(53, d.Loyal);
            StringAssert.Contains("vừa được thưởng", g.TlGift(d.Id, k));
            Days(g, 5, SECONDS_PER_DAY); Assert.IsNull(g.TlGift(d.Id, k));
            d.Loyal = 99; Days(g, 5, SECONDS_PER_DAY); g.TlGift(d.Id, k); Assert.AreEqual(LOYAL_MAX, d.Loyal, "chăm chỉ tối đa 100");
        }

        [Test]
        public void LoiTheGioiLenCapVaMocCanh()
        {
            var g = NewG(); var t = g.TL; var c = g.C;
            Assert.AreEqual(1, t.Lvl); Assert.AreEqual(1, t.Pts, "mở Tiểu Thế Giới nhận 1 điểm tiềm năng của Lõi cấp 1");
            StringAssert.Contains("bản nguyên", g.TlCoreUpWhy());
            t.Uy = CoreBn(1); t.Lt = 0; StringAssert.Contains("nguyên khí", g.TlCoreUpWhy());
            t.Lt = 1e7; double pts = c.AttrPts;
            Assert.IsNull(g.TlCoreUp()); Assert.AreEqual(2, t.Lvl); Assert.AreEqual(0, t.Uy, "trừ 50 × 1² bản nguyên");
            Assert.AreEqual(pts + 1, c.AttrPts, "mỗi cấp Lõi +1 điểm tiềm năng"); Assert.AreEqual(2, t.Pts);
            // Lên tới cấp 5, lên cảnh Sơ Khai cần vật phẩm mốc
            for (int n = 2; n < 5; n++) { t.Uy = CoreBn(n); Assert.IsNull(g.TlCoreUp()); }
            Assert.AreEqual(5, t.Lvl); Assert.AreEqual("Hỗn Độn tầng 5", CoreName(t.Lvl)); Assert.AreEqual(4, t.Plots.Count);
            t.Uy = CoreBn(5); StringAssert.Contains("tinh thiết", g.TlCoreUpWhy(), "lên Sơ Khai cần 3.000 tinh thiết");
            c.Iron = 3500; StringAssert.Contains("linh thạch khóa", g.TlCoreUpWhy());
            c.LsK = 150; Assert.IsNull(g.TlCoreUp());
            Assert.AreEqual(6, t.Lvl); Assert.AreEqual("Sơ Khai", Realm(t.Lvl).Name); Assert.AreEqual(500, c.Iron); Assert.AreEqual(50, c.LsK, "vật phẩm mốc bị luyện hóa mất");
            Assert.AreEqual(8, t.Plots.Count, "lên cảnh mới mở thêm ô ruộng"); Assert.AreEqual(4, Realm(t.Lvl).Beasts);
            // Lên Linh Vực cần trang bị Hiếm cấp từ 30 trong túi: lấy món giá trị thấp nhất
            for (int n = 6; n < 10; n++) { t.Uy = CoreBn(n); Assert.IsNull(g.TlCoreUp()); }
            t.Uy = CoreBn(10); c.Iron = 10000; c.Mats[Shops.MatKey("vo_ngan_thuy", true)] = 1;
            StringAssert.Contains("Hiếm", g.TlCoreUpWhy());
            var a = Items.MakeItem(new Rng(1), 901, "thieulam", 35, 2); var b = Items.MakeItem(new Rng(2), 902, "thieulam", 50, 3); c.Bag.Add(b); c.Bag.Add(a);
            Assert.IsNull(g.TlCoreUp()); Assert.AreEqual(11, t.Lvl); Assert.IsFalse(c.Bag.Contains(a), "lấy món Hiếm cấp 35 (giá trị thấp hơn)"); Assert.IsTrue(c.Bag.Contains(b));
            // Tẩy tiềm năng (trả số đã cộng), bái sư, trùng sinh đặt lại theo cấp rồi cộng thêm phần này
            Assert.AreEqual(11, g.TlAttrBonus());
            t.Lvl = CORE_MAX; StringAssert.Contains("cao nhất", g.TlCoreUpWhy());
        }

        [Test]
        public void HoaSinhLinhDanTaiLinhDanCu()
        {
            var g = NewG(); var t = g.TL;
            // Đứng đâu cũng hóa sinh được, không cần NPC trong thành
            Assert.IsNull(g.TlRecruit(t.Candidates[0].Id)); Assert.AreEqual(1, t.Disciples.Count);
            // Hóa sinh lượt mới: tốn nguyên khí theo cảnh, ra đủ người mới, ngày tự ra lượt mới giữ nguyên
            double refresh = t.Refresh, fee = RerollFee(t.Lvl); Assert.AreEqual(REROLL, fee);
            var old = new HashSet<double>(); foreach (var c in t.Candidates) old.Add(c.Id);
            t.Lt = fee - 1; StringAssert.Contains("nguyên khí", g.TlReroll()); Assert.AreEqual(fee - 1, t.Lt, "thiếu thì không trừ");
            t.Lt = 1000; Assert.IsNull(g.TlReroll()); Assert.AreEqual(1000 - fee, t.Lt);
            Assert.AreEqual(CANDIDATES, t.Candidates.Count); Assert.AreEqual(refresh, t.Refresh);
            foreach (var c in t.Candidates) Assert.IsFalse(old.Contains(c.Id), "người mới");
            // Cảnh cao: chỉ số khá hơn, lượt mới đắt hơn
            t.Lvl = 16; Assert.AreEqual(REROLL * 4, RerollFee(t.Lvl)); t.Lt = 1e5;
            for (int k = 0; k < 20; k++)
            {
                Assert.IsNull(g.TlReroll());
                foreach (var c in t.Candidates) foreach (var v in new[] { c.Root, c.Wit, c.Body }) Assert.That(v, Is.InRange(STAT_MIN + 3 * STAT_REALM, STAT_MAX + 3 * STAT_REALM));
            }
            Assert.AreEqual(100, StatMax(60), "trần chỉ số 100");
            // Đủ người theo cảnh thì không hóa sinh thêm
            t.Lvl = 1; t.Disciples.Add(new TlDisciple { Id = 999, Name = "A B", Job = JOB_NEW });
            StringAssert.Contains("chỉ đủ chỗ nằm", g.TlRecruit(t.Candidates[0].Id));
        }

        [Test]
        public void DaoDongVuiTheoCanh()
        {
            Assert.AreEqual(6, Crowd(1)); Assert.AreEqual(19, Crowd(16), "giữa game khoảng 20 người"); Assert.AreEqual(48, Crowd(60));
            for (double l = 1; l < 60; l++) Assert.LessOrEqual(Crowd(l), Crowd(l + 1), "cảnh cao không vắng hơn");
        }

        [Test]
        public void LuyenHoaRaBanNguyen()
        {
            var g = NewG(); var t = g.TL; var c = g.C;
            var it = Items.MakeItem(new Rng(3), 950, "thieulam", 40, 2); it.Plus = 5;
            Assert.AreEqual(Math.Floor(40 * 10 * 1.5), RefineValue(it), "cấp 40 × Hiếm 10 × (1 + 0,1 × 5)");
            Assert.AreEqual(200 * 60, RefineValue(Items.MakeItem(new Rng(4), 951, "thieulam", 60, 4)), "Thần binh hệ số 200");
            c.Bag.Add(it); double bn = t.Uy;
            Assert.IsNull(g.TlRefine(it.Id)); Assert.AreEqual(bn + 600, t.Uy); Assert.IsFalse(c.Bag.Contains(it));
            StringAssert.Contains("không còn", g.TlRefine(it.Id), "luyện hóa hai lần chỉ tính một");
            c.Bag.Add(Items.MakeItem(new Rng(5), 952, "thieulam", 20, 0)); c.Bag.Add(Items.MakeItem(new Rng(6), 953, "thieulam", 20, 1)); c.Bag.Add(Items.MakeItem(new Rng(7), 954, "thieulam", 20, 3));
            var (n, got) = g.TlRefineBag(1); Assert.AreEqual(2, n, "luyện hóa hết đồ Thường, Tốt"); Assert.AreEqual(20 + 60, got); Assert.AreEqual(1, c.Bag.Count, "đồ Cực phẩm giữ lại");
            // Chủ dự án 28/12/2026: Cực phẩm (tím) thêm 5 nguyên khí, Thần binh (vàng) thêm 15; đồ phẩm thấp hơn không có
            double lt = t.Lt; Assert.IsNull(g.TlRefine(954)); Assert.AreEqual(lt + 5, t.Lt, "Cực phẩm +5 nguyên khí");
            c.Bag.Add(Items.MakeItem(new Rng(8), 955, "thieulam", 20, 4)); Assert.IsNull(g.TlRefine(955)); Assert.AreEqual(lt + 20, t.Lt, "Thần binh +15 nguyên khí");
            var k = PillKey("hoi_khi_dan", 2); t.Store[k] = 4; double v = Game.TlRefineStoreValue(k);
            Assert.AreEqual(Math.Floor(SellPrice(k) * 0.5), v); Assert.IsNull(g.TlRefineStore(k, 3)); Assert.AreEqual(1, g.TlCount(k));
            StringAssert.Contains("không luyện hóa", g.TlRefineStore(SeedKey("thanh_linh_thao"), 1));
        }

        [Test]
        public void SaveThucLucChuyenSangTieuTheGioi()
        {
            // Save bản 2 (Thế Lực cấp 2, đơn ủy thác thưởng uy vọng) nạp thành Lõi cấp 3, thưởng đơn thành bản nguyên, nhân vật nhận 3 điểm
            var g = NewG(); var t = g.TL; double pts0 = g.C.AttrPts - t.Pts;
            var js = SaveFile.Serialize(g.C);
            var o = Newtonsoft.Json.Linq.JObject.Parse(js); var tl = (Newtonsoft.Json.Linq.JObject)o["theLuc"];
            tl["v"] = 2; tl["lvl"] = 2; tl["uy"] = 77; tl["pts"] = 0; o["attrPts"] = pts0;
            var ord = (Newtonsoft.Json.Linq.JArray)tl["orders"]; double uy0 = (double)ord[0]["uy"];
            var h = new Game(SaveFile.Parse(o.ToString(), NOW), 3); h.Tick(0.05);
            Assert.AreEqual(3, h.TL.Lvl); Assert.AreEqual(77, h.TL.Uy, "uy vọng thành bản nguyên một đổi một"); Assert.AreEqual(uy0 * ORDER_BN_K, h.TL.Orders[0].Uy);
            Assert.AreEqual(3, h.TL.Pts); Assert.AreEqual(pts0 + 3, h.C.AttrPts, "nhận điểm tiềm năng theo cấp Lõi");
            Assert.AreEqual(Realm(3).Plots, h.TL.Plots.Count);
        }

        [Test]
        public void LamRuongChiDungHatTrongKho()
        {
            // Làm ruộng (chủ dự án chốt 31/12/2026): gieo bằng hạt trong kho, kể cả ô chưa đặt lệnh; không tự mua dù Tự mua đang bật; bắt sâu,
            // thu hoạch; kho hết hạt và ô mình chăm trống hết thì từ ngày sau về Nghỉ ngơi
            var g = NewG(); var t = g.TL; t.Lt = 1e6; t.AutoBuy = true; t.AutoFeed = false;
            foreach (var p0 in t.Plots) { p0.State = "empty"; p0.Crop = null; p0.OrderCrop = null; }
            foreach (var c in CROPS) t.Store.Delete(SeedKey(c.Id));
            t.Store[SeedKey("thanh_linh_thao")] = 3;
            g.TlRecruit(t.Candidates[0].Id); var d = t.Disciples[0]; d.Loyal = LOYAL_MAX; g.TlSetJob(d.Id, "trong");
            Assert.AreEqual(JOB_NEW, d.Job, "đổi việc có hiệu lực từ ngày sau");
            Assert.AreEqual("Làm ruộng", Job("trong").Name); Assert.AreEqual("Nghỉ ngơi", Job(JOB_NEW).Name);
            Days(g, 1, SECONDS_PER_DAY);
            Assert.AreEqual("trong", d.Job); Assert.AreEqual(0, t.Store[SeedKey("thanh_linh_thao")], "dùng hết 3 hạt trong kho");
            Assert.AreEqual(3, t.Plots.Count(p => p.State != "empty"), "ô thứ tư để trống vì kho hết hạt, không tự mua");
            Assert.IsNull(d.NextJob, "còn cây đang lớn thì chưa về nghỉ");
            // Sâu bệnh thì bắt
            var sick = t.Plots.First(p => p.State != "empty"); sick.State = "sick"; sick.Sick = 0;
            Days(g, 1, SECONDS_PER_DAY); Assert.AreNotEqual("sick", sick.State);
            Assert.IsTrue(t.Log.Exists(l => l.Text.Contains("bắt sâu")));
            // Thu hết rồi kho không còn hạt: về Nghỉ ngơi
            Days(g, 12, SECONDS_PER_DAY);
            Assert.IsTrue(t.Log.Exists(l => l.Kind == "dien" && l.Text.Contains(" thu ")), "có thu hoạch");
            Assert.AreEqual(JOB_NEW, d.Job, "kho hết hạt, ruộng trống thì về Nghỉ ngơi");
            Assert.IsTrue(t.Log.Exists(l => l.Text.Contains("về Nghỉ ngơi")));
            Assert.Greater(g.TlCount(HerbKey("thanh_linh_thao", 0)) + g.TlCount(HerbKey("thanh_linh_thao", 1)) + g.TlCount(HerbKey("thanh_linh_thao", 2)) + g.TlCount(HerbKey("thanh_linh_thao", 3)), 0);
            // Ô có lệnh mà kho hết hạt đó thì gieo hạt khác đang có
            t.Store[SeedKey("tu_linh_hoa")] = 1; t.Plots[0].OrderCrop = "thanh_linh_thao"; foreach (var p0 in t.Plots) { p0.State = "empty"; p0.Crop = null; }
            d.Job = "trong"; d.NextJob = null; Days(g, 1, SECONDS_PER_DAY);
            Assert.AreEqual("tu_linh_hoa", t.Plots.First(p => p.State != "empty").Crop);
        }

        [Test]
        public void SaveCuHaiThuocThanhLamRuong()
        {
            // Save cũ có con đang Hái thuốc, sắp Hái thuốc, mong được Hái thuốc: lúc sửa dữ liệu chuyển hết sang Làm ruộng
            var g = NewG(); var t = g.TL; t.Lt = 1e6;
            g.TlRecruit(t.Candidates[0].Id); g.TlRecruit(t.Candidates[0].Id);
            var a = t.Disciples[0]; var b = t.Disciples[1];
            a.Job = JOB_HAI_OLD; a.NextJob = null; b.Job = "gac"; b.NextJob = JOB_HAI_OLD; b.Wish = "viec"; b.WishItem = JOB_HAI_OLD; b.WishDue = t.Day + 99;
            typeof(Game).GetField("tlFixed", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).SetValue(g, false);
            Days(g, 1, SECONDS_PER_DAY);
            Assert.AreEqual("trong", a.Job); Assert.AreEqual("trong", b.Job, "việc sắp làm Hái thuốc thành Làm ruộng"); Assert.AreEqual("trong", b.WishItem);
        }

        [Test]
        public void LayDanRaTui()
        {
            var g = NewG(); var k = PillKey("hoi_khi_dan", 2); g.TL.Store[k] = 4;
            Assert.IsNull(g.TlTakeOut(k, 3));
            Assert.AreEqual(1, g.TlCount(k)); Assert.AreEqual(3, g.C.Mats[BagId("hoi_khi_dan", 2)]);
            Assert.AreEqual(("hoi_khi_dan", 2), BagSplit(BagId("hoi_khi_dan", 2)));
            g.TL.Store[PillKey("truc_co_dan", 0)] = 1; Assert.IsNotNull(g.TlTakeOut(PillKey("truc_co_dan", 0), 1), "đan chưa có công dụng để trong kho");
            Assert.IsNotNull(g.TlTakeOut(k, 5), "không lấy quá số trong kho");
        }

        /// <summary>Cho n viên đan phẩm q vào túi nhân vật (qua kho rồi lấy ra như người chơi)</summary>
        static string Give(Game g, string recipe, int q, double n)
        {
            g.TL.Store[PillKey(recipe, q)] = g.TL.Store[PillKey(recipe, q)] + n; Assert.IsNull(g.TlTakeOut(PillKey(recipe, q), n)); return BagId(recipe, q);
        }

        [Test]
        public void DanChiSoCongVinhVienToiTran()
        {
            var g = NewG(); var t = g.TL; var p = g.Player; g.C.Lvl = 60; g.C.Attr["coluc"] = 300; g.C.Attr["thechat"] = 300; g.Refresh();
            double hp0 = p.St.HpMax, pd0 = p.St.Pdef, pa0 = p.St.PatkMax, hr0 = p.St.HpRegen;
            var id = Give(g, "huyet_khi_dan", 3, 30);
            Assert.IsTrue(Shops.Usable(id)); StringAssert.Contains("0,5%", Shops.UseLine(id, false));
            Assert.IsTrue(g.UseGoods(id)); Assert.AreEqual(STAT_PCT[3], t.Pill["hp"], 1e-12);
            Assert.That(p.St.HpMax, Is.EqualTo(hp0 * 1.005).Within(100), "sinh lực tối đa +0,5% (từ 10.000 làm tròn xuống trăm)");
            Assert.AreEqual(pd0, p.St.Pdef, "đan sinh lực không đụng ngoại phòng"); Assert.AreEqual(pa0, p.St.PatkMax);
            // Tới trần +10%: viên cuối chỉ cộng phần còn thiếu, sau đó không dùng được nữa
            t.Pill["hp"] = PILL_CAP - 0.001; Assert.IsTrue(g.UseGoods(id)); Assert.AreEqual(PILL_CAP, t.Pill["hp"], 1e-12);
            StringAssert.Contains("đủ", g.UseGoodsWhy(id)); Assert.IsFalse(g.UseGoods(id));
            Assert.That(p.St.HpMax, Is.EqualTo(hp0 * 1.1).Within(100));
            // Tám đan, mỗi đan một chỉ số; đan chỉ số nào thì chỉ chỉ số đó tăng
            foreach (var (rid, stat) in new[] { ("kim_cot_dan", "pdef"), ("long_luc_dan", "patk"), ("duong_huyet_dan", "hpReg"), ("tu_linh_dan", "mpReg") })
            {
                Assert.AreEqual(stat, Recipe(rid).Stat); var k = Give(g, rid, 3, 1); Assert.IsTrue(g.UseGoods(k)); Assert.AreEqual(STAT_PCT[3], t.Pill[stat], 1e-12);
            }
            Assert.That(p.St.HpRegen, Is.EqualTo(hr0 * 1.005).Within(1e-6), "hồi sinh lực nhân phần đan hồi sinh lực");
            // Ngoại phòng, ngoại công làm tròn xuống: tới trần mới thấy rõ
            t.Pill["pdef"] = PILL_CAP; t.Pill["patk"] = PILL_CAP; g.Refresh();
            Assert.That(p.St.Pdef, Is.GreaterThanOrEqualTo(Math.Floor(pd0 * 1.1) - 1)); Assert.That(p.St.PatkMax, Is.GreaterThan(pa0));
            // Lưu rồi nạp lại giữ phần đã cộng; phần đan dị dạng thì chỉ bỏ phần đó, không mất cả Tiểu Thế Giới
            var h = new Game(SaveFile.Parse(SaveFile.Serialize(g.C), NOW), 3); h.Tick(0.05);
            Assert.AreEqual(PILL_CAP, h.TL.Pill["hp"], 1e-12); Assert.AreEqual(p.St.HpMax, h.Player.St.HpMax);
            var o = Newtonsoft.Json.Linq.JObject.Parse(SaveFile.Serialize(g.C)); var tl = (Newtonsoft.Json.Linq.JObject)o["theLuc"];
            tl["pill"]["hp"] = "x"; tl["pill"]["la"] = 0.05; tl["ngo"] = "y"; tl["pill"]["pdef"] = 9;
            var u = new Game(SaveFile.Parse(o.ToString(), NOW), 3); u.Tick(0.05);
            Assert.IsNotNull(u.TL); Assert.AreEqual(t.Lvl, u.TL.Lvl); Assert.AreEqual(0, u.TL.Pill["hp"]); Assert.AreEqual(0, u.TL.Pill["la"]);
            Assert.AreEqual(PILL_CAP, u.TL.Pill["pdef"], "quá trần thì kẹp về trần");
        }

        [Test]
        public void TuViDanMoiNgayMuoiVien()
        {
            var g = NewG(); var c = g.C; var id = Give(g, "tu_vi_dan", 3, 12);
            double need = World.XpNeed(c.Lvl, c.Rebirth), xp0 = c.Xp;
            Assert.IsTrue(g.UseGoods(id)); Assert.AreEqual(xp0 + Js.Round(need * XP_PCT[3]), c.Xp, 1e-6);
            for (int i = 1; i < TUVI_DAY; i++) Assert.IsTrue(g.UseGoods(id));
            StringAssert.Contains("đủ", g.UseGoodsWhy(id)); Assert.AreEqual(2, c.Mats[id]);
            c.Epoch += 86400e3; Assert.IsNull(g.UseGoodsWhy(id), "sang ngày mới dùng tiếp được");
        }

        [Test]
        public void NgoDaoDanGioiHanTheoSoVien()
        {
            // Chủ dự án chốt 29/12/2026: Tiểu tối đa 100 viên, Đại tối đa 500 viên, Thiên không giới hạn (thay trần tổng 30 điểm cũ)
            var g = NewG(); var t = g.TL; double a0 = g.C.AttrPts;
            var dai = Give(g, NGO_DAI, 3, 1); Assert.IsTrue(g.UseGoods(dai));
            Assert.AreEqual(2, t.Ngo); Assert.AreEqual(1, t.NgoDai); Assert.AreEqual(a0 + 2, g.C.AttrPts); Assert.AreEqual(t.Pts + 2, g.TlAttrBonus(), "tẩy điểm, trùng sinh cộng lại cả phần Ngộ Đạo");
            StringAssert.Contains("1/500 viên Đại Ngộ Đạo Đan", g.NgoUsedLine(dai));
            // Tiểu: viên thứ 100 vẫn dùng được, viên thứ 101 thì không
            var tieu = Give(g, NGO_TIEU, 0, 2); t.NgoTieu = NGO_TIEU_MAX - 1; Assert.IsTrue(g.UseGoods(tieu));
            Assert.AreEqual(NGO_TIEU_MAX, t.NgoTieu); Assert.AreEqual(3, t.Ngo); Assert.AreEqual(a0 + 3, g.C.AttrPts);
            Assert.AreEqual("Đã dùng đủ 100 viên Tiểu Ngộ Đạo Đan.", g.UseGoodsWhy(tieu)); Assert.IsFalse(g.UseGoods(tieu));
            // Đại: đủ 500 viên thì thôi
            var dai2 = Give(g, NGO_DAI, 3, 1); t.NgoDai = NGO_DAI_MAX; Assert.AreEqual("Đã dùng đủ 500 viên Đại Ngộ Đạo Đan.", g.UseGoodsWhy(dai2));
            // Thiên: không giới hạn, tổng điểm vượt 30 cũ
            var thien = Give(g, NGO_THIEN, 3, 2); t.NgoThien = 10000; Assert.IsTrue(g.UseGoods(thien)); Assert.IsTrue(g.UseGoods(thien));
            Assert.AreEqual(9, t.Ngo); Assert.AreEqual(10002, t.NgoThien); Assert.AreEqual(a0 + 9, g.C.AttrPts);
            StringAssert.Contains("không giới hạn", Shops.UseLine(thien, false)); StringAssert.Contains("tối đa 100 viên Tiểu Ngộ Đạo Đan", Shops.UseLine(tieu, false));
            // Save cũ: điểm Ngộ Đạo cũ (tới 30) giữ nguyên, bộ đếm số viên đọc ra 0; trên 30 không còn bị kẹp
            t.Ngo = 48;
            var o = Newtonsoft.Json.Linq.JObject.Parse(SaveFile.Serialize(g.C)); var tl = (Newtonsoft.Json.Linq.JObject)o["theLuc"];
            Assert.AreEqual(100, (double)tl["ngoTieu"]); tl.Remove("ngoTieu"); tl.Remove("ngoDai"); tl.Remove("ngoThien");
            var u = new Game(SaveFile.Parse(o.ToString(), NOW), 3); u.Tick(0.05);
            Assert.AreEqual(48, u.TL.Ngo); Assert.AreEqual(0, u.TL.NgoTieu); Assert.AreEqual(0, u.TL.NgoDai); Assert.AreEqual(0, u.TL.NgoThien);
        }

        [Test]
        public void CayVaDanPhuongMoTheoCanh()
        {
            var g = NewG(); var t = g.TL; t.Lt = 1e7;
            StringAssert.Contains("Linh Vực", g.TlBuySeed("huyet_sam", 1)); StringAssert.Contains("Linh Vực", g.TlBuyRecipe("huyet_khi_dan"));
            StringAssert.Contains("Linh Vực", g.TlSow(t.Plots[0].Id, "huyet_sam")); StringAssert.Contains("Linh Vực", g.TlSetOrder(t.Plots[0].Id, "huyet_sam", 0));
            StringAssert.Contains("Thái Hư", g.TlBuyRecipe("tieu_ngo_dao_dan"));
            t.Lvl = 11; Assert.IsNull(g.TlBuySeed("huyet_sam", 2)); Assert.IsNull(g.TlBuyRecipe("huyet_khi_dan")); Assert.IsNull(g.TlSow(t.Plots[0].Id, "huyet_sam"));
            StringAssert.Contains("Động Thiên", g.TlBuyRecipe("kim_cot_dan"));
            foreach (var r in RECIPES)
            {
                Assert.IsNotNull(Crop(r.Main.Crop), r.Id); foreach (var o in r.Others) Assert.IsNotNull(Crop(o.Crop), r.Id);
                Assert.LessOrEqual(Crop(r.Main.Crop).MinLvl, r.MinLvl, $"{r.Id}: chủ dược mở trước hay cùng đan phương");
                foreach (var o in r.Others) Assert.LessOrEqual(Crop(o.Crop).MinLvl, r.MinLvl, $"{r.Id}: nguyên liệu phụ mở trước");
                Assert.LessOrEqual(r.Tier, CRAFT_MAX); if (r.Use == "stat") Assert.AreNotEqual(PillStatName(r.Stat), r.Stat, r.Id);
            }
        }

        [Test]
        public void TuViDanCucPhamTuTieuThienVaNgoDaoChiThanhKhiCuc()
        {
            var g = NewG(); var t = g.TL; t.Craft = CRAFT_MAX;
            Assert.AreEqual(0, g.TlOdds("tu_vi_dan", 3, "vo").quals[3], "chưa tới Tiểu Thiên thì không ra Cực phẩm");
            t.Lvl = 26; Assert.Greater(g.TlOdds("tu_vi_dan", 3, "vo").quals[3], 0.5);
            // Ngộ Đạo Đan: tỷ lệ = xác suất Cực phẩm × 5%; mẻ thành luôn là Cực phẩm
            t.Lvl = 46; t.Recipes.Add("tieu_ngo_dao_dan");
            double pc = 0; { var (_, q) = g.TlOdds("tu_vi_dan", 3, "vo"); pc = q[3]; }
            Assert.AreEqual(pc * 0.05 * 100, g.TlOdds("tieu_ngo_dao_dan", 3, "vo").rate, 1e-9);
            int ok = 0;
            for (int i = 0; i < 400; i++)
            {
                t.Store[HerbKey("ngo_dao_qua", 3)] = 1; t.Store[HerbKey("long_nha_qua", 0)] = 2; t.Store[HerbKey("kim_cot_thao", 0)] = 2;
                Assert.IsNull(g.TlBrewStart("tieu_ngo_dao_dan", 3, "vo"));
                if (t.Brew.Ok) { ok++; Assert.AreEqual(3, t.Brew.Qual); }
                Assert.IsNull(g.TlBrewCancel());
            }
            Assert.That(ok, Is.InRange(1, 40), "khoảng 400 × 66% × 5% ≈ 13 mẻ thành");
        }

        [Test]
        public void KhaiKhoangRaKhoangTheoCanh()
        {
            var g = NewG(); var t = g.TL; t.Lt = 1e6; g.TlRecruit(t.Candidates[0].Id); var d = t.Disciples[0]; d.Body = 80; d.Loyal = LOYAL_MAX;
            StringAssert.Contains("Sơ Khai", g.TlSetJob(d.Id, "khai"), "mỏ mở từ Sơ Khai");
            t.Lvl = MINE_LVL; Assert.IsNull(g.TlSetJob(d.Id, "khai"));
            Days(g, 41, SECONDS_PER_DAY);
            Assert.AreEqual("khai", d.Job); Assert.Greater(t.Store[OreKey("thanh_dong")], 10, "40 ngày đào được nhiều Thanh Đồng Khoáng");
            Assert.AreEqual(0, t.Store[OreKey("huyen_thiet")], "Sơ Khai chưa ra Huyền Thiết");
            t.Lvl = 11; d.Hurt = 0; Days(g, 60, SECONDS_PER_DAY);
            Assert.Greater(t.Store[OreKey("huyen_thiet")], 0); Assert.Greater(t.Store[OreKey("thanh_dong")], t.Store[OreKey("huyen_thiet")], "loại thấp dễ ra hơn");
            Assert.IsTrue(t.Log.Exists(l => l.Text.Contains("đào được")));
            Assert.Greater(SellPrice(OreKey("tu_kim")), 0); Assert.AreEqual("Đá Mất Ngủ", ItemName(OreKey("tu_kim"))); Assert.AreEqual("Tử Kim Khoáng", Ore("tu_kim").Alt);
        }

        [Test]
        public void LinhThuCoLucKemDaLong()
        {
            var g = NewG(); var t = g.TL; t.Lt = 1e6; g.TlBuyBeast("linh_ke"); g.TlBuyBeast("linh_ke");
            foreach (var b in t.Beasts) b.Age = Beast(b.Kind).Grow;
            Days(g, 60, SECONDS_PER_DAY, h => { h.TL.Trough = TROUGH_MAX; h.TlCollect(); });
            Assert.Greater(t.Store[GoodKey("linh_vu")], 5, "60 ngày hai con gà ra có lúc kèm Linh Vũ");
            Assert.Less(t.Store[GoodKey("linh_vu")], t.Store[GoodKey("ke_noan")], "da lông ít hơn sản vật");
        }

        [Test]
        public void CongHienTangTyLeRoiPhamChat()
        {
            var (r0, q0) = ForgeOdds(2, 0); Assert.AreEqual(FORGE_RATE, r0); CollectionAssert.AreEqual(new[] { 0.35, 0.35, 0.22, 0.08 }, q0);
            var (r1, q1) = ForgeOdds(2, 4000); Assert.AreEqual(100, r1); CollectionAssert.AreEqual(q0, q1, "4.000 điểm mới đủ tỷ lệ thành 100%");
            var (r2, q2) = ForgeOdds(2, 9000); Assert.AreEqual(100, r2);
            Assert.AreEqual(0, q2[0], 1e-9); Assert.AreEqual(0.55, q2[1], 1e-9); Assert.AreEqual(0.37, q2[2], 1e-9); Assert.AreEqual(0.08, q2[3], 1e-9);
            var (_, q3) = ForgeOdds(2, 1e7); CollectionAssert.AreEqual(q2, q3, "dời tối đa 50%");
            var (_, q4) = ForgeOdds(3, 1e7); Assert.AreEqual(0.01, q4[4], 1e-12, "Thần binh giữ tỷ lệ gốc");
            Assert.AreEqual(2, ForgeOdds(0, 0).quals.Length - 1 + 1, "Sơ Khai tới Tốt");
        }

        /// <summary>Đủ nguyên liệu cho n lượt chế ở lò t</summary>
        static void Stock(Game g, int tier, int n)
        {
            var t = g.TL; t.Lt = 1e7; g.C.Iron = 1e7;
            t.Store[OreKey(FORGES[tier].Ore)] = 20 * n; t.Store[GoodKey("loc_bi")] = 10 * n;
        }

        [Test]
        public void CheDoKhiPhuong()
        {
            var g = NewG(40); var t = g.TL; t.Lvl = 11; Stock(g, 1, 40);
            StringAssert.Contains("Phúc Địa", g.TlForgeWhy("armor", 2), "lò Tử Kim chưa mở");
            double iron = g.C.Iron, lt = t.Lt, ore = t.Store[OreKey("huyen_thiet")];
            Assert.IsNull(g.TlForgeStart("weapon", 1));
            Assert.AreEqual(iron - ForgeIron(1, 40), g.C.Iron); Assert.AreEqual(lt - ForgeLt(1, 40), t.Lt); Assert.AreEqual(ore - ForgeOreN(1, "weapon"), t.Store[OreKey("huyen_thiet")]);
            Assert.AreEqual(10 * 40, t.Store[GoodKey("loc_bi")], "vũ khí không cần da lông");
            StringAssert.Contains("đang chế", g.TlForgeWhy("armor", 1));
            int ok = 0, fail = 0;
            for (int i = 0; i < 30; i++)
            {
                if (t.Forge == null) Assert.IsNull(g.TlForgeStart(FORGE_SLOTS[i % FORGE_SLOTS.Length].slot, 1));
                var f = t.Forge; int bag0 = g.C.Bag.Count; double days = f.Days; var before = new HashSet<double>(g.C.Bag.ConvertAll(x => x.Id));
                Days(g, days, SECONDS_PER_DAY); Assert.IsNull(t.Forge, "xong đúng số ngày");
                if (f.Ok)
                {
                    ok++; var it = g.C.Bag.Find(x => !before.Contains(x.Id)); Assert.AreEqual(bag0 + 1, g.C.Bag.Count);
                    Assert.AreEqual(f.Slot, it.Slot); Assert.AreEqual(40, it.Lvl); Assert.LessOrEqual(it.Q, 2, "lò Huyền Thiết tới Hiếm"); Assert.AreEqual(f.Q, it.Q);
                    g.C.Bag.Remove(it);
                }
                else { fail++; Assert.AreEqual(bag0, g.C.Bag.Count); }
            }
            Assert.That(ok, Is.InRange(10, 28), "thành khoảng 60%"); Assert.Greater(fail, 0);
        }

        [Test]
        public void CheDoCongHienVaTuiDay()
        {
            var g = NewG(40); var t = g.TL; t.Lvl = 21; Stock(g, 2, 5);
            for (int i = 0; i < 7; i++) g.C.Bag.Add(Sim.Items.MakeItem(new Rng(90 + i), 9e6 + i, g.C.Sect, 60, 3));
            var ids = g.C.Bag.FindAll(x => x.Id >= 9e6).ConvertAll(x => x.Id);
            StringAssert.Contains("tối đa", g.TlForgeWhy("armor", 2, ids.GetRange(0, 6)));
            StringAssert.Contains("trùng", g.TlForgeWhy("armor", 2, new List<double> { ids[0], ids[0] }));
            double pts = g.TlGiftPts(ids.GetRange(0, 5)); Assert.AreEqual(5 * 60 * REFINE_Q[3], pts, 1e-9);
            Assert.IsNull(g.TlForgeStart("armor", 2, ids.GetRange(0, 5)));
            Assert.AreEqual(2, g.C.Bag.FindAll(x => x.Id >= 9e6).Count, "món cống hiến bị lấy đi");
            Assert.IsTrue(t.Forge.Ok, "12.000 điểm cống hiến: chắc thành");
            // Túi đầy lúc xong: món để ở Khí Phường, lấy ra khi có chỗ
            while (Chars.BagFree(g.C) > 0) g.C.Bag.Add(Sim.Items.MakeItem(new Rng(1), 9.5e6 + g.C.Bag.Count, g.C.Sect, 10, 0));
            Days(g, FORGES[2].Days, SECONDS_PER_DAY);
            Assert.AreEqual(1, t.Made.Count); Assert.GreaterOrEqual(t.Made[0].Q, 1, "dời 50%: không còn đồ Thường");
            StringAssert.Contains("đầy", g.TlTakeMade());
            // Lưu rồi nạp giữ đồ chờ lấy; phần Khí Phường dị dạng chỉ bỏ phần đó
            var h = new Game(SaveFile.Parse(SaveFile.Serialize(g.C), NOW), 3); h.Tick(0.05);
            Assert.AreEqual(1, h.TL.Made.Count); Assert.AreEqual(t.Made[0].Id, h.TL.Made[0].Id);
            var o = Newtonsoft.Json.Linq.JObject.Parse(SaveFile.Serialize(g.C)); var tl = (Newtonsoft.Json.Linq.JObject)o["theLuc"];
            tl["forge"] = "x"; ((Newtonsoft.Json.Linq.JArray)tl["made"]).Add(5);
            var u = new Game(SaveFile.Parse(o.ToString(), NOW), 3); u.Tick(0.05);
            Assert.IsNotNull(u.TL); Assert.IsNull(u.TL.Forge); Assert.AreEqual(1, u.TL.Made.Count);
            g.C.Bag.RemoveAt(0); Assert.IsNull(g.TlTakeMade()); Assert.AreEqual(0, t.Made.Count);
        }

        [Test]
        public void KhaiNgoVaThanThong()
        {
            var g = NewG(); var t = g.TL; Assert.AreEqual(0, t.Rolls);
            StringAssert.Contains("Hết lượt", g.TlKhaiNgoWhy());
            // Mua lượt bằng bản nguyên: 20.000 rồi gấp đôi trong cùng ngày thật, sang ngày mới về giá đầu
            t.Uy = 1e6; Assert.AreEqual(ROLL_PRICE, g.TlRollPrice()); Assert.IsNull(g.TlBuyRoll()); Assert.AreEqual(ROLL_PRICE * 2, g.TlRollPrice());
            Assert.AreEqual(1e6 - ROLL_PRICE, t.Uy); Assert.AreEqual(1, t.Rolls);
            g.C.Epoch += 86400e3; Assert.AreEqual(ROLL_PRICE, g.TlRollPrice());
            // Khai ngộ: lĩnh hội cấp 1 (tự vận khi còn ô), ra lại thì được mảnh
            t.Rolls = 300; var seen = new HashSet<string>();
            for (int i = 0; i < 300; i++) { Assert.IsNull(g.TlKhaiNgo(out var got, out _)); seen.Add(got); }
            Assert.AreEqual(THAN.Length, seen.Count, "300 lượt ra đủ 12 thần thông"); Assert.AreEqual(THAN_SLOTS, t.Slots.Count);
            foreach (var d in THAN) Assert.AreEqual(1, t.Than[d.Id]);
            double manh = 0; foreach (var d in THAN) manh += t.Manh[d.Id]; Assert.AreEqual(300 - THAN.Length, manh);
            // Lên cấp tốn 1 + n ÷ 5 mảnh; vận tối đa 4
            var id = THAN[0].Id; t.Manh[id] = 1000; for (int i = 1; i < THAN_MAX; i++) Assert.IsNull(g.TlThanUp(id));
            Assert.AreEqual(THAN_MAX, t.Than[id]); int total = 0; for (int n = 1; n < THAN_MAX; n++) total += ThanCost(n); Assert.AreEqual(1000 - total, t.Manh[id]);
            StringAssert.Contains("cấp", g.TlThanUpWhy(id));
            var off = Array.Find(THAN, d => !t.Slots.Contains(d.Id)).Id; StringAssert.Contains("cùng lúc", g.TlSlot(off, true));
            // Tác dụng: Kim Cương Thể cấp 40 vận thì giảm 8% sát thương nhận
            if (!t.Slots.Contains("kim_cuong")) { g.TlSlot(t.Slots[0], false); g.TlSlot("kim_cuong", true); }
            t.Than["kim_cuong"] = 40; g.Refresh(); Assert.AreEqual(0.08, g.Player.St.Dr, 1e-9);
            g.TlSlot("kim_cuong", false); Assert.AreEqual(0, g.Player.St.Dr);
            // Lên cảnh mới, luyện hóa Thần binh đều cho thêm lượt
            double r0 = t.Rolls; g.C.Bag.Add(Sim.Items.MakeItem(new Rng(5), 9.9e6, g.C.Sect, 40, 4)); Assert.IsNull(g.TlRefine(9.9e6)); Assert.AreEqual(r0 + 1, t.Rolls);
            t.Lvl = 5; t.Uy = 1e9; t.Lt = 1e9; g.C.Iron = 1e6; g.C.LsK = 1e4; Assert.IsNull(g.TlCoreUp()); Assert.AreEqual(r0 + 2, t.Rolls, "lên Sơ Khai được 1 lượt");
            // Lưu rồi nạp giữ cấp, mảnh, ô
            var h = new Game(SaveFile.Parse(SaveFile.Serialize(g.C), NOW), 3); h.Tick(0.05);
            Assert.AreEqual(THAN_MAX, h.TL.Than[id]); CollectionAssert.AreEqual(t.Slots, h.TL.Slots);
        }

        [Test]
        public void SaveCuDuocLuotKhaiNgoTheoCanh()
        {
            var g = NewG(); var o = Newtonsoft.Json.Linq.JObject.Parse(SaveFile.Serialize(g.C)); var tl = (Newtonsoft.Json.Linq.JObject)o["theLuc"];
            tl["v"] = 5; tl["lvl"] = 23; tl.Remove("than"); tl.Remove("rolls"); tl.Remove("seen"); tl["slots"] = "x";
            var h = new Game(SaveFile.Parse(o.ToString(), NOW), 3); h.Tick(0.05);
            Assert.AreEqual(RealmIdx(23), h.TL.Rolls, "mỗi cảnh đã lên một lượt"); Assert.IsFalse(h.TL.Seen); Assert.AreEqual(0, h.TL.Slots.Count);
        }

        [Test]
        public void ChonDoLamVatPhamMoc()
        {
            var g = NewG(40); var t = g.TL; t.Lvl = 10; t.Uy = 1e9; t.Lt = 1e9; g.C.Iron = 1e6; g.C.Mats["vo_ngan_thuy"] = 5;
            var cheap = Sim.Items.MakeItem(new Rng(1), 9.1e6, g.C.Sect, 30, 2); var dear = Sim.Items.MakeItem(new Rng(2), 9.2e6, g.C.Sect, 60, 2);
            g.C.Bag.Add(cheap); g.C.Bag.Add(dear);
            Assert.IsNull(g.TlCoreUp(new List<double> { dear.Id }));
            Assert.IsNull(g.C.Bag.Find(x => x.Id == dear.Id), "món chọn bị luyện hóa"); Assert.IsNotNull(g.C.Bag.Find(x => x.Id == cheap.Id), "món không chọn còn lại");
        }

        [Test]
        public void MonKhiPhuongNamTrongHangMau()
        {
            if (!Jx2Items.LoadDefault()) Assert.Ignore("chưa có Jx2Data/items.tsv");
            var g = NewG(42); var t = g.TL; t.Lvl = 36;
            foreach (var (slot, _) in FORGE_SLOTS)
            {
                var ids = new HashSet<string>(); foreach (var c in g.TlForgeCandidates(slot)) ids.Add(c.Id);
                Assert.Greater(ids.Count, 0, slot);
                for (int i = 0; i < 50; i++)
                {
                    Stock(g, 3, 1); t.Forge = null;
                    Assert.IsNull(g.TlForgeStart(slot, 3)); t.Forge.Ok = true; Days(g, t.Forge.Days, SECONDS_PER_DAY);
                    var it = g.C.Bag[g.C.Bag.Count - 1]; Assert.IsTrue(ids.Contains(it.T), $"{slot}: {it.T} không có trong hàng mẫu"); g.C.Bag.Remove(it);
                }
            }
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
        public void LinhThuAnLonRaSanVat()
        {
            var g = NewG(); var t = g.TL; t.Lt = 1000;
            Assert.IsNull(g.TlBuyBeast("linh_ke")); Assert.IsNull(g.TlBuyBeast("linh_ke"));
            StringAssert.Contains("chỉ nuôi được 2", g.TlBuyBeast("bach_loc"), "cấp 1 nuôi tối đa 2 con");
            Assert.AreEqual(920, t.Lt);
            StringAssert.Contains("hết", g.TlFillTrough(), "kho chưa có Thanh Linh Thảo");
            t.Store[HerbKey("thanh_linh_thao", 1)] = 5; t.Store[HerbKey("thanh_linh_thao", 0)] = 40;
            Assert.IsNull(g.TlFillTrough()); Assert.AreEqual(TROUGH_MAX, t.Trough);
            Assert.AreEqual(10, g.TlCount(HerbKey("thanh_linh_thao", 0)), "đổ bậc thấp trước"); Assert.AreEqual(5, g.TlCount(HerbKey("thanh_linh_thao", 1)));
            Days(g, 5, SECONDS_PER_DAY); var b = t.Beasts[0];
            Assert.AreEqual(5, b.Age); Assert.AreEqual(0, b.Ready, "vừa trưởng thành, chưa ra sản vật"); Assert.AreEqual(20, t.Trough, "hai con ăn 1 mỗi ngày");
            Days(g, 2, SECONDS_PER_DAY); Assert.AreEqual(1, b.Ready, "trưởng thành rồi cứ 2 ngày một trứng");
            Assert.IsNull(g.TlFillTrough());
            Days(g, 10, SECONDS_PER_DAY); Assert.AreEqual(READY_MAX, b.Ready, "chưa nhặt thì đầy 3 rồi ngừng");
            Assert.IsTrue(g.TlAttention(), "đầy sản vật thì báo");
            Assert.IsNull(g.TlCollect()); Assert.AreEqual(2 * READY_MAX, g.TlCount(GoodKey("ke_noan")));
            Assert.Greater(g.TlCount(GoodKey(FERT)), 0, "có Linh Phì"); StringAssert.Contains("Chưa có", g.TlCollect(), "nhặt hai lần chỉ tính một");
            // Hết máng: đói, ngày thứ 4 không ăn thì bỏ chuồng
            t.Trough = 0; t.Store.Delete(HerbKey("thanh_linh_thao", 0)); t.Store.Delete(HerbKey("thanh_linh_thao", 1));
            Days(g, 3, SECONDS_PER_DAY); Assert.AreEqual(2, t.Beasts.Count); Assert.AreEqual(3, b.Hungry); Assert.IsTrue(g.TlAttention());
            Days(g, 1, SECONDS_PER_DAY); Assert.AreEqual(0, t.Beasts.Count, "đói 4 ngày liền thì bỏ chuồng, mất hẳn");
        }

        [Test]
        public void ChanNuoiVaBanLinhThu()
        {
            var g = NewG(); var t = g.TL; t.Lt = 1e5;
            g.TlRecruit(t.Candidates[0].Id); var d = t.Disciples[0]; g.TlSetJob(d.Id, "nuoi");
            g.TlBuyBeast("bach_loc"); t.Store[HerbKey("thanh_linh_thao", 0)] = 300;
            Days(g, 40, SECONDS_PER_DAY);
            Assert.AreEqual(0, t.Beasts[0].Hungry, "đệ tử chăn nuôi đổ máng mỗi ngày");
            Assert.GreaterOrEqual(g.TlCount(GoodKey("loc_nhung")), 4, "nhặt Lộc Nhung về kho");
            Assert.Greater(g.TlCount(GoodKey(FERT)), 0);
            var b = t.Beasts[0]; Assert.AreEqual(150, g.TlBeastPrice(b)); double lt = t.Lt;
            Assert.IsNull(g.TlSellBeast(b.Id)); Assert.AreEqual(lt + 150, t.Lt); Assert.AreEqual(0, t.Beasts.Count);
            g.TlBuyBeast("linh_ke"); Assert.AreEqual(0, g.TlBeastPrice(t.Beasts[0]), "con non không bán được, chỉ thả đi");
        }

        [Test]
        public void BonLinhPhiCayLonGapDoi()
        {
            var g = NewG(); var t = g.TL; var p = t.Plots[0]; var q = t.Plots[1];
            g.TlSow(p.Id, "truc_co_qua"); g.TlSow(q.Id, "truc_co_qua"); t.Lt = 1e5;
            StringAssert.Contains("hết Linh Phì", g.TlFertilize(p.Id));
            t.Store[GoodKey(FERT)] = 2; Assert.IsNull(g.TlFertilize(p.Id)); StringAssert.Contains("còn phì", g.TlFertilize(p.Id), "bón hai lần chỉ tính một");
            Days(g, 5, SECONDS_PER_DAY, x => { foreach (var o in x.TL.Plots) if (o.State == "sick") x.TlCure(o.Id); });
            Assert.AreEqual(0, p.Fert); Assert.Greater(p.Age, q.Age, "ô bón phì lớn nhanh hơn");
            StringAssert.Contains("Ô trống", g.TlFertilize(t.Plots[2].Id));
        }

        [Test]
        public void DanDuocCongTyLeVaDiemPham()
        {
            var g = NewG(); var t = g.TL;
            Assert.AreEqual(68, g.TlOdds("hoi_khi_dan", 0, "van", "loc_nhung").rate, "Lộc Nhung +8%");
            Assert.Less(g.TlOdds("hoi_khi_dan", 0, "van", "ke_noan").quals[0], g.TlOdds("hoi_khi_dan", 0, "van").quals[0], "Linh Kê Noãn +10 điểm phẩm");
            t.Store[HerbKey("thanh_linh_thao", 0)] = 3;
            StringAssert.Contains("hết Linh Kê Noãn", g.TlBrewWhy("hoi_khi_dan", 0, "van", "ke_noan"));
            StringAssert.Contains("không làm dẫn dược", g.TlBrewWhy("hoi_khi_dan", 0, "van", "linh_phi"));
            t.Store[GoodKey("ke_noan")] = 1; Assert.IsNull(g.TlBrewStart("hoi_khi_dan", 0, "van", "ke_noan"));
            Assert.AreEqual(0, g.TlCount(GoodKey("ke_noan"))); Assert.AreEqual("ke_noan", t.Brew.Extra);
        }

        [Test]
        public void UyThacGiaoHangTuChoiQuaHan()
        {
            var g = NewG(); var t = g.TL;
            Assert.AreEqual(1, t.Orders.Count, "mở Thế Lực có sẵn một đơn");
            foreach (var l in t.Orders[0].Lines) Assert.IsTrue(l.Kind == "herb" && l.Item != "truc_co_qua" || l.Kind == "pill" && l.Item == "hoi_khi_dan", "chỉ đòi thứ làm ra được");
            Days(g, 6, SECONDS_PER_DAY);
            Assert.AreEqual(ORDER_SLOTS, t.Orders.Count, "cứ 2 ngày thêm một đơn tới đủ 3");
            var o = t.Orders[0]; StringAssert.Contains("Thiếu", g.TlOrderWhy(o.Id));
            foreach (var l in o.Lines) t.Store[OrderKey(l.Kind, l.Item, (int)l.Min + (l.Kind == "sv" ? 0 : 1))] = l.N;
            double lt = t.Lt, uy = t.Uy; Assert.IsTrue(g.TlAttention(), "đơn giao được thì báo");
            Assert.IsNull(g.TlOrderDo(o.Id)); Assert.AreEqual(lt + o.Lt, t.Lt); Assert.AreEqual(uy + o.Uy, t.Uy);
            Assert.GreaterOrEqual(o.Uy, ORDER_BN_K); Assert.LessOrEqual(o.Uy, ORDER_BN_K * ORDER_UY_MAX); Assert.IsNotNull(g.TlOrderDo(o.Id), "giao hai lần chỉ tính một");
            Assert.IsNull(g.TlOrderDecline(t.Orders[0].Id)); Assert.AreEqual(1, t.Orders.Count);
            Days(g, 1, SECONDS_PER_DAY); Assert.AreEqual(1, t.Orders.Count, "giao, từ chối xong vẫn chờ đủ 2 ngày");
            var last = t.Orders[0]; Days(g, last.Due - t.Day + 1, SECONDS_PER_DAY);
            Assert.IsFalse(t.Orders.Contains(last), "quá hạn thì bỏ");
        }

        [Test]
        public void UyThacSanVatChiKhiDangNuoi()
        {
            var g = NewG(); var t = g.TL; t.Lt = 1e5;
            bool sv = false;
            Days(g, 200, SECONDS_PER_DAY, x => { foreach (var o in new List<TlOrder>(x.TL.Orders)) { if (o.Lines.Exists(l => l.Kind == "sv")) sv = true; x.TlOrderDecline(o.Id); } });
            Assert.IsFalse(sv, "chưa nuôi linh thú thì không có đơn đòi sản vật");
            g.TlBuyBeast("linh_ke"); bool egg = false;
            Days(g, 300, SECONDS_PER_DAY, x =>
            {
                x.TL.Trough = TROUGH_MAX;
                foreach (var o in new List<TlOrder>(x.TL.Orders)) { if (o.Lines.Exists(l => l.Item == "ke_noan")) egg = true; x.TlOrderDecline(o.Id); }
            });
            Assert.IsTrue(egg, "nuôi Linh Kê thì có đơn đòi Linh Kê Noãn");
        }

        /* ---------- Linh thú Giao hàng tự giao đơn ủy thác (chủ dự án chốt 30/12/2026) ---------- */

        /// <summary>
        /// Đảo có một linh thú làm Giao hàng (chăm chỉ đầy, không thương, không nghỉ), một đơn cố định cần 5 Thanh Linh Thảo từ bậc 1 (hạn 10
        /// ngày) thay đơn ngẫu nhiên lúc mở, không có đơn mới, tự cho ăn tắt
        /// </summary>
        static (Game g, TlDisciple d, TlOrder o) GiaoSetup()
        {
            var g = NewG(); var t = g.TL; t.Lt = 1e6; t.AutoFeed = false; g.TlRecruit(t.Candidates[0].Id);
            var d = t.Disciples[0]; d.Job = "giao"; d.NextJob = null; d.Loyal = LOYAL_MAX; d.Hurt = 0; d.Rest = 0;
            d.Kind = "chuot"; d.Lvl = 1; // không hợp loài, chưa có kỹ năng: số thưởng như giao tay
            t.Orders.Clear(); t.OrderNext = 1e6;
            var o = new TlOrder { Id = t.NextId++, From = ORDER_FROM[0], Lt = 77, Uy = 40, Due = t.Day + 10, Lines = new List<TlOrderLine> { new TlOrderLine { Kind = "herb", Item = "thanh_linh_thao", Min = 1, N = 5 } } };
            t.Orders.Add(o);
            return (g, d, o);
        }

        [Test]
        public void GiaoHangKyNangVaLoaiHop()
        {
            // Câu bong bóng xoay vòng câu chính và ba câu dự phòng theo id và ngày, không dùng bộ sinh số
            var lines = new HashSet<string>(); for (int day = 0; day < 8; day++) lines.Add(TalkWork("giao", 5, day));
            Assert.AreEqual(4, lines.Count); Assert.AreEqual(TalkWork("trong"), TalkWork("trong", 5, 3));
            // Hổ Mọc Cánh hợp Giao hàng, không còn hợp Canh gác
            Assert.AreEqual("giao", Kind("ho").Job); Assert.AreEqual("gac", Kind("meo").Job);
            Assert.IsNotNull(FitNote("giao")); Assert.IsNull(FitNote("gac"));

            // Hổ làm Giao hàng: đơn nó giao thêm 9% nguyên khí, bản nguyên không đổi; hổ Canh gác không còn hợp
            {
                var (g, d, o) = GiaoSetup(); var t = g.TL; d.Kind = "ho"; t.Store[HerbKey("thanh_linh_thao", 1)] = 5;
                Assert.IsTrue(Game.TlFit(d)); double lt = t.Lt, uy = t.Uy, gain = g.TlOrderUy(o);
                Days(g, 1, SECONDS_PER_DAY);
                Assert.AreEqual(lt - WAGE + Math.Floor(77 * (1 + FIT_GIVE)), t.Lt, 1e-9); Assert.AreEqual(uy + gain, t.Uy, 1e-9);
                d.Job = "gac"; Assert.IsFalse(Game.TlFit(d), "hổ Canh gác mất cộng theo loài");
            }
            // giao10 + hợp loài: nguyên khí cộng thẳng 19%; bản nguyên cộng thẳng 10% với phần của Bến, làm tròn một lần
            {
                var (g, d, o) = GiaoSetup(); var t = g.TL; d.Kind = "ho"; d.Lvl = 10; t.Toa["ben"] = 4; t.Store[HerbKey("thanh_linh_thao", 1)] = 5;
                double lt = t.Lt, uy = t.Uy, k = (g.TlToaLvl("ben") - 1) * TOA_ORDER_UY;
                Days(g, 1, SECONDS_PER_DAY);
                Assert.AreEqual(lt - WAGE + Math.Floor(77 * (1 + PERK_GIVE_K + FIT_GIVE)), t.Lt, 1e-9);
                Assert.AreEqual(uy + Math.Floor(40 * (1 + k + PERK_GIVE_K)), t.Uy, 1e-9);
            }
            // Giao tay không được giao10, giao20 (kể cả khi có con Giao hàng cấp 20)
            {
                var (g, d, o) = GiaoSetup(); var t = g.TL; d.Lvl = 20; t.AutoGive = false;
                t.Store[HerbKey("thanh_linh_thao", 1)] = 4;
                Assert.IsNotNull(g.TlOrderWhy(o.Id), "giao tay thiếu 1 thì không giao");
                t.Store[HerbKey("thanh_linh_thao", 1)] = 5; double lt = t.Lt, uy = t.Uy, gain = g.TlOrderUy(o);
                Assert.IsNull(g.TlOrderDo(o.Id)); Assert.AreEqual(lt + 77, t.Lt, 1e-9, "giao tay không thêm 10%"); Assert.AreEqual(uy + gain, t.Uy, 1e-9);
            }
            // giao20: món đòi từ 3 trở lên thiếu 1 vẫn giao, thưởng đủ, lấy hết số đang có; món đòi 2 thiếu 1 thì không
            {
                var (g, d, o) = GiaoSetup(); var t = g.TL; d.Lvl = 20; t.Store[HerbKey("thanh_linh_thao", 1)] = 4;
                double lt = t.Lt; Days(g, 1, SECONDS_PER_DAY);
                Assert.IsFalse(t.Orders.Contains(o), "thiếu 1 trên 5 vẫn giao"); Assert.AreEqual(0, g.TlCount(HerbKey("thanh_linh_thao", 1)));
                Assert.AreEqual(lt - WAGE + Math.Floor(77 * (1 + PERK_GIVE_K)), t.Lt, 1e-9, "thưởng đủ (cấp 20 có cả giao10)");
                var o2 = new TlOrder { Id = t.NextId++, From = ORDER_FROM[0], Lt = 10, Uy = 5, Due = t.Day + 10, Lines = new List<TlOrderLine> { new TlOrderLine { Kind = "herb", Item = "thanh_linh_thao", Min = 1, N = 2 } } };
                t.Orders.Add(o2); t.Store[HerbKey("thanh_linh_thao", 1)] = 1; Days(g, 1, SECONDS_PER_DAY);
                Assert.IsTrue(t.Orders.Contains(o2), "món đòi 2 thiếu 1 thì không giao");
            }
            // giao5: đơn mới treo thêm 3 ngày; giao15: đơn mới cách 1 ngày thay vì 2
            {
                var (g, d, o) = GiaoSetup(); var t = g.TL; t.Orders.Clear(); t.OrderNext = t.Day + 1; d.Lvl = 4;
                Days(g, 1, SECONDS_PER_DAY); Assert.AreEqual(1, t.Orders.Count, "có đơn mới");
                var a = t.Orders[0]; double due0 = a.Due - t.Day; Assert.LessOrEqual(due0, ORDER_DUE_MAX); Assert.AreEqual(t.Day + ORDER_GAP, t.OrderNext, "chưa có giao15");
                t.Orders.Clear(); d.Lvl = 15; t.OrderNext = t.Day + 1; Days(g, 1, SECONDS_PER_DAY);
                var b = t.Orders[0]; Assert.GreaterOrEqual(b.Due - t.Day, ORDER_DUE_MIN + PERK_DUE_ADD, "giao5: hạn thêm 3 ngày");
                Assert.AreEqual(t.Day + PERK_ORDER_GAP, t.OrderNext, "giao15: đơn mới sau 1 ngày");
            }
        }

        [Test]
        public void GiaoHangTuGiaoDonKhoDuHang()
        {
            Assert.AreEqual("Giao hàng", Job("giao").Name); Assert.AreEqual(4, PerksOf("giao").Count, "bốn kỹ năng duyệt 30/12/2026");
            Assert.IsNull(JobStat("giao"), "chưa luyện chỉ số nào"); Assert.AreEqual("Hàng dễ vỡ. Tim ta cũng thế.", TalkWork("giao"));
            var (g, d, o) = GiaoSetup(); var t = g.TL; t.Toa["ben"] = 4;
            Assert.IsTrue(t.AutoGive, "Tiểu Thế Giới mới: tự giao bật");
            // Bậc 0 không đủ chuẩn; lấy từ bậc thấp nhất được nhận: 3 ở bậc 1, rồi 2 ở bậc 2
            t.Store[HerbKey("thanh_linh_thao", 0)] = 10; t.Store[HerbKey("thanh_linh_thao", 1)] = 3; t.Store[HerbKey("thanh_linh_thao", 2)] = 4;
            Assert.IsNull(g.TlAutoGiveWhy()); Assert.AreSame(d, g.TlCourier());
            double lt = t.Lt, uy = t.Uy, gain = g.TlOrderUy(o); double exp = d.LvExp;
            Assert.Greater(gain, o.Uy, "Bến cấp 4 cộng bản nguyên như giao tay");
            Days(g, 1, SECONDS_PER_DAY);
            Assert.IsFalse(t.Orders.Contains(o), "đơn đã giao");
            Assert.AreEqual(10, g.TlCount(HerbKey("thanh_linh_thao", 0))); Assert.AreEqual(0, g.TlCount(HerbKey("thanh_linh_thao", 1)));
            Assert.AreEqual(2, g.TlCount(HerbKey("thanh_linh_thao", 2)));
            Assert.AreEqual(lt - WAGE + o.Lt, t.Lt, "nguyên khí của đơn (trừ lương ngày)"); Assert.AreEqual(uy + gain, t.Uy, "bản nguyên như giao tay");
            Assert.IsTrue(t.Log.Exists(l => l.Text.StartsWith($"{d.Name} giao xong đơn của {o.From}: ")), "nhật ký ghi tên linh thú, người đặt");
            Assert.Greater(d.LvExp, exp, "làm Giao hàng vẫn có kinh nghiệm như việc khác");

            // Cùng đơn, cùng kho mà giao tay: nhận đúng như linh thú giao
            var (h, _, ho) = GiaoSetup(); var ht = h.TL; ht.Toa["ben"] = 4;
            ht.Store[HerbKey("thanh_linh_thao", 0)] = 10; ht.Store[HerbKey("thanh_linh_thao", 1)] = 3; ht.Store[HerbKey("thanh_linh_thao", 2)] = 4;
            double hlt = ht.Lt, huy = ht.Uy; Assert.IsNull(h.TlOrderDo(ho.Id));
            Assert.AreEqual(hlt + ho.Lt, ht.Lt); Assert.AreEqual(huy + gain, ht.Uy); Assert.AreEqual(2, h.TlCount(HerbKey("thanh_linh_thao", 2)));
        }

        [Test]
        public void GiaoHangTinhHangVuaVaoKhoTrongNgay()
        {
            // Linh thú trồng trọt thu ô chín trong ngày, linh thú Giao hàng giao luôn đơn cần thứ vừa thu
            var (g, d, o) = GiaoSetup(); var t = g.TL;
            o.Lines[0].Min = 0; o.Lines[0].N = 1;
            g.TlRecruit(t.Candidates[0].Id); var f = t.Disciples[1]; f.Job = "trong"; f.NextJob = null; f.Loyal = LOYAL_MAX; f.Hurt = 0; f.Rest = 0;
            var p = t.Plots[0]; p.State = "ripe"; p.Crop = "thanh_linh_thao"; p.Age = Crop("thanh_linh_thao").Ripe; p.OrderGrade = 0; p.OrderCrop = null;
            Assert.AreEqual(0, g.TlLineHave(o.Lines[0]));
            Days(g, 1, SECONDS_PER_DAY);
            Assert.IsFalse(t.Orders.Contains(o), "hàng thu trong ngày được tính");
        }

        [Test]
        public void GiaoHangKhongGiaoKhiTatHayKhongLamDuoc()
        {
            void Full(Game x) { x.TL.Store[HerbKey("thanh_linh_thao", 1)] = 5; }
            // Công tắc tắt
            { var (g, _, o) = GiaoSetup(); Full(g); g.TlSetAutoGive(false); Assert.IsFalse(g.TL.AutoGive); StringAssert.Contains("tắt", g.TlAutoGiveWhy());
              Days(g, 1, SECONDS_PER_DAY); Assert.IsTrue(g.TL.Orders.Contains(o)); Assert.AreEqual(5, g.TlCount(HerbKey("thanh_linh_thao", 1))); }
            // Không có linh thú Giao hàng
            { var (g, d, o) = GiaoSetup(); Full(g); d.Job = "nghi"; StringAssert.Contains("Chưa có linh thú", g.TlAutoGiveWhy()); Assert.IsNull(g.TlCourier());
              Days(g, 1, SECONDS_PER_DAY); Assert.IsTrue(g.TL.Orders.Contains(o)); Assert.AreEqual(5, g.TlCount(HerbKey("thanh_linh_thao", 1))); }
            // Bị thương, nghỉ phép, lười: hôm đó không làm việc nên không giao
            foreach (var st in new[] { "hurt", "rest", "lazy" })
            {
                var (g, d, o) = GiaoSetup(); Full(g);
                if (st == "hurt") d.Hurt = 3; else if (st == "rest") d.Rest = 2; else d.Loyal = 0;
                Assert.IsNotNull(g.TlAutoGiveWhy(), st); Assert.IsNull(g.TlCourier(), st);
                Days(g, 1, SECONDS_PER_DAY);
                Assert.IsTrue(g.TL.Orders.Contains(o), "không giao khi " + st); Assert.AreEqual(5, g.TlCount(HerbKey("thanh_linh_thao", 1)), st);
            }
            // Giao việc hôm nay thì từ ngày sau mới làm: ngày đầu đã giao (việc mới có hiệu lực đầu ngày)
            { var (g, d, o) = GiaoSetup(); Full(g); d.Job = "nghi"; Assert.IsNull(g.TlSetJob(d.Id, "giao")); Assert.AreSame(d, g.TlCourier(), "việc từ mai cũng tính");
              Days(g, 1, SECONDS_PER_DAY); Assert.IsFalse(g.TL.Orders.Contains(o)); }
        }

        [Test]
        public void GiaoHangKhoThieuHangGiuDon()
        {
            var (g, _, o) = GiaoSetup(); var t = g.TL;
            t.Store[HerbKey("thanh_linh_thao", 0)] = 20; t.Store[HerbKey("thanh_linh_thao", 3)] = 4;
            double lt = t.Lt, uy = t.Uy;
            Days(g, 1, SECONDS_PER_DAY);
            Assert.IsTrue(t.Orders.Contains(o), "thiếu hàng đủ chuẩn thì giữ đơn"); Assert.AreEqual(1, o.Lines.Count); Assert.AreEqual(5, o.Lines[0].N);
            Assert.AreEqual(20, g.TlCount(HerbKey("thanh_linh_thao", 0))); Assert.AreEqual(4, g.TlCount(HerbKey("thanh_linh_thao", 3)));
            Assert.AreEqual(lt - WAGE, t.Lt); Assert.AreEqual(uy, t.Uy);
            Assert.IsFalse(t.Log.Exists(l => l.Text.Contains("giao xong")));
        }

        [Test]
        public void GiaoHangKhongGieoSoCuaDao()
        {
            // Hai đảo giống hệt nhau, một bên tự giao, một bên tắt: sau một ngày bộ sinh số riêng của đảo ở cùng trạng thái
            var (a, _, _) = GiaoSetup(); var (b, _, _) = GiaoSetup();
            foreach (var x in new[] { a, b }) x.TL.Store[HerbKey("thanh_linh_thao", 1)] = 5;
            b.TlSetAutoGive(false); Assert.AreEqual(a.TL.Rng, b.TL.Rng);
            Days(a, 1, SECONDS_PER_DAY); Days(b, 1, SECONDS_PER_DAY);
            Assert.AreEqual(0, a.TL.Orders.Count); Assert.AreEqual(1, b.TL.Orders.Count);
            Assert.AreEqual(b.TL.Rng, a.TL.Rng, "bước giao không rút số");
        }

        [Test]
        public void SaveCongTacTuGiaoDon()
        {
            // Save bản trước (9) chưa có công tắc: nạp lên là bật
            var g = NewG(); var t = g.TL; t.V = 9; t.AutoGive = false;
            var h = new Game(SaveFile.Parse(SaveFile.Serialize(g.C), NOW), 3); h.Tick(0.05);
            Assert.AreEqual(STATE_V, h.TL.V); Assert.IsTrue(h.TL.AutoGive, "save cũ: tự giao bật");
            var o = Newtonsoft.Json.Linq.JObject.Parse(SaveFile.Serialize(g.C)); var tl = (Newtonsoft.Json.Linq.JObject)o["theLuc"]; tl.Remove("autoGive");
            h = new Game(SaveFile.Parse(o.ToString(), NOW), 3); h.Tick(0.05); Assert.IsTrue(h.TL.AutoGive, "save cũ thiếu trường: bật");
            // Save mới: ghi, đọc lại giữ trạng thái công tắc
            foreach (var on in new[] { false, true })
            {
                var x = NewG(); x.TlSetAutoGive(on); StringAssert.Contains("\"autoGive\":" + (on ? "true" : "false"), SaveFile.Serialize(x.C));
                var y = new Game(SaveFile.Parse(SaveFile.Serialize(x.C), NOW), 3); y.Tick(0.05);
                Assert.AreEqual(on, y.TL.AutoGive); Assert.AreEqual(STATE_V, y.TL.V);
            }
            // Dị dạng: về bật, không bỏ cả khối Tiểu Thế Giới
            var z = NewG(); z.TL.Lt = 4321; z.TlSetAutoGive(false);
            var oz = Newtonsoft.Json.Linq.JObject.Parse(SaveFile.Serialize(z.C)); ((Newtonsoft.Json.Linq.JObject)oz["theLuc"])["autoGive"] = "abc";
            var w = new Game(SaveFile.Parse(oz.ToString(), NOW), 3); w.Tick(0.05);
            Assert.AreEqual(4321, w.TL.Lt, "giữ khối"); Assert.IsTrue(w.TL.AutoGive);
        }

        [Test]
        public void TayNgheVaDanThuong()
        {
            var g = NewG(); var t = g.TL; t.Lt = 1e5;
            var c = t.Candidates[0]; Assert.That(c.Pot, Is.InRange(Math.Max(c.Root, Math.Max(c.Wit, c.Body)) + POT_MIN, 100));
            g.TlRecruit(c.Id); var d = t.Disciples[0]; d.Body = 40; d.Pot = 43; g.TlSetJob(d.Id, "gac");
            Days(g, 1, SECONDS_PER_DAY); Assert.AreEqual(1, d.Exp, "ngày đầu làm canh gác được 1 điểm luyện thể lực");
            Days(g, PracticeNeed(40) - 1, SECONDS_PER_DAY); Assert.AreEqual(41, d.Body, "đủ 5 + 40 ÷ 10 = 9 điểm thì thể lực +1");
            Days(g, 40, SECONDS_PER_DAY); Assert.AreEqual(43, d.Body, "không vượt tiềm năng");
            var tu = PillKey("tu_linh_dan", 2); t.Store[tu] = 1; StringAssert.Contains("chạm tiềm năng", g.TlGiftMore(d, "tu_linh_dan", 2, false));
            var tc = PillKey("truc_co_dan", 0); t.Store[tc] = 1; Assert.IsNull(g.TlGift(d.Id, tc)); Assert.AreEqual(48, d.Pot, "Trúc Cơ Đan tiềm năng +5");
            Days(g, 5, SECONDS_PER_DAY); double body = d.Body;
            Assert.IsNull(g.TlGift(d.Id, tu)); Assert.AreEqual(Math.Min(d.Pot, body + 2), d.Body, "Tụ Linh Đan Thượng phẩm thể lực +2");
            // Phụ luyện chỉ luyện ngộ tính ngày lò đang luyện
            g.TlSetJob(d.Id, "phu"); Days(g, 1, SECONDS_PER_DAY); d.Exp = 0; Days(g, 3, SECONDS_PER_DAY); Assert.AreEqual(0, d.Exp, "lò trống thì phụ luyện không lên tay nghề");
        }

        [Test]
        public void ThoiTietDoiNhipLonVaSauBenh()
        {
            double sum = 0; foreach (var w in WEATHERS) sum += w.P; Assert.AreEqual(1, sum, 1e-9, "xác suất thời tiết cộng lại bằng 1");
            var g = NewG(); var t = g.TL; Assert.AreEqual("nang", t.Weather, "mở Thế Lực trời nắng ráo");
            var seen = new HashSet<string>(); Days(g, 400, SECONDS_PER_DAY, x => seen.Add(x.TL.Weather));
            Assert.AreEqual(WEATHERS.Length, seen.Count, "400 ngày gặp đủ các kiểu thời tiết");
            // Nắng hạn: ô có đệ tử trồng trọt chăm vẫn lớn, ô khác đứng tuổi; linh vũ thêm 1 ngày tuổi
            var h = NewG(); var u = h.TL; u.Lt = 1e5; h.TlRecruit(u.Candidates[0].Id); u.Disciples[0].Job = "trong";
            var a = u.Plots[0]; h.TlSow(a.Id, "truc_co_qua");
            u.Weather = "han"; u.Secs = SECONDS_PER_DAY - 0.01; h.Tick(0.05);
            Assert.AreEqual(1, a.Age, "nắng hạn: ô có đệ tử trồng trọt chăm (ô 1 tới 4) vẫn lớn");
            var k = NewG(); var v = k.TL; var c = v.Plots[0]; k.TlSow(c.Id, "truc_co_qua");
            v.Weather = "han"; v.Secs = SECONDS_PER_DAY - 0.01; k.Tick(0.05); Assert.AreEqual(0, c.Age, "nắng hạn, không ai tưới thì cây đứng tuổi");
            if (c.State == "sick") k.TlCure(c.Id);
            v.Weather = "linh_vu"; v.Secs = SECONDS_PER_DAY - 0.01; k.Tick(0.05); Assert.AreEqual(2, c.Age, "linh vũ: 1 + 1 ngày tuổi");
        }

        [Test]
        public void ThuongNhanDuPhuong()
        {
            var g = NewG(); var t = g.TL; t.Lt = 1e5;
            Assert.IsNull(t.Merchant); StringAssert.Contains("không có", g.TlMerchantWhy(0));
            Days(g, MERCHANT_FIRST, SECONDS_PER_DAY);
            Assert.IsNotNull(t.Merchant, "ghé sau MERCHANT_FIRST ngày"); Assert.AreEqual(t.Day + MERCHANT_STAY, t.Merchant.Until);
            Assert.That(t.Merchant.Offers.Count, Is.InRange(1, MERCHANT_OFFERS));
            for (int i = 0; i < t.Merchant.Offers.Count; i++)
            {
                var o = t.Merchant.Offers[i]; Assert.Greater(o.Price, 0); Assert.GreaterOrEqual(o.N, 1);
                double lt = t.Lt, n = o.N;
                if (o.Kind == "buy")
                {
                    StringAssert.Contains("Kho chỉ có", g.TlMerchantWhy(i)); t.Store[TlOfferKey(o)] = n;
                    Assert.IsNull(g.TlMerchantDeal(i, n)); Assert.AreEqual(lt + o.Price * n, t.Lt); Assert.AreEqual(0, g.TlCount(TlOfferKey(o)));
                }
                else { Assert.IsNull(g.TlMerchantDeal(i, 1)); Assert.AreEqual(lt - o.Price, t.Lt); }
                Assert.IsNotNull(g.TlMerchantWhy(i, o.N + 1), "không mua bán quá số còn lại");
            }
            Days(g, MERCHANT_STAY, SECONDS_PER_DAY); Assert.IsNull(t.Merchant, "ở đủ ngày thì đi");
            Assert.That(t.MerchantNext - t.Day, Is.InRange(MERCHANT_GAP_MIN, MERCHANT_GAP_MAX));
        }

        static string TlOfferKey(TlOffer o) => o.Kind == "buy" ? (Crop(o.Item) != null ? HerbKey(o.Item, (int)o.Min) : PillKey(o.Item, (int)o.Min)) : null;

        [Test]
        public void ThuongNhanMuaBanDungLoai()
        {
            // Thử đủ loại món qua nhiều lần ghé: hạt vào kho, linh thú vào chuồng, đan phương học được, thu mua lấy hàng trong kho
            var g = NewG(); var t = g.TL; t.Lt = 1e6; var kinds = new HashSet<string>();
            for (int day = 0; day < 600 && kinds.Count < 4; day++)
            {
                if (t.Merchant != null)
                    for (int i = 0; i < t.Merchant.Offers.Count; i++)
                    {
                        var o = t.Merchant.Offers[i]; if (o.N < 1) continue;
                        if (o.Kind == "buy") t.Store[TlOfferKey(o)] = 1;
                        int beasts = t.Beasts.Count; bool learned = t.Recipes.Contains(o.Item); double seeds = g.TlCount(SeedKey(o.Item));
                        if (g.TlMerchantDeal(i, 1) != null) continue;
                        kinds.Add(o.Kind);
                        if (o.Kind == "seed") Assert.AreEqual(seeds + 1, g.TlCount(SeedKey(o.Item)));
                        if (o.Kind == "beast") Assert.AreEqual(beasts + 1, t.Beasts.Count);
                        if (o.Kind == "recipe") Assert.IsTrue(!learned && t.Recipes.Contains(o.Item));
                        if (o.Kind == "buy") Assert.AreEqual(0, g.TlCount(TlOfferKey(o)));
                        foreach (var b in t.Beasts) b.Hungry = 0;
                    }
                t.Trough = TROUGH_MAX; t.Secs = SECONDS_PER_DAY - 0.01; g.Tick(0.05);
            }
            Assert.AreEqual(4, kinds.Count, "gặp đủ bốn loại món");
        }

        [Test]
        public void TamNguyenDeTu()
        {
            var g = NewG(); var t = g.TL; t.Lt = 1e5; t.AutoFeed = false; g.TlRecruit(t.Candidates[0].Id); var d = t.Disciples[0]; d.Job = "gac";
            int wishes = 0;
            Days(g, 300, SECONDS_PER_DAY, x => { if (d.Wish != null) { wishes++; if (x.TlWishDo(d.Id) != null) x.TlWishDecline(d.Id); } });
            Assert.Greater(wishes, 3, "300 ngày có vài tâm nguyện (4% mỗi ngày, cách nhau ít nhất 10 ngày)");
            // Đáp ứng từng loại
            d.Loyal = 50; d.Wish = "tien"; d.WishN = 20; d.WishDue = t.Day + 5; double lt = t.Lt;
            Assert.IsNull(g.TlWishDo(d.Id)); Assert.AreEqual(lt - 20, t.Lt); Assert.AreEqual(60, d.Loyal); Assert.IsNotNull(g.TlWishDo(d.Id), "đáp ứng hai lần chỉ tính một");
            d.Wish = "dan"; d.WishItem = "hoi_khi_dan"; d.WishDue = t.Day + 5; StringAssert.Contains("Kho không có", g.TlWishWhy(d.Id));
            t.Store[PillKey("hoi_khi_dan", 2)] = 1; t.Store[PillKey("hoi_khi_dan", 0)] = 1;
            Assert.IsNull(g.TlWishDo(d.Id)); Assert.AreEqual(0, g.TlCount(PillKey("hoi_khi_dan", 0)), "đưa viên phẩm thấp nhất"); Assert.AreEqual(1, g.TlCount(PillKey("hoi_khi_dan", 2)));
            d.Wish = "viec"; d.WishItem = "nuoi"; d.WishDue = t.Day + 5; Assert.IsNull(g.TlWishDo(d.Id)); Assert.AreEqual("nuoi", d.NextJob, "đổi việc từ ngày sau");
            d.Wish = "nghi"; d.WishDue = t.Day + 5; Assert.IsNull(g.TlWishDo(d.Id)); Assert.AreEqual(WISH_REST, d.Rest);
            Days(g, 1, SECONDS_PER_DAY); Assert.AreEqual(WISH_REST - 1, d.Rest, "nghỉ phép không làm việc"); Assert.AreEqual(0, d.Exp, "nghỉ phép không luyện tay nghề");
            // Từ chối, quá hạn
            d.Loyal = 50; d.Wish = "tien"; d.WishN = 10; Assert.IsNull(g.TlWishDecline(d.Id)); Assert.AreEqual(47, d.Loyal); Assert.IsNull(d.Wish);
            d.Wish = "tien"; d.WishN = 10; d.WishDue = t.Day; Assert.IsTrue(g.TlAttention(), "có tâm nguyện thì báo");
            d.Paid = 0; Days(g, 1, SECONDS_PER_DAY); Assert.IsNull(d.Wish); Assert.AreEqual(47 - WISH_EXPIRE, d.Loyal, "quá hạn thì chăm chỉ −6");
        }

        [Test]
        public void SaveBanMotChuaCoLinhThuUyThac()
        {
            var g = NewG(); var t = g.TL; g.TlRecruit(t.Candidates[0].Id);
            var js = SaveFile.Serialize(g.C);
            var o = Newtonsoft.Json.Linq.JObject.Parse(js); var tl = (Newtonsoft.Json.Linq.JObject)o["theLuc"];
            tl.Remove("beasts"); tl.Remove("orders"); tl.Remove("trough"); tl["v"] = 1;
            foreach (var x in (Newtonsoft.Json.Linq.JArray)tl["disciples"]) { ((Newtonsoft.Json.Linq.JObject)x).Remove("pot"); ((Newtonsoft.Json.Linq.JObject)x).Remove("exp"); }
            var h = new Game(SaveFile.Parse(o.ToString(), NOW), 3); h.Tick(0.05);
            Assert.AreEqual(STATE_V, h.TL.V); Assert.IsNotNull(h.TL.Beasts); Assert.IsNotNull(h.TL.Orders);
            var d = h.TL.Disciples[0]; Assert.AreEqual(Math.Min(100, Math.Max(d.Root, Math.Max(d.Wit, d.Body)) + 20), d.Pot, "save cũ: tiềm năng = chỉ số cao nhất + 20");
            Assert.IsFalse(h.TL.Log.Exists(l => l.Text.Contains("không hợp lệ")), "thiếu trường của bản mới không phải dữ liệu sai");
        }

        [Test]
        public void SaveCuChuaCoTheLuc()
        {
            var g = NewG(5); var js = SaveFile.Serialize(g.C); StringAssert.DoesNotContain("theLuc\":{", js);
            var c = SaveFile.Parse(js, NOW); c.Lvl = 30; var h = new Game(c, 3); h.Tick(0.05);
            Assert.IsNotNull(h.TL, "save cũ từ cấp 10 trở lên nhận khởi đầu ngay khi nạp");
        }

        /* ---------- Nâng cấp từng tòa, ruộng 60 ô, cỡ đảo (tieu-the-gioi.md mục 11, chủ dự án duyệt 28/12/2026) ---------- */

        [Test]
        public void NangToaTheoCanhMatNgayMoiLucMotToa()
        {
            var g = NewG(40); var t = g.TL; t.AutoFeed = false;
            CollectionAssert.AreEqual(new[] { "ruong", "suc", "to", "dan", "khi", "mo", "kho", "ben" }, Array.ConvertAll(TOA, d => d.Id));
            foreach (var d in TOA) Assert.AreEqual(1, g.TlToaLvl(d.Id), "khởi đầu mọi tòa cấp 1");
            Assert.AreEqual(1, g.TlToaCap()); StringAssert.Contains("cảnh", g.TlToaUpWhy("ruong"), "Hỗn Độn: tòa chưa lên quá cấp 1");
            StringAssert.Contains("mở khi", g.TlToaUpWhy("mo"), "Mỏ mở cùng mỏ linh khoáng");
            t.Lvl = 6; Assert.AreEqual(2, g.TlToaCap());
            var cost = g.TlToaCost("ruong");
            Assert.AreEqual("lt", cost[0].Kind); Assert.AreEqual(740, cost[0].N, "nguyên khí 50 × 6^1,5 làm tròn lên hàng chục");
            Assert.AreEqual("iron", cost[1].Kind); Assert.AreEqual(200, cost[1].N);
            Assert.AreEqual("ore", cost[2].Kind); Assert.AreEqual("thanh_dong", cost[2].Id); Assert.AreEqual(4, cost[2].N);
            Assert.AreEqual("herb", cost[3].Kind); Assert.AreEqual("thanh_linh_thao", cost[3].Id); Assert.AreEqual(10, cost[3].N);
            StringAssert.Contains("nguyên khí", g.TlToaUpWhy("ruong"));
            t.Lt = 1e6; g.C.Iron = 1e5; t.Store[OreKey("thanh_dong")] = 100; t.Store[HerbKey("thanh_linh_thao", 0)] = 4; t.Store[HerbKey("thanh_linh_thao", 2)] = 10;
            Assert.IsNull(g.TlToaUp("ruong"));
            Assert.AreEqual(1e6 - 740, t.Lt); Assert.AreEqual(1e5 - 200, g.C.Iron); Assert.AreEqual(96, g.TlCount(OreKey("thanh_dong")));
            Assert.AreEqual(0, g.TlCount(HerbKey("thanh_linh_thao", 0)), "dược liệu bậc thấp trước"); Assert.AreEqual(4, g.TlCount(HerbKey("thanh_linh_thao", 2)));
            Assert.AreEqual(1, g.TlToaLvl("ruong"), "đang nâng thì khu chạy ở cấp cũ"); Assert.AreEqual(1, g.TlToaDaysLeft("ruong"));
            StringAssert.Contains("một tòa", g.TlToaUpWhy("kho")); Assert.IsNotNull(g.TlToaUp("ruong"), "đang nâng thì bấm lại không tính");
            Days(g, 1, SECONDS_PER_DAY);
            Assert.AreEqual(2, g.TlToaLvl("ruong"), "nâng cấp 1 mất 1 ngày"); Assert.IsNull(t.Build);
            Assert.IsTrue(t.Log.Exists(l => l.Text.Contains("Linh điền lên cấp 2")));
            StringAssert.Contains("cảnh", g.TlToaUpWhy("ruong"), "cấp 2 chạm trần Sơ Khai");
            // Cấp 2 lên 3 mất 2 ngày, tốn Huyền Thiết
            t.Lvl = 11; var c2 = g.TlToaCost("ruong"); Assert.AreEqual("huyen_thiet", c2[2].Id); Assert.AreEqual(8, c2[2].N); Assert.AreEqual(2, g.TlToaDaysNeed("ruong"));
            t.Store[OreKey("huyen_thiet")] = 8; t.Store[HerbKey("thanh_linh_thao", 0)] = 20; Assert.IsNull(g.TlToaUp("ruong"));
            Days(g, 1, SECONDS_PER_DAY); Assert.AreEqual(2, g.TlToaLvl("ruong")); Days(g, 1, SECONDS_PER_DAY); Assert.AreEqual(3, g.TlToaLvl("ruong"));
            // Mỏ không có vật riêng mà tốn khoáng gấp đôi; Bến tốn linh thạch khóa; khoáng theo lò cao nhất mở ở cảnh đích
            var cm = ToaCost("mo", 1); Assert.AreEqual(3, cm.Length); Assert.AreEqual(8, cm[2].N);
            var cb = ToaCost("ben", 2); Assert.AreEqual("lsk", cb[3].Kind); Assert.AreEqual(40, cb[3].N);
            Assert.AreEqual(6630, ToaCost("kho", 5)[0].N); Assert.AreEqual(20960, ToaCost("kho", 11)[0].N);
            Assert.AreEqual("tu_kim", ToaCost("kho", 4)[2].Id); Assert.AreEqual("tu_kim", ToaCost("kho", 6)[2].Id); Assert.AreEqual("thien_than", ToaCost("kho", 7)[2].Id);
            t.Lvl = 60; t.Toa["kho"] = TOA_MAX; StringAssert.Contains("cao nhất", g.TlToaUpWhy("kho")); Assert.AreEqual(0, g.TlToaCost("kho").Length);
        }

        [Test]
        public void DangToaRuongVaCoDaoTheoCanh()
        {
            var dang = new[] { 1, 1, 1, 1, 2, 2, 2, 2, 3, 3, 3, 3 };
            for (int i = 1; i <= TOA_MAX; i++) Assert.AreEqual(dang[i - 1], ToaDang(i), "dáng ở cấp " + i);
            for (int lv = 1; lv <= CORE_MAX; lv++) Assert.AreEqual(lv <= 5 ? 1 : lv <= 40 ? 2 : 3, IsleSize(lv), "cỡ đảo ở Lõi " + lv);
            CollectionAssert.AreEqual(new[] { 4, 8, 12, 16, 20, 24, 30, 36, 42, 48, 54, 60 }, Array.ConvertAll(REALMS, r => r.Plots));
            Assert.AreEqual(36, Realm(40).Plots, "hết cảnh 8 không quá 36 ô (map cỡ 2 có 36 vị trí)");
            foreach (var d in TOA) Assert.AreEqual(d.Id, ToaOfTranh(d.Tranh).Id);
            var g = NewG(); g.TL.Lvl = 31; Assert.AreEqual(2, g.TlCoDao());
            var h = new Game(SaveFile.Parse(SaveFile.Serialize(g.C), NOW), 3); h.Tick(0.05);
            Assert.AreEqual(30, h.TL.Plots.Count, "save ở Trung Thiên có thêm luống ngay khi nạp");
            h.TL.Toa["dan"] = 9; Assert.AreEqual(3, h.TlToaDang("dan")); Assert.AreEqual(1, h.TlToaDang("kho"));
        }

        [Test]
        public void SaveCuLoQuyDoiCapDanPhong()
        {
            double r1 = NewG().TlOdds("hoi_khi_dan", 0, "van").rate;
            foreach (var (lo, cap, plus) in new[] { (1, 1, 0.0), (2, 4, 6.0), (3, 6, 10.0) })
            {
                var g = NewG(); var o = Newtonsoft.Json.Linq.JObject.Parse(SaveFile.Serialize(g.C)); var tl = (Newtonsoft.Json.Linq.JObject)o["theLuc"];
                tl["v"] = 8; tl.Remove("toa"); tl.Remove("build"); tl["furnace"] = lo;
                var h = new Game(SaveFile.Parse(o.ToString(), NOW), 3); h.Tick(0.05);
                Assert.AreEqual(STATE_V, h.TL.V); Assert.AreEqual(cap, h.TlToaLvl("dan"), "lò " + lo);
                foreach (var d in TOA) if (d.Id != "dan") Assert.AreEqual(1, h.TlToaLvl(d.Id));
                Assert.AreEqual(r1 + plus, h.TlOdds("hoi_khi_dan", 0, "van").rate, 1e-9, "tỷ lệ thành không kém lò cũ");
                Assert.GreaterOrEqual(plus, FURNACES[lo - 1].Bonus);
                Assert.IsFalse(h.TL.Log.Exists(l => l.Text.Contains("không hợp lệ")), "thiếu trường của bản mới không phải dữ liệu sai");
                // Cao hơn trần cảnh thì giữ, chỉ chặn nâng tiếp; nút nâng lò cũ nay nâng Đan phòng
                if (lo == 3) { StringAssert.Contains("cảnh", h.TlToaUpWhy("dan")); Assert.AreEqual(h.TlToaUpWhy("dan"), h.TlUpgradeFurnace()); }
            }
        }

        [Test]
        public void HieuQuaCapToa()
        {
            var g = NewG(40); var t = g.TL; t.Lvl = 60; t.Lt = 1e6; t.AutoFeed = false;
            // Đan phòng +2 điểm mỗi cấp, Khí Phường +1 điểm
            double r1 = g.TlOdds("hoi_khi_dan", 0, "van").rate; t.Toa["dan"] = 4; Assert.AreEqual(r1 + 6, g.TlOdds("hoi_khi_dan", 0, "van").rate, 1e-9);
            var (f1, q1) = g.TlForgeOdds(2, 4000); Assert.AreEqual(FORGE_RATE, g.TlForgeOdds(2, 0).rate);
            t.Toa["khi"] = 12; Assert.AreEqual(FORGE_RATE + 11, g.TlForgeOdds(2, 0).rate);
            var (f12, q12) = g.TlForgeOdds(2, 4000); Assert.AreEqual(100, f1); Assert.AreEqual(100, f12); Assert.Less(q12[0], q1[0], "cấp cao thì cống hiến dư sang dời phẩm chất");
            // Bến: 3 đơn, thêm 1 ở cấp 4, 8, 12; bản nguyên giao đơn +3% mỗi cấp
            Assert.AreEqual(ORDER_SLOTS, g.TlOrderSlots());
            foreach (var (lv, n) in new[] { (4, 4), (7, 4), (8, 5), (12, 6) }) { t.Toa["ben"] = lv; Assert.AreEqual(n, g.TlOrderSlots(), "Bến cấp " + lv); }
            Assert.AreEqual(133, g.TlOrderUy(new TlOrder { Uy = 100 })); t.Toa["ben"] = 1; Assert.AreEqual(105, g.TlOrderUy(new TlOrder { Uy = 105 }));
            // Kho: giá bán, bản nguyên luyện hóa +2% mỗi cấp, làm tròn trên tổng
            var k = PillKey("hoi_khi_dan", 2); double p = SellPrice(k), v = Game.TlRefineStoreValue(k);
            Assert.AreEqual(p * 10, g.TlSellGain(k, 10)); Assert.AreEqual(v * 10, g.TlRefineStoreGain(k, 10));
            t.Toa["kho"] = 12; Assert.AreEqual(Math.Floor(p * 10 * 1.22), g.TlSellGain(k, 10)); Assert.AreEqual(Math.Floor(v * 10 * 1.22), g.TlRefineStoreGain(k, 10));
            t.Store[k] = 20; double lt0 = t.Lt, uy0 = t.Uy;
            Assert.IsNull(g.TlSell(k, 10)); Assert.AreEqual(lt0 + Math.Floor(p * 10 * 1.22), t.Lt);
            Assert.IsNull(g.TlRefineStore(k, 10)); Assert.AreEqual(uy0 + Math.Floor(v * 10 * 1.22), t.Uy);
            // Tổ Linh Thú cấp 12: chăm chỉ mất 0,4 − 0,02 × 11 = 0,18 mỗi ngày làm, kinh nghiệm ×1,55
            g.TlRecruit(t.Candidates[0].Id); var d = t.Disciples[0];
            d.Kind = "gau"; d.Job = "gac"; d.NextJob = null; d.Loyal = 50; d.Lvl = 1; d.LvExp = 0; d.Hurt = 0; d.Rest = 0; d.Trip = 0; d.Wish = null;
            t.Toa["to"] = 12; Days(g, 1, SECONDS_PER_DAY);
            Assert.AreEqual(50 - (DILIGENT_WORK - TOA_DILIGENT * 11), d.Loyal, 1e-9); Assert.AreEqual(1.55, d.LvExp, 1e-9);
        }

        [Test]
        public void SaveCapToaDiDangChiBoPhanDo()
        {
            var g = NewG(); var t = g.TL; t.Toa["kho"] = 3; t.Build = new TlBuild { Toa = "suc", To = 2, Days = 1 };
            var o = Newtonsoft.Json.Linq.JObject.Parse(SaveFile.Serialize(g.C)); var tl = (Newtonsoft.Json.Linq.JObject)o["theLuc"];
            var h = new Game(SaveFile.Parse(o.ToString(), NOW), 3); h.Tick(0.05);
            Assert.AreEqual(3, h.TlToaLvl("kho")); Assert.AreEqual("suc", h.TL.Build.Toa); Assert.AreEqual(1, h.TL.Build.Days);
            Days(h, 1, SECONDS_PER_DAY); Assert.AreEqual(2, h.TlToaLvl("suc"), "lượt nâng lưu giữa chừng vẫn xong");
            tl["toa"]["kho"] = "x"; tl["toa"]["la"] = 5; tl["build"] = "hỏng";
            h = new Game(SaveFile.Parse(o.ToString(), NOW), 3); h.Tick(0.05);
            Assert.IsNotNull(h.TL, "phần mới dị dạng không làm mất cả khối"); Assert.AreEqual(t.Lt, h.TL.Lt);
            Assert.AreEqual(1, h.TlToaLvl("kho")); Assert.IsNull(h.TL.Build); Assert.IsFalse(h.TL.Toa.Has("la"));
            tl["toa"] = "hỏng"; tl["build"] = new Newtonsoft.Json.Linq.JObject { ["toa"] = "kho", ["to"] = 99, ["days"] = -5 };
            h = new Game(SaveFile.Parse(o.ToString(), NOW), 3); h.Tick(0.05);
            Assert.IsNotNull(h.TL); foreach (var d in TOA) Assert.AreEqual(1, h.TlToaLvl(d.Id));
            Assert.AreEqual(2, h.TL.Build.To, "cấp đích luôn là cấp kế"); Assert.AreEqual(0, h.TL.Build.Days);
        }

        [Test]
        public void DongHieuQuaToaTruocSau()
        {
            foreach (var d in TOA) { Assert.Greater(ToaLines(d.Id, 1).Length, 0, d.Id); Assert.AreEqual(ToaLines(d.Id, 1).Length, ToaLines(d.Id, 12).Length); }
            Assert.AreEqual("+22%", ToaLines("ruong", 12)[0].value); Assert.AreEqual("−44%", ToaLines("ruong", 12)[1].value);
            Assert.AreEqual("57%", ToaLines("suc", 12)[1].value); Assert.AreEqual("35%", ToaLines("suc", 1)[1].value);
            Assert.AreEqual("+55%", ToaLines("to", 12)[0].value); Assert.AreEqual("0,18", ToaLines("to", 12)[1].value); Assert.AreEqual("0,4", ToaLines("to", 1)[1].value);
            Assert.AreEqual("+22 điểm", ToaLines("dan", 12)[0].value); Assert.AreEqual("71%", ToaLines("khi", 12)[0].value);
            Assert.AreEqual("6", ToaLines("ben", 12)[0].value); Assert.AreEqual("3", ToaLines("ben", 1)[0].value); Assert.AreEqual("+33%", ToaLines("ben", 12)[1].value);
        }
    }
}
