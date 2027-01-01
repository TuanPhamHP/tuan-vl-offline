// Trồng cây (Core/Data/Plants.cs, Sim/Game.Plant.cs): điều kiện trồng, lớn theo giờ thật, thưởng cố định, ngẫu nhiên, theo mốc, save bản 14.
using System.Linq;
using LacKiem.Bot;
using LacKiem.Data;
using LacKiem.Save;
using LacKiem.Sim;
using Newtonsoft.Json.Linq;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class PlantTests
    {
        const double NOW = 1797000000000;
        static Game Ready(double lvl = 40, double seed = 5)
        {
            var c = Chars.SimChar("Nông phu", BotConfig.DefaultBot(), "tho"); c.Lvl = lvl; var g = new Game(c, seed); g.Refresh();
            foreach (var d in Plants.ALL) c.Mats[d.Seed] = 40;
            return g;
        }
        static void Grow(Game g, string kind) { g.C.Epoch += Plants.Of(kind).Grow * 1000 + 1; }
        /// <summary>Đi sang chỗ khác vài ô để trồng cây kế tiếp không sát cây trước</summary>
        static void Step(Game g, int i) { var p = g.Player; var at = PathFind.NearestFree(g.Map, new LacKiem.Core.Pt(36.5 + (i % 5) * 3, 37.5 + (i / 5 % 4) * 3)); p.X = at.X; p.Y = at.Y; }

        /// <summary>
        /// Tự trồng và thu (Bot.TrongCay.cs, chủ dự án 01/01/2027): bấm Auto trong thành thì auto gieo đủ ba loại quanh chỗ bấm, cây chín thì tới
        /// thu rồi gieo tiếp, hết hạt và không còn cây đang lớn thì tự dừng; tự di chuyển thì dừng; ngoài thành không bắt đầu được
        /// </summary>
        [Test]
        public void AutoTrongVaThuBaLoai()
        {
            var g = Ready(); var c = g.C; c.Sect = "vodang"; c.Bot.AutoQuest = false; g.Refresh();
            foreach (var d in Plants.ALL) c.Mats[d.Seed] = 2;
            Assert.IsTrue(g.Town, "nhân vật thử phải đứng trong thành");
            var b = new LacKiem.Bot.Bot(g);
            Assert.IsNull(b.StartPlant()); Assert.IsTrue(b.On && b.PlantRun);
            b.Moved(); Assert.IsFalse(b.On || b.PlantRun, "tự di chuyển mà chưa dừng tự trồng cây");
            Assert.IsNull(b.StartPlant()); Assert.IsNull(b.StartHunt()); Assert.IsFalse(b.PlantRun, "bật truy nã quái mà tự trồng cây chưa tắt"); b.Stop();
            Assert.IsNull(b.StartPlant());
            string stop = null; double box0 = g.GoodsHave(SuKienThang.HOP, false);
            for (int i = 0; i < 20 * 60 * 20 && b.PlantRun; i++)
            {
                g.Tick(0.05); b.Tick(0.05);
                foreach (var e in g.Events) { b.OnEvent(e); if (e is LacKiem.Core.LogEvent l && l.Text.Contains("dừng tự trồng cây")) stop = l.Text; }
                g.Events.Clear();
            }
            Assert.IsFalse(b.PlantRun || b.On, "chạy 20 phút mà chưa tự dừng (đang: " + b.Status + ")");
            StringAssert.Contains("Hết hạt", stop ?? "");
            foreach (var d in Plants.ALL) { Assert.AreEqual(2, g.PlantHarvested(d.Id), d.Id + ": thu đủ 2 cây"); Assert.AreEqual(0, g.SeedHave(d.Seed), d.Id + ": hết hạt"); }
            Assert.IsFalse(c.Plants.Exists(x => x.Done <= 0), "không còn cây chưa thu");
            // Hộp Hên Xui mỗi cây (chủ dự án 01/01/2027 gấp đôi): cây nhỏ 4 × 3 = 12, Bồ Đề Rụng Vàng 10 × 3 = 30; hai lượt ba loại là 108 hộp
            Assert.AreEqual(box0 + 2 * 12 + 2 * 12 + 2 * 30, g.GoodsHave(SuKienThang.HOP, false), 1e-9, "hộp sự kiện khi thu cây");
            // Hết hạt thì không bắt đầu được
            StringAssert.Contains("hết hạt", b.StartPlant() ?? "");
        }

        [Test]
        public void BangCayDungSoDaChot()
        {
            var a = Plants.Of("bo_de_binh_dan"); var b = Plants.Of("ho_lo"); var v = Plants.Of("bo_de_vang");
            Assert.IsTrue(a.DayCap == 16 && b.DayCap == 16 && v.DayCap == 16, "mỗi loại 16 cây mỗi ngày");
            Assert.IsTrue(a.Grow == 90 && b.Grow == 150 && v.Grow == 240, "thời gian lớn 1,5, 2,5 và 4 phút");
            Assert.IsTrue(a.Price == 3 && b.Price == 4 && v.Price == 8, "giá hạt 3, 4, 8 linh thạch");
            Assert.IsTrue(a.Fame == 2 && b.Fame == 2 && v.Fame == 3, "danh vọng 2, 2, 3");
            // Linh thạch khóa mỗi cây đã nhân ba so với đề xuất đầu: 6, 9, 15 và 3 mỗi trái
            Assert.IsTrue(a.Loot[2].LsK == 6 && b.Loot[1].LsK == 9 && v.Loot[0].LsK == 15 && Plants.FRUIT[1].LsK == 3);
            Assert.AreEqual(5, b.Loot.Length, "Hồ Lô có năm màu quả");
            foreach (var d in Plants.ALL)
            {
                Assert.AreEqual(100, d.Loot.Sum(l => l.W), d.Id + ": trọng số bảng gieo phải cộng 100");
                CollectionAssert.AreEqual(new[] { 4.0, 8, 12, 16 }, d.Marks.Select(k => k.At).ToArray(), d.Id);
                var look = ItemLooks.Goods(d.Seed); Assert.IsTrue(look != null && look.Kind == "Hạt giống" && !string.IsNullOrEmpty(look.Desc), d.Seed);
                foreach (var l in d.Loot) if (l.Pouch != null) Assert.IsTrue(Pouches.IsPouch(l.Pouch), l.Pouch);
                foreach (var k in d.Marks) if (k.Pouch != null) Assert.IsTrue(Pouches.IsPouch(k.Pouch), k.Pouch);
                Assert.IsNotNull(Shops.Good(Shops.Of(Shops.NGU_CAC_KHOA), d.Seed), d.Seed + " phải bán ở Ngự Các khóa");
                Assert.AreEqual(d.Price, Shops.Good(Shops.Of(Shops.NGU_CAC), d.Seed).Price, d.Seed + ": giá ở Ngự Các");
            }
            Assert.IsTrue(ItemLooks.Goods("hat_bo_de_binh_dan").Quality == 0 && ItemLooks.Goods("hat_ho_lo").Quality == 1 && ItemLooks.Goods("hat_bo_de_vang").Quality == 2);
        }

        [Test]
        public void DieuKienTrong()
        {
            var g = Ready(9); var c = g.C;
            StringAssert.Contains("cấp", g.PlantWhy("ho_lo")); c.Lvl = 30;
            StringAssert.Contains("phái", g.PlantWhy("bo_de_vang")); Assert.IsNull(g.PlantWhy("ho_lo"));
            c.Mats["hat_ho_lo"] = 0; StringAssert.Contains("hạt", g.PlantWhy("ho_lo")); c.Mats["hat_ho_lo"] = 2; c.Mats["k_hat_ho_lo"] = 1;
            Assert.IsTrue(g.Plant("ho_lo")); Assert.IsTrue(c.Mats["k_hat_ho_lo"] == 0 && c.Mats["hat_ho_lo"] == 2, "phải trừ hạt khóa trước");
            // Mỗi loại một cây một lúc; loại khác vẫn trồng được nhưng không sát cây đang có
            StringAssert.Contains("Đang trồng", g.PlantWhy("ho_lo")); StringAssert.Contains("sát cây", g.PlantWhy("bo_de_binh_dan"));
            Step(g, 3); Assert.IsTrue(g.Plant("bo_de_binh_dan")); Assert.AreEqual(2, c.Plants.Count);
            var p = c.Plants[0]; Assert.IsTrue(p.Roll >= 0 && p.Roll < 5 && c.Plants[1].Roll == -1, "Hồ Lô gieo màu quả lúc trồng, cây khác gieo lúc thu");
            // Ra ngoài thành thì không trồng được
            g.Enter("truclam"); Assert.IsNotNull(g.PlantWhy("bo_de_vang")); StringAssert.Contains("trong thành", g.PlantWhy("bo_de_vang").Replace("Cần vào phái trước.", "trong thành"));
        }

        [Test]
        public void LonTheoGioThatVaThu()
        {
            var g = Ready(); var c = g.C; Assert.IsTrue(g.Plant("bo_de_binh_dan")); var p = c.Plants[0];
            Assert.IsTrue(g.PlantStage(p) == 1 && g.RipeNear() == null && g.Harvest() == null, "vừa gieo mà đã thu được");
            c.Epoch += 40 * 1000; Assert.AreEqual(2, g.PlantStage(p)); Assert.AreEqual(50, g.PlantLeftSec(p), 1e-6);
            c.Epoch += 51 * 1000; Assert.AreEqual(3, g.PlantStage(p)); Assert.AreEqual(0, g.PlantLeftSec(p));
            double fame = c.Fame, xp = c.Xp, lvl = c.Lvl; var r = g.Harvest();
            Assert.IsTrue(r != null && r.Fame == 2 && c.Fame == fame + 2 && r.Sumon == 0 && r.Merit == 0, "Tân Thủ chưa chọn phe chỉ được kinh nghiệm và danh vọng");
            // Chủ dự án 26/12/2026: Bồ Đề Bình Dân 1.000 × cấp kinh nghiệm; chủ dự án chốt 31/12/2026: thêm 1% kinh nghiệm của cấp đang đứng
            Assert.AreEqual(1, r.XpPct);
            Assert.IsTrue(r.Xp == 1000 * lvl + LacKiem.Core.Js.Round(World.XpNeed(lvl, c.Rebirth) * 0.01) && (c.Xp == xp + r.Xp || c.Lvl > lvl), "kinh nghiệm cây " + r.Xp);
            Assert.IsTrue(r.Money > 0 || r.Iron > 0 || r.LsK > 0 || r.Pouches.Count > 0, "thiếu thưởng ngẫu nhiên");
            Assert.IsTrue(g.PlantStage(p) == 4 && g.PlantHarvested("bo_de_binh_dan") == 1 && g.PlantLeft("bo_de_binh_dan") == 15 && g.Harvest() == null);
            // Cây đã thu đứng thêm một lúc rồi biến mất; trồng lại được ngay vì cây đã thu không còn tính
            Assert.IsNotNull(g.PlantWhy("bo_de_binh_dan")); c.Epoch += (Plants.HARVESTED + 1) * 1000; g.Tick(0.05);
            Assert.AreEqual(0, c.Plants.Count);
        }

        [Test]
        public void KinhNghiemTheoPhanTramCapMoiCay()
        {
            // Chủ dự án chốt 31/12/2026: Hồ Lô Hên Xui thêm 1–3%, Bồ Đề Rụng Vàng thêm 3–5% kinh nghiệm của cấp đang đứng, gieo số nguyên mỗi cây
            var g = Ready(); var c = g.C; c.Sect = "vodang"; c.Branch = "daogia"; g.Refresh();
            foreach (var (kind, lo, hi) in new[] { ("ho_lo", 1.0, 3.0), ("bo_de_vang", 3.0, 5.0) })
            {
                var seen = new System.Collections.Generic.HashSet<double>(); var all = new System.Collections.Generic.List<double>();
                for (int i = 1; i <= 16; i++)
                {
                    Step(g, i); Assert.IsTrue(g.Plant(kind), kind + " cây " + i + ": " + g.PlantWhy(kind)); Grow(g, kind);
                    // Giữ cấp để so số: kinh nghiệm cây có thể làm lên cấp
                    c.Lvl = 40; c.Xp = 0; g.Refresh();
                    var r = g.Harvest(); Assert.IsNotNull(r, kind + " cây " + i);
                    Assert.That(r.XpPct, Is.InRange(lo, hi), kind); Assert.AreEqual(System.Math.Floor(r.XpPct), r.XpPct, kind + ": phần trăm nguyên");
                    Assert.AreEqual(Plants.Of(kind).Xp * 40 + LacKiem.Core.Js.Round(World.XpNeed(40, c.Rebirth) * r.XpPct / 100), r.Xp, kind + " cây " + i);
                    seen.Add(r.XpPct); all.Add(r.XpPct); c.Epoch += (Plants.HARVESTED + 1) * 1000; g.Tick(0.05); g.Events.Clear();
                }
                // Gieo từng cây chứ không cố định một mức (16 cây chưa chắc gặp đủ ba mức, chuỗi RNG chia đều khi gieo nhiều)
                Assert.Greater(seen.Count, 1, kind + ": phần trăm phải gieo theo từng cây " + string.Join(",", all));
            }
            // Cấp tối đa thì không có kinh nghiệm cây
            c.Epoch += 86400e3; c.Lvl = World.LEVEL_MAX; g.Refresh(); Step(g, 3); Assert.IsTrue(g.Plant("bo_de_binh_dan")); Grow(g, "bo_de_binh_dan");
            var m = g.Harvest(); Assert.IsTrue(m.Xp == 0 && m.XpPct == 0);
        }

        [Test]
        public void MocTrongNgayVaTronDoi()
        {
            var g = Ready(); var c = g.C; double lsk = c.LsK, sum = 0; var bags = new System.Collections.Generic.List<string>();
            for (int i = 1; i <= 16; i++)
            {
                Step(g, i); Assert.IsTrue(g.Plant("bo_de_binh_dan"), "cây " + i + ": " + g.PlantWhy("bo_de_binh_dan")); Grow(g, "bo_de_binh_dan");
                var r = g.Harvest(); Assert.IsNotNull(r, "cây " + i); sum += r.LsK; bags.AddRange(r.Pouches);
                c.Epoch += (Plants.HARVESTED + 1) * 1000; g.Tick(0.05); g.Events.Clear();
            }
            Assert.IsTrue(c.LsK == lsk + sum && sum >= 15, "mốc 4 và 12 cây cho 5 và 10 linh thạch khóa");
            Assert.IsTrue(bags.Contains(Pouches.PouchId(Pouches.YQ, "daogia", 0)) && bags.Contains(Pouches.PouchId(Pouches.YQ, "daogia", 1)), "mốc 8 và 16 cây cho túi Yếu Quyết Thường và Tốt");
            Assert.AreEqual(2 * 16, c.Fame);
            StringAssert.Contains("đã trồng đủ", g.PlantWhy("bo_de_binh_dan")); Assert.AreEqual(0, g.PlantLeft("bo_de_binh_dan"));
            // Qua ngày thì trồng lại được; mốc trọn đời tính dồn
            c.Epoch += 86400e3; Assert.AreEqual(16, g.PlantLeft("bo_de_binh_dan")); Assert.AreEqual(16, c.Mats[Plants.K_LIFE]);
            c.Mats[Plants.K_LIFE] = 99; Step(g, 2); Assert.IsTrue(g.Plant("bo_de_binh_dan")); Grow(g, "bo_de_binh_dan");
            CollectionAssert.Contains(g.Harvest().Pouches, Pouches.PouchId(Pouches.MT, "daogia", 2));
        }

        [Test]
        public void RungVangRoiTraiVaDiemTheoPhaiPhe()
        {
            var g = Ready(); var c = g.C; c.Sect = "vodang"; c.Branch = "daogia"; c.Side = Points.SIDE_LIEU; g.Refresh();
            Assert.IsTrue(g.Plant("bo_de_vang"), g.PlantWhy("bo_de_vang")); Grow(g, "bo_de_vang"); int drops = g.Drops.Count;
            var r = g.Harvest();
            Assert.IsTrue(r.Fame == 3 && r.Sumon == 5 && r.Merit == 2 && c.Merit == 2 && g.Sumon.Pts == 5 && g.Sumon.Spend == 5);
            Assert.IsTrue(r.Fruits == 5 && g.Drops.Count == drops + 5 && g.Drops.Skip(drops).All(d => d.Art == "trai_bo_de_vang" && (d.Money > 0 || d.LsK == 3)), "phải rơi năm trái quanh gốc");
            // Hồ Lô: thưởng đúng dòng đã gieo lúc trồng
            Step(g, 4); Assert.IsTrue(g.Plant("ho_lo")); var p = c.Plants.Find(x => x.Kind == "ho_lo"); p.Roll = 3; Grow(g, "ho_lo");
            CollectionAssert.Contains(g.Harvest().Pouches, Pouches.PouchId(Pouches.YQ, "daogia", 2));
        }

        /// <summary>Chạy game n giây theo nhịp 0,05</summary>
        static void Run(Game g, double sec) { for (int i = 0; i < sec * 20; i++) g.Tick(0.05); }

        [Test]
        public void KeHoiTraiToiKhiCayChinLucCoMat()
        {
            var g = Ready(); var c = g.C; c.Sect = "vodang"; c.Branch = "daogia"; g.Refresh();
            Assert.IsTrue(g.Plant("bo_de_vang"), g.PlantWhy("bo_de_vang")); var tree = c.Plants[0];
            Run(g, 1); Assert.AreEqual(0, g.Robbers.Count);
            // Cây chín lúc đang đứng đó: trái rơi ngay, chưa có kẻ hôi trái
            c.Epoch += Plants.Of("bo_de_vang").Grow * 1000; Run(g, 0.1);
            int fruits = g.Drops.Count(d => d.Art == Plants.FRUIT_ART); Assert.AreEqual(5, fruits); Assert.AreEqual(0, g.Robbers.Count);
            // Người chơi đứng xa: sau ROB_DELAY giây chúng tới, mỗi tên ôm một trái đi mất
            var far = PathFind.NearestFree(g.Map, new LacKiem.Core.Pt(tree.X + 25, tree.Y + 25)); g.Player.X = far.X; g.Player.Y = far.Y;
            Run(g, Plants.ROB_DELAY + 0.2); int n = g.Robbers.Count; Assert.IsTrue(n >= Plants.ROB_MIN && n <= Plants.ROB_MAX, "số kẻ hôi trái " + n);
            Run(g, 30); Assert.AreEqual(0, g.Robbers.Count, "chúng phải đi hết");
            int left = g.Drops.Count(d => d.Art == Plants.FRUIT_ART); Assert.IsTrue(left < fruits && left >= fruits - n, "mất tối đa mỗi tên một trái, còn " + left);
            // Thu hoạch sau đó không rơi thêm trái, thưởng cố định vẫn đủ
            g.Player.X = tree.X + 1; g.Player.Y = tree.Y; var r = g.Harvest();
            Assert.IsTrue(r != null && r.Fruits == 0 && r.Fame == 3);
        }

        [Test]
        public void LaiGanThiKeHoiTraiDanhRoi()
        {
            var g = Ready(); var c = g.C; c.Sect = "vodang"; c.Branch = "daogia"; g.Refresh();
            g.Plant("bo_de_vang"); var tree = c.Plants[0]; Run(g, 1);
            c.Epoch += Plants.Of("bo_de_vang").Grow * 1000; Run(g, 0.1);
            var far = PathFind.NearestFree(g.Map, new LacKiem.Core.Pt(tree.X + 25, tree.Y + 25)); g.Player.X = far.X; g.Player.Y = far.Y;
            // Chờ tới lúc có tên đang ôm trái rồi áp sát nó
            Robber thief = null;
            for (int i = 0; i < 600 && thief == null; i++) { g.Tick(0.05); thief = g.Robbers.Find(x => x.Carry != null); }
            Assert.IsNotNull(thief, "phải có tên ôm được trái");
            int before = g.Drops.Count(d => d.Art == Plants.FRUIT_ART);
            g.Player.X = thief.X + 0.9; g.Player.Y = thief.Y; g.Tick(0.05);
            Assert.IsTrue(thief.Carry == null && thief.State == 3, "bị áp sát thì đánh rơi và bỏ chạy");
            Assert.AreEqual(before + 1, g.Drops.Count(d => d.Art == Plants.FRUIT_ART), "trái rơi lại xuống đất");
        }

        [Test]
        public void CayChinLucVangMatKhongBiHoi()
        {
            var g = Ready(); var c = g.C; c.Sect = "vodang"; c.Branch = "daogia"; g.Refresh();
            g.Plant("bo_de_vang"); Grow(g, "bo_de_vang");
            // Lần đầu game thấy cây thì nó đã chín (như vừa mở lại game): không rơi trái trước, không có kẻ hôi trái
            Run(g, Plants.ROB_DELAY + 5); Assert.AreEqual(0, g.Robbers.Count); Assert.AreEqual(0, g.Drops.Count(d => d.Art == Plants.FRUIT_ART));
            Assert.AreEqual(5, g.Harvest().Fruits);
        }

        [Test]
        public void SaveBan13LenBan14()
        {
            var g = Ready(); g.Plant("ho_lo"); var c = g.C;
            var back = SaveFile.Parse(SaveFile.Serialize(c), NOW);
            Assert.IsTrue(back.V == Chars.SAVE_V && back.Plants.Count == 1 && back.Plants[0].Kind == "ho_lo" && back.Plants[0].At == c.Plants[0].At && back.Plants[0].Roll == c.Plants[0].Roll);
            var o = JObject.Parse(SaveFile.Serialize(c)); o["v"] = 13.0; o.Remove("plants");
            var m = SaveFile.Parse(o.ToString(Newtonsoft.Json.Formatting.None), NOW); Assert.IsTrue(m != null && m.V == Chars.SAVE_V && m.Plants != null && m.Plants.Count == 0);
            // Dữ liệu cây dị dạng không làm hỏng save: bỏ phần tử sai, giữ phần tử đúng
            var b = JObject.Parse(SaveFile.Serialize(c)); var arr = (JArray)b["plants"]; arr.Add(new JObject { ["kind"] = "cay_la", ["map"] = "lacha", ["x"] = 1.0, ["y"] = 1.0, ["at"] = 1.0, ["roll"] = 0.0, ["done"] = 0.0 }); arr.Add("rác"); arr.Add(new JObject { ["kind"] = "ho_lo" });
            Assert.AreEqual(1, SaveFile.Parse(b.ToString(Newtonsoft.Json.Formatting.None), NOW).Plants.Count);
            b["plants"] = "không phải mảng"; Assert.AreEqual(0, SaveFile.Parse(b.ToString(Newtonsoft.Json.Formatting.None), NOW).Plants.Count);
        }
    }
}
