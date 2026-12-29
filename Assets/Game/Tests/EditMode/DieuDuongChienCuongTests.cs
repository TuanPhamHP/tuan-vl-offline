// Bộ Diệu Dương, Chiến Cuồng, vòng 1 dữ liệu (docs/thiet-ke/trang-bi-su-mon-chien-truong.md mục 10.1): sáu món Chiến Cuồng Nhậm Hiệp, Kiếm
// Tôn bộ sinh từng bỏ, bộ 32246, 32247 vào bảng bộ, bộ trang sức Diệu Dương hai ô, bộ Chiến Cuồng bốn ô, mảnh hình riêng của nón, áo, hạ y
// hai bộ và tên món đã chuẩn hóa trong Tools/Jx2Gen/gen_items.py.
using System.Linq;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class DieuDuongChienCuongTests
    {
        static ItemTpl T(string id) { var t = Jx2Items.Get(id); Assert.IsNotNull(t, id); return t; }

        [SetUp]
        public void Nap() { if (!Jx2Items.Loaded) Assert.Ignore("chưa có Jx2Data/items.tsv"); }

        [Test]
        public void SauMonNhamHiepKiemTon()
        {
            // (mã, ô, bộ, nhánh, cấp, dòng cố định theo item_inhesion_attr, mẫu cho mượn icon)
            var want = new (string Id, string Slot, string Set, string Branch, double Lvl, string Fixed, string IconOf)[]
            {
                ("103_32169", "helm", "32246", "jx31", 79, "13303:2,13008:3,721:5", "103_30143"),
                ("103_32170", "helm", "32247", "jx32", 79, "13303:2,13008:3,721:5", "103_30143"),
                ("101_32169", "pants", "32246", "jx31", 79, "13311:2,13318:2,728:5", "101_30143"),
                ("101_32170", "pants", "32247", "jx32", 79, "13311:2,13318:2,728:5", "101_30143"),
                ("14_32217", "weapon", "32246", "jx31", 70, "13311:2,13320:3,14444:1", "14_31113"),
                ("2_32218", "weapon", "32247", "jx32", 70, "13311:2,13320:3,14445:1", "2_30153"),
                ("100_32169", "armor", "32246", "jx31", 79, "13311:2,13312:7,717:5", "100_30143"),
                ("100_32170", "armor", "32247", "jx32", 79, "13311:2,13312:7,717:5", "100_30143"),
            };
            foreach (var w in want)
            {
                var t = T(w.Id);
                Assert.AreEqual(w.Slot, t.Slot, w.Id); Assert.AreEqual(w.Set, Js.Num(t.Set), w.Id); Assert.AreEqual(w.Branch, t.Branch, w.Id);
                Assert.AreEqual(w.Lvl, t.Lvl, 1e-9, w.Id); Assert.AreEqual(w.Fixed, t.Fixed, w.Id);
                Assert.AreEqual(T(w.IconOf).Icon, t.Icon, w.Id + " mượn icon, atlas không thêm ô");
                Assert.AreEqual(TrangBiBo.LINE_BO, t.Line, w.Id); Assert.AreEqual(4, TrangBiBo.SetQ(t), w.Id + " Thần binh");
                Assert.AreEqual(2, t.Trade, 1e-9, w.Id); Assert.IsTrue(TrangBiBo.Locked(t), w.Id + " khóa giao dịch");
                Assert.AreEqual(3, Jx2Attrs.FixedOf(t).Count, w.Id + " đủ ba dòng cố định");
                var it = Items.FromTpl(t, 1, "vodang");
                Assert.AreEqual(4, it.Q, 1e-9, w.Id); Assert.AreEqual(0, it.Affix.Count, w.Id); Assert.IsTrue(it.Bind == true, w.Id);
            }
            // Chỉ số gốc đúng bảng server (cap/shoe/weapon.txt): vũ khí 360–640 ngoại công, chủy thủ 204–336 nội công, kiếm 360–640; nón 25/17, hạ y 29/17
            var dg = T("14_32217"); Assert.AreEqual(new double[] { 360, 640, 204, 336 }, new[] { dg.PMin, dg.PMax, dg.MMin, dg.MMax });
            var kt = T("2_32218"); Assert.AreEqual(new double[] { 360, 640, 360, 640 }, new[] { kt.PMin, kt.PMax, kt.MMin, kt.MMax });
            Assert.AreEqual(new double[] { 25, 17 }, new[] { T("103_32169").PDef, T("103_32169").MDef });
            Assert.AreEqual(new double[] { 29, 17 }, new[] { T("101_32170").PDef, T("101_32170").MDef });
            Assert.AreEqual("dagger", dg.WType); Assert.AreEqual("sword", kt.WType);
        }

        [Test]
        public void BoChienCuongBonO()
        {
            // Nhậm Hiệp "Cuồng Chiến Chủy" 14446 + 14447, Kiếm Tôn "Cuồng Chiến Kiếm" 14446 + 14448 (suit_attribute), bốn ô
            foreach (var (id, set, l2) in new[] { ("103_32169", "32246", "14447"), ("2_32218", "32247", "14448") })
            {
                var d = Jx2Attrs.SuitOf(T(id)); Assert.IsNotNull(d, id);
                Assert.AreEqual(set, d.Id); Assert.AreEqual(4, d.Slots, set);
                Assert.AreEqual(new[] { "14446", l2 }, d.Lines.Select(l => l.Row.Id).ToArray(), set);
                Assert.AreEqual(0, Jx2Attrs.SuitOn(d, 1)); Assert.AreEqual(2, Jx2Attrs.SuitOn(d, 4));
            }
            // Bộ Chiến Cuồng 16 lưu phái cũ: bốn ô, ba dòng (Tục Gia 498, 529, 530)
            var tg = Jx2Attrs.SuitOf(T("100_30143"));
            Assert.AreEqual("31166", tg.Id); Assert.AreEqual(4, tg.Slots); Assert.AreEqual(new[] { "498", "529", "530" }, tg.Lines.Select(l => l.Row.Id).ToArray());
            Assert.AreEqual(34, Jx2Items.ALL.Count(t => t.Slot == "helm" && t.Name.StartsWith("Chiến Cuồng ")), "nón Chiến Cuồng đủ 32 + 2");
            Assert.AreEqual(34, Jx2Items.ALL.Count(t => t.Slot == "weapon" && t.Name.StartsWith("Chiến Cuồng ")), "vũ khí Chiến Cuồng đủ 32 + 2");
        }

        [Test]
        public void BoTrangSucDieuDuongHaiO()
        {
            // Trang sức: bộ 229 Diệu Dương (841 cấp 2), 654 Toái Hoàng (841 cấp 3), 655 Thiên Cung (841 cấp 4), hai ô trang sức
            foreach (var (id, set, lv) in new[] { ("102_3176", "229", 2), ("102_3185", "654", 3), ("102_3190", "655", 4) })
            {
                var d = Jx2Attrs.SuitOf(T(id)); Assert.IsNotNull(d, id);
                Assert.AreEqual(set, d.Id); Assert.AreEqual(2, d.Slots, set);
                Assert.AreEqual(1, d.Lines.Count); Assert.AreEqual("841", d.Lines[0].Row.Id); Assert.AreEqual(lv, d.Lines[0].Lv, set);
            }
            // Bốn món chính Diệu Dương mang mã bộ riêng không có dòng: không thuộc bộ nào có thưởng (đúng server)
            foreach (var id in new[] { "100_3128", "103_3128", "101_3128", "3_8992" }) Assert.IsNull(Jx2Attrs.SuitOf(T(id)), id);
        }

        [Test]
        public void ManhHinhRieng()
        {
            // Nón, áo, hạ y hai bộ dùng mảnh của chính món (bộ đọc mảnh đủ tìm được "资料片黄衣/装", "辰蛇在岁…"), không mượn mảnh món khác
            int n = 0;
            foreach (var t in Jx2Items.ALL)
            {
                if ((t.Slot != "helm" && t.Slot != "armor" && t.Slot != "pants") || !(t.Name.StartsWith("Diệu Dương-") || t.Name.StartsWith("Chiến Cuồng "))) continue;
                Assert.AreEqual(t.Show, t.Look, t.Id + " " + t.Name); n++;
            }
            Assert.AreEqual(105 + 102, n, "35 × 3 Diệu Dương, 34 × 3 Chiến Cuồng");
        }

        static readonly string TONED = "áàảãạắằẳẵặấầẩẫậéèẻẽẹếềểễệíìỉĩịóòỏõọốồổỗộớờởỡợúùủũụứừửữựýỳỷỹỵ";

        /// <summary>Lỗi tên mà gen_items.fix_name sửa: hai dấu cách, chữ dính, từ mở bằng nguyên âm có dấu thanh viết thường</summary>
        static string Bad(string s)
        {
            if (s.Contains("  ")) return "hai dấu cách";
            for (int i = 1; i < s.Length; i++) if (char.IsUpper(s[i]) && char.IsLetter(s[i - 1]) && char.IsLower(s[i - 1])) return "chữ dính";
            foreach (var w in s.Split(' ', '-', '_')) if (w.Length > 0 && TONED.IndexOf(w[0]) >= 0) return "mất chữ hoa có dấu";
            return null;
        }

        [Test]
        public void TenMonDaChuanHoa()
        {
            foreach (var t in Jx2Items.ALL) Assert.IsNull(Bad(t.Name), t.Id + " \"" + t.Name + "\"");
            foreach (var d in Jx2Attrs.SUITS.Values) Assert.IsNull(Bad(d.Name), "bộ " + d.Id + " \"" + d.Name + "\"");
            var want = new (string Id, string Name)[]
            {
                ("100_30155", "Chiến Cuồng Lưu Thủy Y"), ("101_30155", "Chiến Cuồng Lưu Thủy Khố"), ("100_30173", "Chiến Cuồng Thiên Tinh Giáp"),
                ("100_30199", "Chiến Cuồng Ma Vực Bào"), ("100_30203", "Chiến Cuồng Thánh Nữ Y"), ("0_30157", "Chiến Cuồng Trừng Ác Thủ"),
                ("100_3132", "Diệu Dương-Độ Ách Tôn Giả Bào"), ("100_3184", "Diệu Dương-Ma Ảnh Thần Tông Bào"),
                ("14_32118", "Diệu Dương-Truy Mệnh Thần Phong Huyết Ảnh Thích"), ("100_32117", "Diệu Dương-Truy Mệnh Thần Phong Y"),
                ("103_32121", "Diệu Dương-Siêu Phàm Kiếm Tiên Quán"), ("101_3190", "Diệu Dương-Phi Hạ Tiên Tử Quần"),
                ("100_30021", "Liêu Ngự Long Tướng Quân Bào"), ("102_8015", "Quận Chúa Kim Ấn"), ("101_4", "Như Ý trang"),
            };
            foreach (var (id, name) in want) Assert.AreEqual(name, T(id).Name, id);
            Assert.AreEqual("Cửu Châu-Âm Dương Xuyên Ảnh", Jx2Attrs.SUITS["181"].Name);
            // Đồ trong save đọc tên theo mẫu (Items.ItemName), nên tên cũ đã lưu cũng hiện tên mới
            var old = Items.FromTpl(T("100_3132"), 1, "thieulam"); old.Name = "Diệu Dương-Độ ách Tôn Giả Bào";
            Assert.AreEqual("Diệu Dương-Độ Ách Tôn Giả Bào", Items.ItemName(old));
        }
    }
}
