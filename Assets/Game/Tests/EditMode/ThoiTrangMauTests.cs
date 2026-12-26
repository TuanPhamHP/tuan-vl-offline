// Thời trang đợt 2 (docs/thiet-ke/thoi-trang.md mục 15): bộ đọc mảnh đủ của gen_items.py thêm 454 mẫu dáng 1, 3 (vòng T1), không mượn
// mảnh dáng khác cho 4 món thiếu lưới, món thiếu icon vẫn có ô icon; tủ mảnh ghi texture từng lớp mtl theo thứ tự tập mặt (vòng T2)
using System.Collections.Generic;
using System.IO;
using System.Linq;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class ThoiTrangMauTests
    {
        [SetUp] public void Nap() { if (!Jx2Items.LoadDefault()) Assert.Ignore("chưa có Jx2Data/items.tsv (chạy Tools/Jx2Gen/gen_items.py)"); }

        /// <summary>Dòng của Jx2Data/wardrobe.tsv (tìm như Jx2Items.LoadDefault); chưa sinh thì null</summary>
        static List<string[]> Wardrobe()
        {
            var d = new DirectoryInfo(Directory.GetCurrentDirectory());
            for (int i = 0; i < 8 && d != null; i++, d = d.Parent)
            {
                var p = Path.Combine(d.FullName, "Jx2Data", "wardrobe.tsv");
                if (File.Exists(p)) return File.ReadAllLines(p).Where(l => l.Length > 0 && l[0] != '#').Select(l => l.Split('\t')).ToList();
            }
            return null;
        }

        [Test]
        public void ThemMauDot2()
        {
            var tt = Jx2Items.ALL.Where(t => System.Array.IndexOf(ThoiTrang.SLOTS, t.Slot) >= 0).ToList();
            if (tt.Count < 1500) Assert.Ignore("Jx2Data sinh bằng gen_items.py trước đợt 2 (" + tt.Count + " mẫu ngoại trang)");
            // Số món theo ô, dáng của nghiên cứu đợt 2 (mau-them.tsv: đã có cộng thêm được)
            var want = new Dictionary<(string, double), int>
            {
                { ("tt_mu", 1), 224 + 67 }, { ("tt_ao", 1), 215 + 103 }, { ("tt_quan", 1), 152 + 74 },
                { ("tt_mu", 3), 210 + 62 }, { ("tt_ao", 3), 219 + 75 }, { ("tt_quan", 3), 160 + 73 },
            };
            foreach (var kv in want) Assert.GreaterOrEqual(tt.Count(t => t.Slot == kv.Key.Item1 && t.Body == kv.Key.Item2), kv.Value, kv.Key.ToString());
            // Tên chỉ có ở bảng bộ phận update_c, mtl ô tên trống (Bạch Kim Khôi): đợt 1 bỏ sót
            Assert.AreEqual("标准男白金盔", Jx2Items.Get("108_30013")?.Look);
            // Không có icon ở pak nào (Kim Lũ Quán): vẫn có ô icon (icon vẽ từ chính mảnh bằng Tools/Jx2Gen/tt_icon.py, không vẽ được thì icon chung theo ô)
            Assert.GreaterOrEqual(Jx2Items.Get("108_829")?.Icon ?? -1, 0);
            // Bốn món dáng 3 không có lưới ở pak nào: không mượn mảnh dáng khác
            foreach (var id in new[] { "108_1289", "108_1349", "109_1349", "110_1349" }) Assert.IsNull(Jx2Items.Get(id), id);
            foreach (var t in tt) Assert.AreEqual(t.Show, t.Look, t.Id + " không mượn mảnh");
        }

        [Test]
        public void TuManhGhiTextureTungLop()
        {
            var w = Wardrobe();
            if (w == null) Assert.Ignore("chưa có Jx2Data/wardrobe.tsv");
            var parts = w.Where(c => c[0] == "part" || c[0] == "coat").ToList();
            if (!parts.Any(c => c.Length > 6)) Assert.Ignore("wardrobe.tsv sinh trước vòng T2 (chưa có cột texture từng lớp)");
            // Mọi mảnh ngoại trang của bảng mẫu có dòng trong tủ mảnh
            var names = new HashSet<string>(parts.Select(c => c[3]));
            foreach (var t in Jx2Items.ALL.Where(t => System.Array.IndexOf(ThoiTrang.SLOTS, t.Slot) >= 0)) Assert.IsTrue(names.Contains(t.Look), t.Id + " " + t.Look);
            foreach (var c in parts.Where(c => c.Length > 6))
            {
                var ls = c[6].Split(';');
                Assert.GreaterOrEqual(ls.Length, 2, c[3] + " cột lớp chỉ ghi khi có từ hai lớp");
                Assert.IsTrue(ls.Any(x => x.Length > 0), c[3]);
            }
            // Hương Trạch Đào Khê: tập 0 là mặt người, tập 1 là mũ; đợt 1 vẽ cả mảnh bằng texture mặt
            var hx = parts.First(c => c[3] == "标准男香泽桃蹊头");
            var l2 = hx[6].Split(';');
            StringAssert.Contains("m1_fa_", l2[0]);
            StringAssert.Contains("hd_091", l2[1].ToLowerInvariant());
        }

        [Test]
        public void NguonTheoServer()
        {
            // Vòng T4: NPC phái mới theo buysell.txt (Mai Bất Dung 112: 530 dáng 1; Hà Hài 120: 532 dáng 3)
            CollectionAssert.AreEqual(new[] { "108_530", "109_530" }, ThoiTrang.SectWares("jx509_yq", 1)); Assert.IsNull(ThoiTrang.SectWares("jx509_yq", 3));
            CollectionAssert.AreEqual(new[] { "108_532", "109_532" }, ThoiTrang.SectWares("jx404_yq", 3)); Assert.IsNull(ThoiTrang.SectWares("jx404_yq", 1));
            // Rương hôn lễ theo tCloth_Faction: Võ Đang áo 217 (dáng 1), Ngũ Độc mũ 191 + 2 (dáng 3); Côn Lôn, Tân Thủ không có
            Assert.AreEqual("109_217", ThoiTrang.HonLe(ThoiTrang.HL_Y, 1, "vodang")); Assert.AreEqual("108_193", ThoiTrang.HonLe(ThoiTrang.HL_TS, 3, "ngudoc"));
            Assert.IsNull(ThoiTrang.HonLe(ThoiTrang.HL_Y, 1, "conlon")); Assert.IsNull(ThoiTrang.HonLe(ThoiTrang.HL_TS, 1, "tanthu"));
            foreach (var sect in new[] { "thieulam", "vodang", "ngami", "caibang", "duongmon", "duonggia", "ngudoc" })
                foreach (var b in new[] { 1, 3 }) foreach (var id in new[] { ThoiTrang.HL_Y, ThoiTrang.HL_TS }) Assert.IsNotNull(Jx2Items.Get(ThoiTrang.HonLe(id, b, sect)), sect + " " + b + " " + id);
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 1); c.Lvl = 20; g.Refresh();
            c.Mats[Shops.MatKey(ThoiTrang.HL_Y, false)] = 1;
            StringAssert.Contains("Chưa gia nhập", g.TtUseWhy(ThoiTrang.HL_Y));
            c.Sect = "vodang"; c.Branch = "daogia";
            Assert.IsTrue(g.UseGoods(ThoiTrang.HL_Y));
            var it = c.Bag.Last(ThoiTrang.Is); Assert.AreEqual("109_217", it.T); Assert.IsNull(it.Exp, "món trong rương hôn lễ vĩnh viễn (script không đặt hạn)");
            // Rương lễ phục chủ hôn 553 (zhuhunlifubao.lua): không cần phái, Chủ hôn lễ phục 109/241 dáng 1
            Assert.AreEqual("109_241", ThoiTrang.HonLe(ThoiTrang.HL_CH, 1, "tanthu")); Assert.AreEqual("109_243", ThoiTrang.HonLe(ThoiTrang.HL_CH, 3, null));
            Assert.AreEqual(200, Shops.LsTOf(ThoiTrang.HL_CH)); Assert.AreEqual("Tình Duyên", Shops.NguCacTab(ThoiTrang.HL_CH));
            c.Mats[Shops.MatKey(ThoiTrang.HL_CH, false)] = 1; Assert.IsTrue(g.UseGoods(ThoiTrang.HL_CH));
            Assert.AreEqual("109_241", c.Bag.Last(ThoiTrang.Is).T);
        }
    }
}
