// Thời trang đợt 2 (docs/thiet-ke/thoi-trang.md mục 15): bộ đọc mảnh đủ của gen_items.py thêm 454 mẫu dáng 1, 3 (vòng T1), không mượn
// mảnh dáng khác cho 4 món thiếu lưới, món thiếu icon vẫn có ô icon; tủ mảnh ghi texture từng lớp mtl theo thứ tự tập mặt (vòng T2)
using System.Collections.Generic;
using System.IO;
using System.Linq;
using LacKiem.Data;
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
            var tt = Jx2Items.ALL.Where(t => ThoiTrang.IsSlot(t.Slot)).ToList();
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
            foreach (var t in Jx2Items.ALL.Where(t => ThoiTrang.IsSlot(t.Slot))) Assert.IsTrue(names.Contains(t.Look), t.Id + " " + t.Look);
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
    }
}
