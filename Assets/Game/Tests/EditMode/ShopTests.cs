// Cửa hàng linh thạch Ngự Các, Ngự Các khóa (theo Ngự Các JX2, 22/12/2026): dữ liệu hiển thị của món hàng
// (docs/thiet-ke/giao-dien/vat-pham-linh-thach.md mục 4), bảng hàng và giá, lệnh mua Game.BuyGoods.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Save;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class ShopTests
    {
        [Test]
        public void GioVangLinhThach()
        {
            // 00:00–07:00, 10:00–11:00, 15:00–16:00 giờ Việt Nam (chủ dự án 23/12/2026); SIM_EPOCH là 08:00 GMT+7
            double At(int h, int m = 0) => Economy.SIM_EPOCH + ((h - 8 + 24) % 24) * 3600e3 + m * 60e3;
            Assert.AreEqual(1, Economy.StoneRushK(At(23, 59)));
            Assert.AreEqual(3, Economy.StoneRushK(At(0))); Assert.AreEqual(3, Economy.StoneRushK(At(6, 59)));
            Assert.AreEqual(1, Economy.StoneRushK(At(7))); Assert.AreEqual(1, Economy.StoneRushK(At(9, 59)));
            Assert.AreEqual(3, Economy.StoneRushK(At(10, 30))); Assert.AreEqual(1, Economy.StoneRushK(At(11)));
            Assert.AreEqual(3, Economy.StoneRushK(At(15))); Assert.AreEqual(1, Economy.StoneRushK(At(16)));
            // Vào khung thì báo tới mấy giờ, hết khung thì báo hết
            var c = Chars.NewChar("Thử", new NewLook { Gender = "nam" }, BotConfig.DefaultBot(), At(9, 59)); var g = new Game(c, 3);
            var logs = new List<string>();
            for (int i = 0; i < 20 * 61 * 60 + 40; i++) { g.Tick(0.05); foreach (var e in g.Events) if (e is LogEvent l) logs.Add(l.Text); g.Events.Clear(); }
            Assert.IsTrue(logs.Exists(t => t.Contains("Giờ vàng linh thạch: tới 11:00")), "10 giờ báo giờ vàng tới 11:00");
            Assert.IsTrue(logs.Exists(t => t.Contains("Hết giờ vàng linh thạch")), "11 giờ báo hết");
        }

        const double NOW = 1765900000000;

        static Game NewGame(double lsK = 0, double lsT = 0)
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); c.LsK = lsK; c.LsT = lsT;
            return new Game(c, 1);
        }

        static ShopGood Good(string shop, string id) => Shops.Good(Shops.Of(shop), id);

        /// <summary>
        /// Mua lại ở Ngự Các (chủ dự án chốt 01/01/2027): phần trăm nguyên 30 tới 60, đứng yên trong một khung 5 phút và đổi theo khung; giá mua lại
        /// là giá linh thạch của món nhân phần trăm, làm tròn xuống; chỉ bán phần không khóa; ngựa, món không bán ở Ngự Các thì không mua lại
        /// </summary>
        [Test]
        public void MuaLaiNguCac()
        {
            const double SLOT = Shops.BUYBACK_SEC * 1000; double t0 = Economy.SIM_EPOCH - Economy.SIM_EPOCH % SLOT;
            var seen = new HashSet<double>();
            for (int i = 0; i < 400; i++)
            {
                double p = Shops.BuybackPct(t0 + i * SLOT);
                Assert.That(p, Is.InRange(10, 25), "phần trăm mua lại (chủ dự án 02/01/2027: 10–25%)"); Assert.AreEqual(System.Math.Floor(p), p, "phần trăm là số nguyên");
                Assert.AreEqual(p, Shops.BuybackPct(t0 + i * SLOT + SLOT - 1), "trong một khung 5 phút giá đứng yên");
                seen.Add(p);
            }
            Assert.Greater(seen.Count, 10, "qua nhiều khung thì phần trăm phải đổi");
            var g = NewGame(); var c = g.C; c.Epoch = t0 + 7 * SLOT + 1000; double pct = g.BuybackPct;
            Assert.AreEqual(SLOT / 1000 - 1, g.BuybackLeft, 1e-9, "giây còn lại tới lần đổi giá");
            var pill = Good(Shops.NGU_CAC, Economy.PILL); Assert.IsNotNull(pill?.Price);
            double unit = Shops.BuybackUnit(Economy.PILL, pct); Assert.AreEqual(System.Math.Floor(pill.Price.Value * pct / 100), unit, 1e-9);
            Assert.AreEqual(0, Shops.BuybackUnit(Shops.Of(Shops.DUONG_MA).Goods[0].Id, 50), "ngựa không mua lại");
            Assert.AreEqual(0, Shops.BuybackUnit("khong_co_mon_nay", 50));
            c.Mats[Shops.MatKey(Economy.PILL, false)] = 5; c.Mats[Shops.MatKey(Economy.PILL, true)] = 3; double ls = c.LsT;
            CollectionAssert.Contains(g.BuybackList(), Economy.PILL);
            StringAssert.Contains("Không đủ", g.BuybackWhy(Economy.PILL, 6) ?? "", "phần khóa không tính vào số bán được");
            Assert.AreEqual(4 * unit, g.Buyback(Economy.PILL, 4), 1e-9);
            Assert.AreEqual(ls + 4 * unit, c.LsT, 1e-9); Assert.AreEqual(1, g.GoodsHave(Economy.PILL, false), 1e-9); Assert.AreEqual(3, g.GoodsHave(Economy.PILL, true), 1e-9, "phần khóa giữ nguyên");
            g.Buyback(Economy.PILL, 1); CollectionAssert.DoesNotContain(g.BuybackList(), Economy.PILL, "hết phần không khóa thì không còn trong danh sách");
        }

        /* ---------------- Dữ liệu hiển thị ---------------- */

        [Test]
        public void TenLoiDanTranh()
        {
            // Tên 2 đến 4 chữ, lời dẫn 1 đến 2 câu tối đa 120 ký tự, khóa trùng id tranh, phẩm chất 0..4
            var names = new HashSet<string>();
            foreach (var kv in ItemLooks.GOODS_LOOKS)
            {
                var d = kv.Value;
                int words = Regex.Split(d.Name.Trim(), @"\s+").Length, len = PotsTests.CodePoints(d.Desc), dots = Regex.Matches(d.Desc, "[.!?]").Count;
                // Món Sự kiện tháng giữ nguyên tên server (có tên một chữ như "Robot"), lời dẫn kết thúc bằng dấu chấm
                if (SuKienThang.IsGoods(kv.Key)) { Assert.IsTrue(words >= 1 && len > 0 && d.Desc.EndsWith("."), $"{d.Name}: tên, lời dẫn JX2"); continue; }
                // Món Văn Sức (khắc bản) giữ nguyên tên, lời dẫn của JX2 (bám server, docs/thiet-ke/van-suc.md mục 11 vòng C): tên khắc bản 6 chữ
                // trở lên, lời dẫn một câu dài hơn 120 ký tự; vẫn phải có tên, lời dẫn kết thúc bằng dấu chấm
                if (VanSuc.IsGoods(kv.Key) || ThoiTrang.IsGoods(kv.Key) || ThoiTrang.IsUlMat(kv.Key) || ThoiTrang.UlTcLv(kv.Key) > 0 || DanhVong.IsGoods(kv.Key) || BaPhe.IsGoods(kv.Key) || SuGia.IsGoods(kv.Key) || MonPhoBan.IsGoods(kv.Key) || LatVat.IsGoods(kv.Key) || Gem.IsGoods(kv.Key) || BatQuai.IsGoods(kv.Key)
 || KinhMach.IsGoods(kv.Key) || PotBags.IsGoods(kv.Key) || MonThuong.IsGoods(kv.Key) || MonDe.IsGoods(kv.Key) || ChiaVang.IsGoods(kv.Key) || HoangKimGoi.IsGoods(kv.Key) || ChanVoData.IsGoods(kv.Key) || HoangKim.LOOKS.ContainsKey(kv.Key) || MatThat.IsGoods(kv.Key) || SatThu.IsGoods(kv.Key) || ThaiHu.IsGoods(kv.Key) || ThaiDich.IsGoods(kv.Key) || TuBaoTrai.IsGoods(kv.Key) || System.Array.IndexOf(ItemLooks.JX2_LONG_NAME, kv.Key) >= 0 || kv.Key.StartsWith("tan_quyen_")) Assert.IsTrue(words >= 2 && len > 0 && (d.Desc.EndsWith(".") || kv.Key == SuGia.THAN_NONG || kv.Key == MonPhoBan.NHAN_SAM_VO), $"{d.Name}: tên, lời dẫn JX2");
                // Thần Nông Đơn: lời dẫn chủ dự án đặt 31/12/2026 kết bằng mặt cười ":3", giữ nguyên chữ; Nhân Sâm (Vô): lời dẫn chủ dự án đặt 01/01/2027 kết bằng dấu hỏi
                else
                {
                    Assert.IsTrue(words >= 2 && words <= 4, $"{d.Name}: {words} chữ, cần 2 đến 4");
                    Assert.IsTrue(len > 0 && len <= 120 && dots >= 1 && dots <= 2, $"{d.Name}: lời dẫn {len} ký tự, {dots} câu");
                }
                // Món chưa có tranh vẽ riêng dùng icon gốc JX2 trong atlas Jx2Goods ("jx2goods:<ô>")
                // Sư môn mật thất lệnh dùng chung tranh lệnh bài sư môn (skius_008 của client, Data/MatThat.cs)
                Assert.IsTrue(kv.Key == d.Art || Jx2Goods.Cell(d.Art) >= 0 || (kv.Key == MatThat.LENH && d.Art == "lenh_bai_su_mon"), $"{d.Name}: tranh");
                Assert.IsFalse(string.IsNullOrEmpty(d.Kind), $"{d.Name}: thiếu tên món");
                Assert.IsTrue(d.Quality >= 0 && d.Quality <= 4, $"{d.Name}: phẩm chất {d.Quality}");
                Assert.IsTrue(names.Add(d.Name), $"{d.Name}: trùng tên món hàng khác");
            }
            // Hai rương Năng động có tranh riêng của agent thiết kế (giao-dien/phuc-loi.md mục 6b), không còn icon rương gốc JX2
            foreach (var id in new[] { NangDong.RUONG_TG, NangDong.RUONG_NC }) Assert.AreEqual(id, ItemLooks.GOODS_LOOKS[id].Art, id + ": tranh riêng");
            Assert.AreEqual(721, ItemLooks.GOODS_LOOKS.Count, "23 dòng của bảng mục 4, hai món đan ủy thác, ba loại hạt giống, Anh Hùng Thiếp, ba vật phẩm nhiệm vụ, Rương đưa thư, Tiêu Kiếp Tán, Túi Kim Xà, hai rương Năng động, 25 khắc bản Văn Sức, Lưu Kim, Thiên Văn Thạch, Thiên Kiêu Lệnh, hai Thái Nhất quyển, tám phụ liệu Chiết Xung Xã, hai rương Sao chép Kiếm Đãng, Thiết Tinh cấp 1 và cấp 3, Ma Tinh, hai Hoàng Kim Đại Hồng Bao, Cổ Linh Thạch, Thái Nhất Lệnh, Thiên Cang Lệnh, Thiên Môn Kim Lệnh, Hỏa Phụng Linh, 11 nguyên liệu nâng đồ chiến trường, bảy Túi tùy thân boss sư môn, 42 tàn quyển trấn phái, Sổ tay chế tạo vũ khí, 12 hộp vũ khí cấp 76 chưa giám định, bốn vật liệu Kích hoạt, mười một món hàng thời trang (Tủ áo, ba Vé Tiếu Y, ba gói VIP, Khiêm Vũ, hai rương hôn lễ, rương chủ hôn), hai thuốc tinh lực, Lôi Hổ Tinh Phách, Hoang Hỏa Lưu Kim, Ngưng Băng Quyết, tám vật liệu uẩn linh (Cổ Linh Ngọc, Khắc bản, ba Thiên Huyễn Khắc Bản, ba Tinh Hoa Uẩn Linh), mười món nhiệm vụ chuỗi Hỏa Phụng, 14 món bảng thưởng phó bản, 18 nguyên liệu Kim Xà vòng 3, bốn món cường hóa Kim Xà vòng 4, 74 món Sự kiện tháng (hộp, Tiêu Dao Ngọc, 72 món của 12 tháng), 42 món Đá quý (36 viên, 6 túi), sáu vật phẩm danh vọng ba phe, Túi Quà Võ Lâm, bảy món Kinh mạch, ba món Mật tịch vòng M3 (Túi mật tịch sư môn cao cấp, Phiếu Đổi Mật Tịch Siêu Cấp, Mảnh Mật Tịch Siêu Cấp 90), Mảnh Mật Tịch 99 của vòng M7, 19 món Dung Luyện (16 nguyên liệu và đá, hai đá chưa tên, Dung Luyện Thạch), bốn món Chân Võ (Chân Quyển Tinh Hoa, Quán Thông Quyển, Chân Võ Thủ Ký, Chân Võ Hồn Thạch), ba Ma Đao Thạch, hai món sát khí (Đấu hồn, Nghịch Lân), 31 món lặt vặt nhóm B (15 thuốc Ngũ Hoa, Thất Hoa, ba bánh ít, bốn Quân Công, Mảnh Thú Cưỡi, phù chỉ, bảy Nguyên Thạch), Phiếu Đổi Ngoại Trang, chín món Thế Lực Ba Phe (Lưu Li Kim, Linh Thiết, Phối Phương Trang Sức Hào Hiệp, Linh Ngọc, Lôi Viêm Thạch, Bích Ngọc Linh Lung, Tiên Ngọc Linh Hoàn, hai vật phẩm danh vọng thế lực), 12 món Bát Quái (Tụ Linh Đỉnh, tám Vòng Thái Hư, Thần Mộc, Tử Kim, Linh Thạch bao cấp 7), sáu món Ngôi Sao, Bảo Hạp (Ngôi Sao May Mắn, Nữ Oa Bảo Hạp, Võ Lâm Bảo Hạp, ba chìa khóa), bốn món Võ Lâm Sứ Giả (Võ Lâm Hoàng Kim Lệnh, Thần Nông Đơn, Bát Nhã Chứng Thư, Ngự dụng bạch ngọc thạch), 22 món Mật thất sư môn (21 tín vật, Sư môn mật thất lệnh dùng tranh lệnh bài sư môn), 121 món sát thủ (Mặt nạ Sát Thủ Đường, Sát Thủ Lệnh, Pháo hoa đưa tin, Mảnh mật tịch thất lạc, 117 Tàng Bảo Đồ theo chỗ chôn), bảy món Boss Hoàng Kim, Thần Tài Bảo Rương (Lương Sơn Mật Bảo Rương, Chìa khóa vàng Lương Sơn, Mộc, Tàng, Kim, Bạch Kim, Thần Tài Bảo Rương), 16 món Bát Quái vòng 3, 4 (Xích Thiết Tinh, Nguyệt Hoa, Bảo Điển, chín Nguyên Thạch, Thiên Cơ Toàn, Thiên Cơ đồ, Túi Bảo Thạch, Vạn Bảo đồ), mười món lô Hoàng Kim A (Tiểu Bạch Câu Hoàn, hai Truyền Công Đơn, Võ Lâm Báo Mới, Sư Môn Lệnh Kỳ, Quân Công Bài, Bao Tinh Thạch Thiên Thạch, Mảnh Bạch Kim, Đại Tụ Linh Hoàn, Tụ Linh Tiên Đơn), 17 món chưa có lô 3 (tám Tam Thanh, Lục Thần, bốn mảnh giày, phi phong Kim Xà, Rương Trấn Phái, ba món ăn cấp 6, Túi Đá Quý Cấp 7), hai món dễ còn lại (Võ Lâm Bảo Điển, Điểm Tinh Ngọc-Nhỏ), mười món Chìa Khóa Vàng và gọi hào kiệt Lương Sơn (bốn Cường hóa quyển, Lương Sơn tín vật, ba Xuyên Vân Tiễn, hai túi chìa khóa vàng Lương Sơn), hai món của chuỗi Phạm Trọng Yêm (Thiêu tửu, Măng xào), năm vật phẩm kỹ năng sống của chuỗi Kiếm Môn quan (Hoàng Liên, Nhiễu Minh Đậu, Bích Huyết Sa, Hắc Khuyển Linh Huyết, Huyền Hạc Linh Huyết), bốn món của chuỗi Phong Đô (Phá Ma Chú, Xá Lợi Kim Đơn, Thiên Phật Châu, Chiết Xung Bút), bảy nguyên liệu quân dụng của hoạt động cuối tuần, hai đồ kỹ năng sống của chuỗi Tây Bắc (Lãnh trùng tơ, Da Sư tử), hai món của chuỗi Tiếu Ngạo (Ngọc Linh Tán, Lộ Thủy), Cuộn Băng của chuỗi nhập môn Dương Môn, ba vật phẩm của việc thế giới nhỏ (Cát Cánh, Xạ hương, Túy Mộng Tửu), bốn túi thuốc Ngự Các (ba túi 100 bình, Bao Cửu Chuyển), Huyền Thạch của Tụ Bảo Trai, bốn món Thái Dịch (đồ, phổ, hộp, rương), bảy Túi Linh thạch tự chọn cấp 1 tới 7, Thẻ Tiền Đồ của danh hiệu, Nhân Sâm (Vô), Túi Ngọc Lười của Sự kiện tháng, hai Túi Uẩn Linh tự chọn cấp 6, 7, Túi Linh thạch tự chọn cấp 8, Tu Luyện Châu");
            // Hai món đan ủy thác: tên, lời dẫn, tranh của agent thiết kế; tên món trùng tên hiển thị nên thẻ không có dòng "Loại"
            var bc = ItemLooks.GOODS_LOOKS[Economy.PILL]; var dbc = ItemLooks.GOODS_LOOKS[Economy.PILL_DAI];
            Assert.IsTrue(bc.Name == "Bạch Câu Hoàn" && bc.Kind == bc.Name && bc.Quality == 2 && !bc.NoGrade, "Bạch Câu Hoàn");
            Assert.IsTrue(dbc.Name == "Đại Bạch Câu Hoàn" && dbc.Kind == dbc.Name && dbc.Quality == 3 && !dbc.NoGrade, "Đại Bạch Câu Hoàn");
            Assert.AreEqual("Uống xong ngủ một giấc, tỉnh dậy thì ngựa trắng đã chạy qua khe cửa tám lần. Người ngủ, kiếm vẫn tự luyện.", bc.Desc);
            Assert.AreEqual("Ngựa trắng phi nước đại, tám giờ ngủ học bằng mười hai giờ thức. Tỉnh dậy chỉ thấy mình giỏi hơn mà không nhớ vì sao.", dbc.Desc);

            // Không trùng tên dược phẩm, tên đồ lớp nền
            foreach (var k in new[] { "hp", "mp" }) foreach (var p in Economy.POTS[k]) Assert.IsFalse(names.Contains(p.Name), $"{p.Name}: món hàng trùng tên dược phẩm");
            foreach (var kv in ItemLooks.BASE_LOOKS) Assert.IsFalse(names.Contains(kv.Value.Name), $"{kv.Value.Name}: món hàng trùng tên đồ");

            // "Thần binh màu": chỉ Nữ Oa Tinh Thạch và Lõi Luân Hồi, dùng màu bậc 4 nhưng không hiện nhãn
            foreach (var kv in ItemLooks.GOODS_LOOKS)
                Assert.AreEqual(kv.Key == "nu_oa_tinh_thach" || kv.Key == "loi_luan_hoi", kv.Value.NoGrade, $"{kv.Key}: cờ không hiện nhãn");
            Assert.IsTrue(ItemLooks.GOODS_LOOKS["nu_oa_tinh_thach"].Quality == 4 && ItemLooks.GOODS_LOOKS["loi_luan_hoi"].Quality == 4, "Thần binh màu phải là bậc 4");

            // Bìa mật tịch: bậc 0..4 ứng với tranh mat_tich_<bậc> và phẩm chất cùng số
            Assert.AreEqual(5, ItemLooks.MAT_TICH_LOOKS.Length);
            for (int t = 0; t < 5; t++)
            {
                Assert.AreEqual("mat_tich_" + t, ItemLooks.MatTichArt(t));
                Assert.AreEqual(t, ItemLooks.MAT_TICH_LOOKS[t].Quality);
                Assert.AreSame(ItemLooks.MAT_TICH_LOOKS[t], ItemLooks.Goods("mat_tich_" + t));
            }
            Assert.IsNull(ItemLooks.MatTichArt(5)); Assert.IsNull(ItemLooks.Goods("khong_co"));
        }

        [Test]
        public void DuTepTranh()
        {
            // Đủ hai cỡ tranh trên đĩa cho mọi dòng: <id>.png 512 px cho thẻ, <id>_s.png 128 px cho ô
            string root;
            try { root = TestUtil.RepoRoot(); } catch (DirectoryNotFoundException) { Assert.Ignore("không tìm thấy gốc repo"); return; }
            string dir = Path.Combine(root, "Assets", "Game", "Art", "Items", "Pack");
            if (!Directory.Exists(dir)) { Assert.Ignore("không có thư mục tranh đồ"); return; }
            var ids = new List<string>();
            foreach (var kv in ItemLooks.GOODS_LOOKS) ids.Add(kv.Value.Art);
            foreach (var m in ItemLooks.MAT_TICH_LOOKS) ids.Add(m.Art);
            Assert.AreEqual(726, ids.Count, "28 tranh của đợt đầu, hai món đan ủy thác, ba loại hạt giống, Anh Hùng Thiếp, ba vật phẩm nhiệm vụ, Rương đưa thư, Tiêu Kiếp Tán, hai rương Năng động, Túi Kim Xà, 27 món Văn Sức, Thiên Kiêu Lệnh, hai Thái Nhất quyển, tám phụ liệu Chiết Xung Xã, hai rương Sao chép Kiếm Đãng, Thiết Tinh cấp 1 và cấp 3, Ma Tinh, hai Hoàng Kim Đại Hồng Bao, Cổ Linh Thạch, Thái Nhất Lệnh, Thiên Cang Lệnh, Thiên Môn Kim Lệnh, Hỏa Phụng Linh, 11 nguyên liệu nâng đồ chiến trường, bảy Túi tùy thân boss sư môn, 42 tàn quyển trấn phái, Sổ tay chế tạo vũ khí, 12 hộp vũ khí cấp 76 chưa giám định, bốn vật liệu Kích hoạt (icon gốc JX2), mười một món hàng thời trang (Tủ áo, ba Vé Tiếu Y, ba gói VIP, Khiêm Vũ, hai rương hôn lễ, rương chủ hôn), hai thuốc tinh lực, Lôi Hổ Tinh Phách, Hoang Hỏa Lưu Kim, Ngưng Băng Quyết, tám vật liệu uẩn linh (Cổ Linh Ngọc, Khắc bản, ba Thiên Huyễn Khắc Bản, ba Tinh Hoa Uẩn Linh), mười món nhiệm vụ chuỗi Hỏa Phụng, 14 món bảng thưởng phó bản, 18 nguyên liệu Kim Xà vòng 3, bốn món cường hóa Kim Xà vòng 4, 74 món Sự kiện tháng (hộp, Tiêu Dao Ngọc, 72 món của 12 tháng), 42 món Đá quý (36 viên, 6 túi), sáu vật phẩm danh vọng ba phe, Túi Quà Võ Lâm, bảy món Kinh mạch, ba món Mật tịch vòng M3 (Túi mật tịch sư môn cao cấp, Phiếu Đổi Mật Tịch Siêu Cấp, Mảnh Mật Tịch Siêu Cấp 90), Mảnh Mật Tịch 99 của vòng M7, 19 món Dung Luyện (16 nguyên liệu và đá, hai đá chưa tên, Dung Luyện Thạch), bốn món Chân Võ (Chân Quyển Tinh Hoa, Quán Thông Quyển, Chân Võ Thủ Ký, Chân Võ Hồn Thạch), ba Ma Đao Thạch, hai món sát khí (Đấu hồn, Nghịch Lân), 31 món lặt vặt nhóm B (15 thuốc Ngũ Hoa, Thất Hoa, ba bánh ít, bốn Quân Công, Mảnh Thú Cưỡi, phù chỉ, bảy Nguyên Thạch), Phiếu Đổi Ngoại Trang, chín món Thế Lực Ba Phe (Lưu Li Kim, Linh Thiết, Phối Phương Trang Sức Hào Hiệp, Linh Ngọc, Lôi Viêm Thạch, Bích Ngọc Linh Lung, Tiên Ngọc Linh Hoàn, hai vật phẩm danh vọng thế lực), 12 món Bát Quái (Tụ Linh Đỉnh, tám Vòng Thái Hư, Thần Mộc, Tử Kim, Linh Thạch bao cấp 7), sáu món Ngôi Sao, Bảo Hạp (Ngôi Sao May Mắn, Nữ Oa Bảo Hạp, Võ Lâm Bảo Hạp, ba chìa khóa), bốn món Võ Lâm Sứ Giả (Võ Lâm Hoàng Kim Lệnh, Thần Nông Đơn, Bát Nhã Chứng Thư, Ngự dụng bạch ngọc thạch), 22 món Mật thất sư môn (21 tín vật, Sư môn mật thất lệnh dùng tranh lệnh bài sư môn), 121 món sát thủ (Mặt nạ Sát Thủ Đường, Sát Thủ Lệnh, Pháo hoa đưa tin, Mảnh mật tịch thất lạc, 117 Tàng Bảo Đồ theo chỗ chôn), bảy món Boss Hoàng Kim, Thần Tài Bảo Rương (Lương Sơn Mật Bảo Rương, Chìa khóa vàng Lương Sơn, Mộc, Tàng, Kim, Bạch Kim, Thần Tài Bảo Rương), 16 món Bát Quái vòng 3, 4 (Xích Thiết Tinh, Nguyệt Hoa, Bảo Điển, chín Nguyên Thạch, Thiên Cơ Toàn, Thiên Cơ đồ, Túi Bảo Thạch, Vạn Bảo đồ), mười món lô Hoàng Kim A (Tiểu Bạch Câu Hoàn, hai Truyền Công Đơn, Võ Lâm Báo Mới, Sư Môn Lệnh Kỳ, Quân Công Bài, Bao Tinh Thạch Thiên Thạch, Mảnh Bạch Kim, Đại Tụ Linh Hoàn, Tụ Linh Tiên Đơn), 17 món chưa có lô 3 (tám Tam Thanh, Lục Thần, bốn mảnh giày, phi phong Kim Xà, Rương Trấn Phái, ba món ăn cấp 6, Túi Đá Quý Cấp 7), hai món dễ còn lại (Võ Lâm Bảo Điển, Điểm Tinh Ngọc-Nhỏ), mười món Chìa Khóa Vàng và gọi hào kiệt Lương Sơn (bốn Cường hóa quyển, Lương Sơn tín vật, ba Xuyên Vân Tiễn, hai túi chìa khóa vàng Lương Sơn), hai món của chuỗi Phạm Trọng Yêm (Thiêu tửu, Măng xào), năm vật phẩm kỹ năng sống của chuỗi Kiếm Môn quan (Hoàng Liên, Nhiễu Minh Đậu, Bích Huyết Sa, Hắc Khuyển Linh Huyết, Huyền Hạc Linh Huyết), bốn món của chuỗi Phong Đô (Phá Ma Chú, Xá Lợi Kim Đơn, Thiên Phật Châu, Chiết Xung Bút), bảy nguyên liệu quân dụng của hoạt động cuối tuần, hai đồ kỹ năng sống của chuỗi Tây Bắc (Lãnh trùng tơ, Da Sư tử), hai món của chuỗi Tiếu Ngạo (Ngọc Linh Tán, Lộ Thủy), Cuộn Băng của chuỗi nhập môn Dương Môn, ba vật phẩm của việc thế giới nhỏ (Cát Cánh, Xạ hương, Túy Mộng Tửu), bốn túi thuốc Ngự Các (ba túi 100 bình, Bao Cửu Chuyển), Huyền Thạch của Tụ Bảo Trai, bốn món Thái Dịch (đồ, phổ, hộp, rương), bảy Túi Linh thạch tự chọn cấp 1 tới 7, Thẻ Tiền Đồ của danh hiệu, Nhân Sâm (Vô), Túi Ngọc Lười của Sự kiện tháng, hai Túi Uẩn Linh tự chọn cấp 6, 7, Túi Linh thạch tự chọn cấp 8, Tu Luyện Châu");
            foreach (var id in ids)
            {
                // Vật phẩm nhiệm vụ (Bánh Ngô, Linh Phù Chỉ, Chu Sa), Rương Đưa Thư, Tiêu Kiếp Tán dùng icon gốc JX2 (atlas Jx2Data/goods-icons.png, ngoài git);
                // hai rương Năng động đã có tranh riêng nên phải có đủ hai tệp
                if (Jx2Goods.Is(id)) continue;
                Assert.IsTrue(File.Exists(Path.Combine(dir, id + ".png")), $"thiếu {id}.png");
                Assert.IsTrue(File.Exists(Path.Combine(dir, id + "_s.png")), $"thiếu {id}_s.png");
            }
        }

        /* ---------------- Bảng hàng và giá ---------------- */

        [Test]
        public void HangVaGia()
        {
            var nc = Shops.Of(Shops.NGU_CAC); var nk = Shops.Of(Shops.NGU_CAC_KHOA);
            Assert.IsTrue(nc != null && nc.Cur == "lsT" && !nc.Locks && nc.Name == "Ngự Các", "Ngự Các nhận linh thạch thường");
            Assert.IsTrue(nk != null && nk.Cur == "lsK" && nk.Locks && nk.Name == "Ngự Các (khóa)", "Ngự Các khóa nhận linh thạch khóa, hàng bị khóa");
            // Hai quầy Ngự Các, tiệm danh vọng Chiết Xung Xã của Văn Sức (quầy NPC, VanSucSourceTests kiểm riêng) và quầy chiến mã Dương Môn
            // (quầy NPC, MountTests kiểm riêng)
            Assert.AreEqual(4, Shops.ALL.Length);
            Assert.AreEqual(2, Shops.ALL.Count(x => x.Npc == null), "bảng Ngự Các chỉ hiện quầy không thuộc NPC");
            CollectionAssert.AreEqual(Shops.NGU_CAC_GOODS.Concat(Shops.NGU_CAC_FREE_ONLY).ToArray(), System.Array.ConvertAll(nc.Goods, d => d.Id), "Ngự Các bày đúng thứ tự bảng, cuối là món chỉ bán bằng linh thạch");
            CollectionAssert.AreEqual(Shops.NGU_CAC_GOODS.Concat(Shops.NGU_CAC_QUEST).ToArray(), System.Array.ConvertAll(nk.Goods, d => d.Id), "Ngự Các khóa bày cùng hàng, thêm vật phẩm nhiệm vụ");
            // Mục của Ngự Các theo JX2 (chủ dự án 23/12/2026): món nào cũng thuộc một mục trong NGU_CAC_TABS, đúng mục JX2 bày món đó
            foreach (var s in Shops.ALL) foreach (var d in s.Goods) CollectionAssert.Contains(Shops.TabsOf(s), Shops.TabOf(s, d.Id), d.Id + ": mục lạ");
            Assert.AreEqual("Lạc Viên", Shops.NguCacTab("hat_bo_de_vang")); Assert.AreEqual("Bảo Đường", Shops.NguCacTab(Economy.PILL_DAI));
            Assert.AreEqual("Cửu Huyền", Shops.NguCacTab("tu_chan_yeu_quyet")); Assert.AreEqual("Thông Thiên", Shops.NguCacTab("mo_rong_ruong"));
            Assert.AreEqual("Bách Thú", Shops.NguCacTab("ma15")); Assert.AreEqual("Nhiệm vụ", Shops.NguCacTab("banh_ngo"));
            // Vật phẩm nhiệm vụ làm từ kỹ năng sống: chỉ Ngự Các khóa bán, 1 linh thạch khóa (chủ dự án 23/12/2026)
            foreach (var id in Shops.NGU_CAC_QUEST) { Assert.IsNull(Shops.Good(nc, id), id + ": Ngự Các thường không bán"); Assert.AreEqual(1, Shops.Good(nk, id).Price, id + ": 1 linh thạch khóa"); }

            foreach (var s in Shops.ALL)
            {
                // Quầy trả bằng tiền (chiến mã Dương Môn) không có tranh tiền riêng
                if (s.Cur != "money") Assert.IsNotNull(ItemLooks.GOODS_LOOKS[s.CurArt], $"{s.Name}: thiếu icon tiền");
                var seen = new HashSet<string>();
                foreach (var d in s.Goods)
                {
                    Assert.IsNotNull(ItemLooks.Goods(d.Id), $"{s.Name}: món {d.Id} không có dữ liệu hiển thị");
                    Assert.IsTrue(seen.Add(d.Id), $"{s.Name}: món {d.Id} bày hai lần");
                    // Món đổi bằng món (ShopGood.Cost, tiệm Chiết Xung Xã theo equip_shop 3079) được giá tiền 0
                    Assert.IsTrue(d.Price != null && (d.Price > 0 || d.Cost != null && d.Price == 0) && d.Price == System.Math.Floor(d.Price.Value), $"{s.Name}: món {d.Id} phải có giá nguyên dương");
                    Assert.IsFalse(d.Id.StartsWith("mat_tich_") || d.Id.StartsWith("linh_thach"), $"{s.Name}: {d.Id} không phải món hàng");
                    // Chỉ bày món game đã có công dụng
                    Assert.IsFalse(Shops.UseLine(d.Id, true).Contains("bản sau"), $"{s.Name}: {d.Id} chưa có công dụng mà vẫn bày");
                }
            }

            // Giá linh thạch: món có trong Ngự Các JX2 lấy xu × 2; món riêng của game giữ giá cũ
            var lsT = new (string id, double price)[]
            {
                (Economy.PILL, 10), (Economy.PILL_DAI, 32),
                // Tiêu Kiếp Tán: 15 linh thạch (chủ dự án chốt 02/01/2027; khóa 90, đúng LSK_RATE)
                (GiangHo.PK_PILL, 15),
                ("hat_bo_de_binh_dan", 3), ("hat_ho_lo", 4), ("hat_bo_de_vang", 8),
                ("loi_luan_hoi", 2000), ("mo_rong_ruong", 2000), ("mo_rong_tui", 200),
                // Mật Tịch JX2 (đợt MT1): giá xu ở Ngự Các JX2 × 2; Tiểu, Đại Nhân Sâm 4, 10 linh thạch (chủ dự án chốt 31/12/2026)
                ("tu_chan_yeu_quyet", 30), ("tieu_nhan_sam", 4), ("dai_nhan_sam", 10), ("nu_oa_tinh_thach", 2000), ("vo_ngan_thuy", 800),
                ("ma15", 400), ("ma49", 400), ("ma50", 400), ("ma34", 400), ("ma16", 300), ("ma19", 300), ("ma20", 300),
                // Bốn Kỳ Lân: ib.txt mục Bách Thú 400 xu × 2
                ("ma30001", 800), ("ma30002", 800), ("ma30003", 800), ("ma30004", 800),
                // Tàng Kiếm Anh Hùng Thiếp: 20 xu ở Sứ giả Tàng Kiếm × 2
                (TangKiem.TICKET, 40),
                // Túi Kim Xà: 150 xu (VNG 6/2013) × 2
                (KimXa.BAG, 300),
                // Kim Xà vòng 3: Bí Ngân Toản 120 xu, Bí Ngân Chùy 180, Luyện Lô Thiết cấp 3 1.800 (VNG 6/2013), Băng Tinh Thạch 90 (bingjingshi.lua) × 2
                (MonPhoBan.BI_NGAN_TOAN, 240), (MonPhoBan.BI_NGAN_CHUY, 360), (MonPhoBan.Llt(3), 3600), (MonPhoBan.BANG_TINH, 180),
                // Kim Xà vòng 4: Bao mảnh Thiên Thạch 1.000 xu, Đại Định Hồn 5.000 xu (ib.txt) × 2
                (MonPhoBan.BAO_MANH_TT, 2000), (MonPhoBan.DAI_DINH_HON, 10000),
                // Văn Sức: Lưu Kim 80 xu, Thiên Văn Thạch 50 xu (VNG 2018) × 2
                (VanSuc.LUU_KIM, 160), (VanSuc.THIEN_VAN, 100),
                // Thiên Kiêu Lệnh: Bao Nhỏ 10 lệnh 200 xu (20 xu một lệnh) × 2
                (ThuongHai.TKL, 40),
                // Hoàng Kim Đại Hồng Bao (trống): 20 xu (ib.txt dòng 147) × 2
                (TrangBiBo.HB_TRONG, 40),
                // Nguyên liệu nâng đồ chiến trường: Túi Thiên Thạch Tinh Thạch 1.800 xu, Cửu Thiên 3.000, Bạch Kim Hồng Bao trống 80, Định Hồn 2.000, Ngân Phiếu 1.000 (× 2)
                (TrangBiBoCt.TUI_TTTT, 3600), (TrangBiBoCt.CUU_THIEN, 6000), (TrangBiBoCt.BKHB_TRONG, 160), (TrangBiBoCt.DINH_HON, 4000), (TrangBiBoCt.NGAN_PHIEU, 2000),
                // Kích hoạt vũ khí cấp 76: Bàn Long bích 35 xu (ib.txt dòng 25), Tẩy Tủy đơn 140 xu (chủ dự án chốt) × 2
                (WeaponKf.BAN_LONG, 70), (WeaponKf.TAY_TUY, 280),
                // Tinh Lực Hoàn 100 xu, Tiểu Tinh Lực Hoàn 20 xu (ib.txt dòng 48, 49) × 2
                (TinhLuc.HOAN, 200), (TinhLuc.TIEU_HOAN, 40),
                // Ngoại trang (docs/thiet-ke/thoi-trang.md mục 5): ba gói VIP 600 xu, Khiêm Vũ 200 xu, ba rương hôn lễ 100 xu (× 2)
                (ThoiTrang.VIP_AH, 1200), (ThoiTrang.VIP_TKH, 1200), (ThoiTrang.VIP_TND, 1200), (ThoiTrang.KHIEM_VU, 400), (ThoiTrang.HL_Y, 200), (ThoiTrang.HL_TS, 200), (ThoiTrang.HL_CH, 200),
                // Kinh mạch: Bồi Nguyên Đơn 10 xu, Tứ Linh Quy Nguyên Đơn 20 xu (ib.txt dòng 82, 83) × 2
                (KinhMach.BOI_NGUYEN, 20), (KinhMach.TU_LINH, 40), (KinhMach.TU_LINH_HOAN, 60), (KinhMach.DICH_CAN, 1200),
                // Dung Luyện Thạch 200 xu (ib.txt dòng 79) × 2
                (DungLuyen.DUNG_LUYEN_THACH, 400),
                // Chân Võ Hồn Thạch 900 xu (ib.txt trang 1) × 2
                (ChanVoData.HON_THACH, 1800),
                // Ma Đao Thạch cấp 1, 2, 3: 20, 40, 100 xu (VNG 24/08/2012) × 2
                (MonPhoBan.MDT_1, 40), (MonPhoBan.MDT_2, 80), (MonPhoBan.MDT_3, 200),
                // Đấu hồn 15 linh thạch một viên (chủ dự án chốt 27/12/2026, Data/SatKhi.cs)
                (SatKhi.DAU_HON, 15),
                // Quân Công Chương, Đại, Huy Hoàng: 10, 40, 200 xu (ib.txt mục Quân Cơ) × 2
                (LatVat.QC_CHUONG, 20), (LatVat.QC_DAI, 80), (LatVat.QC_HH, 400),
                // Bát Quái: Linh Thạch bao cấp 7 888 xu (ib.txt dòng 50); Vòng Thái Hư 10, Thần Mộc, Tử Kim 20, phôi Thiên Địa Huyền Hoàng 150 xu [Đ] × 2
                (BatQuai.BAO7, 1776), (BatQuai.THAN_MOC, 40), (BatQuai.TU_KIM, 40),
                // Ngôi Sao May Mắn 50 xu, Nữ Oa Bảo Hạp 2 xu (ib.txt mục Lạc Viên) × 2
                (NgoiSao.SAO, 100), (NgoiSao.NU_OA, 4),
                // Sư môn mật thất lệnh: vật phẩm thu phí của server không có giá xu, giá đề xuất 10 linh thạch [Đ] (Data/MatThat.cs)
                (MatThat.LENH, 10),
                // Bát Quái vòng 3: Xích Thiết Tinh 5 xu [Đ] × 2
                (BatQuai.XICH_THIET, 10),
                // Bát Quái vòng 4: Thiên Cơ Toàn 1200 xu (ib.txt dòng 42); Thiên Cơ đồ 600, Túi Bảo Thạch 30, Vạn Bảo đồ 100 xu [Đ] × 2
                (BatQuai.THIEN_CO_TOAN, 2400), (BatQuai.THIEN_CO_DO, 1200), (BatQuai.TUI_BAO_THACH, 60), (BatQuai.VAN_BAO_DO, 200),
                // Thông Thiên Lệnh 20 xu như Thiên Kiêu Lệnh [Đ] × 2
                (ThongThien.TTL, 40),
                // Cường Tam Thanh 16, Cường Lục Thần 12, Tam Thanh Tiên Đơn 32, Lục Thần Tiên Đơn 24 xu (ib.txt mục Bảo Đường) × 2 (Data/UyThac.cs)
                (UyThac.TT2, 32), (UyThac.LT2, 24), (UyThac.TT3, 64), (UyThac.LT3, 48),
                // Xuyên Vân Tiễn Nhỏ 7, Lớn 70, túi chìa khóa vàng Lương Sơn 150, 750 xu (Data/HoangKimGoi.cs, giá quy đổi [Đ])
                (HoangKimGoi.XVT_NHO, 14), (HoangKimGoi.XVT_LON, 140), (HoangKimGoi.KEY_BAO_10, 300), (HoangKimGoi.KEY_BAO_50, 1500),
                // Túi thuốc 100 bình 20, 25, 25 xu, Bao Cửu Chuyển 360 xu (ib.txt trang Thái Hoa, Data/PotBags.cs) × 2
                (PotBags.VAN_VAT, 40), (PotBags.HAC_NGOC, 50), (PotBags.SINH_SINH, 50), (PotBags.CUU_CHUYEN, 720),
                // Thái Dịch Đồ (hộp) 25 xu, (rương) 250 xu ở mục Thông Thiên (Data/ThaiDich.cs)
                (ThaiDich.HOP, 50), (ThaiDich.RUONG, 500),
            };
            foreach (var v in BatQuai.VONG) lsT = lsT.Append((v, 20.0)).ToArray();
            // Phôi 45 xu (chủ dự án giảm 70% từ 150 xu ngày 31/12/2026); phôi linh khí 119 cùng giá phôi 120 (chủ dự án chốt 27/12/2026)
            foreach (var ph in BatQuai.PHOI) lsT = lsT.Append((ph.Id, 90.0)).ToArray();
            foreach (var ph in BatQuai.PHOI_LE) lsT = lsT.Append((ph, 90.0)).ToArray();
            // Đồ [Vô] và Túi Linh thạch tự chọn cấp 8: 5.000 linh thạch mỗi món (chủ dự án chốt 02/01/2027)
            foreach (var ph in BatQuai.PHOI_VO) lsT = lsT.Append((ph, 5000.0)).ToArray();
            lsT = lsT.Append((BatQuai.TC8, 5000.0)).ToArray();
            // Túi Linh thạch tự chọn cấp 1 tới 7 (chủ dự án chốt 31/12/2026)
            for (int i = 0; i < 7; i++) lsT = lsT.Append((BatQuai.TC_BAG[i], new[] { 3.0, 8, 25, 70, 150, 400, 750 }[i])).ToArray();
            // Túi Yếu Quyết bậc Thường mỗi hệ phái một ô: 5 linh thạch, 30 linh thạch khóa (chủ dự án chốt 31/12/2026)
            foreach (var id in Shops.NGU_CAC_YQ) lsT = lsT.Append((id, 5.0)).ToArray();

            foreach (var (id, price) in lsT)
            {
                Assert.AreEqual(price, Good(Shops.NGU_CAC, id).Price, $"Ngự Các: giá {id}");
                // Ngự Các khóa gấp LSK_RATE, cả đan ủy thác (chủ dự án chốt 31/12/2026)
                Assert.AreEqual(price * Shops.LSK_RATE, Good(Shops.NGU_CAC_KHOA, id).Price, $"Ngự Các khóa: giá {id}");
            }
            // Tỉ giá 1 linh thạch = 6 linh thạch khóa; Tiểu Nhân Sâm 24, Đại Nhân Sâm 60 linh thạch khóa (chủ dự án chốt 31/12/2026)
            Assert.AreEqual(6, Shops.LSK_RATE);
            Assert.AreEqual(24, Good(Shops.NGU_CAC_KHOA, "tieu_nhan_sam").Price); Assert.AreEqual(60, Good(Shops.NGU_CAC_KHOA, "dai_nhan_sam").Price);
            Assert.AreEqual(60, Good(Shops.NGU_CAC_KHOA, Economy.PILL).Price); Assert.AreEqual(192, Good(Shops.NGU_CAC_KHOA, Economy.PILL_DAI).Price);
            Assert.AreEqual(Shops.NGU_CAC_GOODS.Length, lsT.Length, "bảng giá phải phủ mọi món");
            // Mục của Ngự Các JX2
            Assert.AreEqual("Lạc Viên", Shops.NguCacTab("hat_ho_lo")); Assert.AreEqual("Bảo Đường", Shops.NguCacTab(Economy.PILL));
            Assert.AreEqual("Cửu Huyền", Shops.NguCacTab("loi_luan_hoi")); Assert.AreEqual("Thông Thiên", Shops.NguCacTab("mo_rong_ruong"));
            Assert.AreEqual("Kỳ Trân Các", Shops.NguCacTab(KimXa.BAG));
            Assert.AreEqual("Kỳ Trân Các", Shops.NguCacTab(VanSuc.LUU_KIM)); Assert.AreEqual("Kỳ Trân Các", Shops.NguCacTab(VanSuc.THIEN_VAN));
            Assert.AreEqual("Cửu Huyền", Shops.NguCacTab("tu_chan_yeu_quyet")); Assert.AreEqual("Cửu Huyền", Shops.NguCacTab("vo_ngan_thuy"));
            Assert.AreEqual("Bách Thú", Shops.NguCacTab("ma15")); Assert.AreEqual("Bảo Đường", Shops.NguCacTab(GiangHo.PK_PILL));
        }

        /* ---------------- Lệnh mua ---------------- */

        [Test]
        public void MuaMotMon()
        {
            var g = NewGame(lsK: 1000); var c = g.C; double rev = g.Rev;
            Assert.AreEqual(1000, g.ShopBalance(Shops.NGU_CAC_KHOA)); Assert.AreEqual(0, g.ShopBalance(Shops.NGU_CAC));
            Assert.IsTrue(g.BuyGoods(Shops.NGU_CAC_KHOA, "hat_ho_lo", 1), "đủ tiền mà không mua được");
            Assert.AreEqual(976, c.LsK, "trừ sai linh thạch khóa: 4 linh thạch × 6");
            Assert.AreEqual(1, c.Mats["k_hat_ho_lo"], "món của Ngự Các khóa phải cất ở khóa k_");
            Assert.AreEqual(0, c.Mats["hat_ho_lo"], "món khóa không được lẫn vào phần tự do");
            Assert.IsTrue(g.Rev > rev, "mua xong phải tăng Rev để bảng vẽ lại");
            Assert.IsTrue(g.Events.Exists(e => e is LogEvent l && l.Text.Contains(ItemLooks.Goods("hat_ho_lo").Name) && l.Text.Contains("Ngự Các (khóa)")), "thiếu dòng nhật ký");
            Assert.AreEqual(1, g.GoodsHave("hat_ho_lo", true)); Assert.AreEqual(0, g.GoodsHave("hat_ho_lo", false));
        }

        [Test]
        public void MuaNhieuVaThieuTien()
        {
            // Số lượng lớn hơn 1
            var g = NewGame(lsT: 500); var c = g.C;
            Assert.IsTrue(g.BuyGoods(Shops.NGU_CAC, "hat_bo_de_vang", 5));
            Assert.IsTrue(c.LsT == 460 && c.Mats["hat_bo_de_vang"] == 5 && c.Mats["k_hat_bo_de_vang"] == 0, "mua 5 hạt ở Ngự Các: 40 linh thạch, không khóa");
            Assert.IsTrue(g.BuyGoods(Shops.NGU_CAC, "hat_bo_de_vang", 2) && c.Mats["hat_bo_de_vang"] == 7 && c.LsT == 444, "mua thêm phải cộng dồn");

            // Thiếu tiền: không trừ, không cho món, có lý do
            double rev = g.Rev;
            Assert.IsFalse(g.BuyGoods(Shops.NGU_CAC, "loi_luan_hoi", 1), "thiếu linh thạch mà vẫn mua được");
            Assert.IsTrue(c.LsT == 444 && c.Mats["loiLuanHoi"] == 0 && g.Rev == rev, "mua hụt không được đổi state");
            StringAssert.Contains("Không đủ linh thạch", g.BuyGoodsWhy(Shops.NGU_CAC, new[] { new KeyValuePair<string, double>("loi_luan_hoi", 1) }));
            // Linh thạch khóa không trả thay linh thạch thường và ngược lại
            c.LsK = 99999; Assert.IsFalse(g.BuyGoods(Shops.NGU_CAC, "loi_luan_hoi", 1), "Ngự Các không nhận linh thạch khóa");
            c.LsK = 0; c.LsT = 99999; Assert.IsFalse(g.BuyGoods(Shops.NGU_CAC_KHOA, "hat_ho_lo", 1), "Ngự Các khóa không nhận linh thạch thường");

            // Số lượng sai, món lạ, món không bày ở quầy, cửa hàng lạ
            foreach (var n in new[] { 0, -1, 1.5, double.NaN, Shops.BUY_MAX + 1 }) Assert.IsFalse(g.BuyGoods(Shops.NGU_CAC, "hat_ho_lo", n), $"số lượng {n} phải bị từ chối");
            Assert.IsFalse(g.BuyGoods(Shops.NGU_CAC, "khong_co", 1)); Assert.IsFalse(g.BuyGoods(Shops.NGU_CAC, null, 1));
            Assert.IsFalse(g.BuyGoods(Shops.NGU_CAC, "bua_x2_kn", 1), "bùa chưa có công dụng, Ngự Các không bày");
            Assert.IsFalse(g.BuyGoods(Shops.NGU_CAC, "mat_tich_0", 1), "bìa mật tịch không phải món hàng");
            Assert.IsFalse(g.BuyGoods("linh_phuong", "hat_ho_lo", 1), "quầy cũ đã bỏ");
            Assert.AreEqual(99999, c.LsT, "các lần mua hụt không được trừ tiền");
        }

        [Test]
        public void MonChuaDinhGiaKhongBan()
        {
            // Hiện không món nào thiếu giá; lệnh mua vẫn phải chặn món có Price null (giá bỏ trống khi rút một món khỏi bán)
            var g = NewGame(lsT: 99999); var d = Good(Shops.NGU_CAC, "hat_ho_lo"); double? keep = d.Price;
            try
            {
                d.Price = null;
                Assert.IsFalse(g.BuyGoods(Shops.NGU_CAC, "hat_ho_lo", 1), "món chưa định giá mà vẫn mua được");
                StringAssert.Contains("chưa bán", g.BuyGoodsWhy(Shops.NGU_CAC, new[] { new KeyValuePair<string, double>("hat_ho_lo", 1) }));
                Assert.IsTrue(g.C.LsT == 99999 && g.C.Mats["hat_ho_lo"] == 0);
            }
            finally { d.Price = keep; }
        }

        [Test]
        public void MuaCaGio()
        {
            // Cả giỏ một lượt: đủ thì mua hết, thiếu thì không mua dòng nào
            var g = NewGame(lsK: 200); var c = g.C;
            var cart = new List<KeyValuePair<string, double>> { new KeyValuePair<string, double>("hat_bo_de_vang", 3), new KeyValuePair<string, double>(Economy.PILL, 2) };
            Assert.IsFalse(g.BuyGoods(Shops.NGU_CAC_KHOA, cart), "giỏ 264 linh thạch khóa (3 × 48 + 2 × 60), chỉ có 200");
            Assert.IsTrue(c.LsK == 200 && c.Mats["k_hat_bo_de_vang"] == 0 && c.Mats["k_" + Economy.PILL] == 0, "giỏ hụt không được mua dở");
            c.LsK = 264;
            Assert.IsNull(g.BuyGoodsWhy(Shops.NGU_CAC_KHOA, cart));
            Assert.IsTrue(g.BuyGoods(Shops.NGU_CAC_KHOA, cart));
            Assert.IsTrue(c.LsK == 0 && c.Mats["k_hat_bo_de_vang"] == 3 && c.Mats["k_" + Economy.PILL] == 2, "giỏ đủ tiền phải mua hết");
            Assert.IsFalse(g.BuyGoods(Shops.NGU_CAC_KHOA, new List<KeyValuePair<string, double>>()), "giỏ trống");
        }

        [Test]
        public void MuaNgua()
        {
            // Ngựa Bách Thú: vào ô thú cưỡi, không vào c.Mats; mỗi con mua một lần; ngựa riêng phái chỉ phái đó mua
            var g = NewGame(lsT: 2000, lsK: 9000); var c = g.C;
            StringAssert.Contains("một con", g.BuyGoodsWhy(Shops.NGU_CAC, new[] { new KeyValuePair<string, double>("ma15", 2) }));
            Assert.IsTrue(g.BuyGoods(Shops.NGU_CAC, "ma15", 1));
            Assert.IsTrue(g.HasMount("ma15") && c.Mats["ma15"] == 0 && c.LsT == 1600, "ngựa phải vào ô thú cưỡi");
            Assert.AreEqual("ma15", c.Mount, "ô trống thì đặt luôn con vừa mua");
            Assert.IsFalse(g.BuyGoods(Shops.NGU_CAC, "ma15", 1), "đã có mà vẫn mua được");
            Assert.IsTrue(g.BuyGoods(Shops.NGU_CAC_KHOA, "ma16", 1) && g.HasMount("ma16") && c.LsK == 9000 - 1800, "Ngự Các khóa cũng bán ngựa (300 linh thạch × 6)");
            var bm = Mounts.Get("ma34");
            if (bm.Sect != null && bm.Sect != c.Sect) StringAssert.Contains("cưỡi được", g.BuyGoodsWhy(Shops.NGU_CAC, new[] { new KeyValuePair<string, double>("ma34", 1) }));
            Assert.AreEqual(-1, System.Array.IndexOf(Shops.HELD, "ma15"), "ngựa không nằm trong hành trang");
        }

        [Test]
        public void LoiLuanHoiDungDuocNgay()
        {
            // Lõi Luân Hồi mua ở Ngự Các cộng vào đúng khóa mà trùng sinh đọc
            var g = NewGame(lsT: 4000); var c = g.C;
            Assert.IsTrue(g.BuyGoods(Shops.NGU_CAC, "loi_luan_hoi", 2));
            Assert.IsTrue(c.Mats["loiLuanHoi"] == 2 && c.Mats["loi_luan_hoi"] == 0 && c.LsT == 0, "Lõi Luân Hồi phải vào khóa loiLuanHoi");
            Assert.AreEqual(2, g.GoodsHave("loi_luan_hoi", false));
            // Đủ điều kiện còn lại thì trùng sinh thấy lõi vừa mua
            var k = Economy.RebirthCost(c.Rebirth); c.Lvl = Economy.REBIRTH_LEVEL; c.Money = k.Money; c.LsT = k.LsT;
            Assert.IsTrue(k.Core <= 2 && g.CanRebirth(), "lõi mua ở Ngự Các phải dùng được cho trùng sinh");
        }

        [Test]
        public void DongCongDungVaDanhSachMon()
        {
            // Dòng công dụng lấy từ dữ liệu cửa hàng, số theo hằng
            Assert.AreEqual("Dùng: cộng 8 giờ treo máy lúc rời game.", Shops.UseLine(Economy.PILL, true));
            Assert.AreEqual("Dùng: cộng 8 giờ treo máy lúc rời game, kinh nghiệm trong thời gian đó nhân 1,5.", Shops.UseLine(Economy.PILL_DAI, false));
            Assert.AreEqual("Dùng khi trùng sinh.", Shops.UseLine("loi_luan_hoi", true));
            StringAssert.StartsWith("Đổi Chân Quyển ở Nhà Sưu Tầm Mật Tịch", Shops.UseLine("manh_mat_tich", true), "Mảnh Mật Tịch đổi được Chân Quyển từ vòng M3 (Data/MatTichNguon.UseLine)");
            Assert.AreEqual("Dùng: tu vi +1.000 để tọa thiền luyện mật tịch.", Shops.UseLine("tu_chan_yeu_quyet", true));
            Assert.AreEqual("Công dụng sẽ mở ở bản sau.", Shops.UseLine("bua_x2_kn", false));
            Assert.IsTrue(Shops.Usable(Economy.PILL) && Shops.Usable(Economy.PILL_DAI) && !Shops.Usable("loi_luan_hoi") && Shops.Usable("tu_chan_yeu_quyet") && Shops.Usable("dai_nhan_sam") && !Shops.Usable("nu_oa_tinh_thach"));
            // Danh sách món cho Túi đồ: món đang bán trừ ngựa, rồi món của hai quầy cũ (người đã mua vẫn thấy); không lặp, đan ủy thác đứng đầu
            Assert.AreEqual(719 + Shops.NGU_CAC_YQ.Length, Shops.HELD.Length, "21 món của tài liệu thiết kế, hai món đan, ba loại hạt giống, Anh Hùng Thiếp, ba vật phẩm nhiệm vụ, Rương đưa thư, Tiêu Kiếp Tán, Túi Kim Xà, hai rương Năng động, 25 khắc bản Văn Sức, Lưu Kim, Thiên Văn Thạch, Thiên Kiêu Lệnh, hai Thái Nhất quyển, tám phụ liệu Chiết Xung Xã, hai rương Sao chép Kiếm Đãng, Thiết Tinh cấp 1 và cấp 3, Ma Tinh, hai Hoàng Kim Đại Hồng Bao, Cổ Linh Thạch, Thái Nhất Lệnh, Thiên Cang Lệnh, Thiên Môn Kim Lệnh, Hỏa Phụng Linh, 11 nguyên liệu nâng đồ chiến trường, bảy Túi tùy thân boss sư môn, 42 tàn quyển trấn phái, Sổ tay chế tạo vũ khí, 12 hộp vũ khí cấp 76 chưa giám định, bốn vật liệu Kích hoạt, Tủ áo Thiên Biến Tiếu, ba Vé Tiếu Y, ba gói VIP ngoại trang, Khiêm Vũ Ngoại Trang Bao, hai rương hôn lễ, rương lễ phục chủ hôn, hai thuốc tinh lực, Lôi Hổ Tinh Phách, Hoang Hỏa Lưu Kim, Ngưng Băng Quyết, tám vật liệu uẩn linh (Cổ Linh Ngọc, Khắc bản, ba Thiên Huyễn Khắc Bản, ba Tinh Hoa Uẩn Linh), mười món nhiệm vụ chuỗi Hỏa Phụng, 14 món bảng thưởng phó bản, 18 nguyên liệu Kim Xà vòng 3, bốn món cường hóa Kim Xà vòng 4, 74 món Sự kiện tháng (hộp, Tiêu Dao Ngọc, 72 món của 12 tháng), 42 món Đá quý (36 viên, 6 túi), sáu vật phẩm danh vọng ba phe, Túi Quà Võ Lâm, bảy món Kinh mạch, ba món Mật tịch vòng M3 (Túi mật tịch sư môn cao cấp, Phiếu Đổi Mật Tịch Siêu Cấp, Mảnh Mật Tịch Siêu Cấp 90), Mảnh Mật Tịch 99 của vòng M7, 19 món Dung Luyện (16 nguyên liệu và đá, hai đá chưa tên, Dung Luyện Thạch), bốn món Chân Võ (Chân Quyển Tinh Hoa, Quán Thông Quyển, Chân Võ Thủ Ký, Chân Võ Hồn Thạch), ba Ma Đao Thạch, hai món sát khí (Đấu hồn, Nghịch Lân), 31 món lặt vặt nhóm B (15 thuốc Ngũ Hoa, Thất Hoa, ba bánh ít, bốn Quân Công, Mảnh Thú Cưỡi, phù chỉ, bảy Nguyên Thạch), Phiếu Đổi Ngoại Trang, chín món Thế Lực Ba Phe (Lưu Li Kim, Linh Thiết, Phối Phương Trang Sức Hào Hiệp, Linh Ngọc, Lôi Viêm Thạch, Bích Ngọc Linh Lung, Tiên Ngọc Linh Hoàn, hai vật phẩm danh vọng thế lực), 12 món Bát Quái (Tụ Linh Đỉnh, tám Vòng Thái Hư, Thần Mộc, Tử Kim, Linh Thạch bao cấp 7), sáu món Ngôi Sao, Bảo Hạp (Ngôi Sao May Mắn, Nữ Oa Bảo Hạp, Võ Lâm Bảo Hạp, ba chìa khóa), bốn món Võ Lâm Sứ Giả (Võ Lâm Hoàng Kim Lệnh, Thần Nông Đơn, Bát Nhã Chứng Thư, Ngự dụng bạch ngọc thạch), 22 món Mật thất sư môn (21 tín vật, Sư môn mật thất lệnh dùng tranh lệnh bài sư môn), 121 món sát thủ (Mặt nạ Sát Thủ Đường, Sát Thủ Lệnh, Pháo hoa đưa tin, Mảnh mật tịch thất lạc, 117 Tàng Bảo Đồ theo chỗ chôn), bảy món Boss Hoàng Kim, Thần Tài Bảo Rương (Lương Sơn Mật Bảo Rương, Chìa khóa vàng Lương Sơn, Mộc, Tàng, Kim, Bạch Kim, Thần Tài Bảo Rương), 16 món Bát Quái vòng 3, 4 (Xích Thiết Tinh, Nguyệt Hoa, Bảo Điển, chín Nguyên Thạch, Thiên Cơ Toàn, Thiên Cơ đồ, Túi Bảo Thạch, Vạn Bảo đồ), mười món lô Hoàng Kim A (Tiểu Bạch Câu Hoàn, hai Truyền Công Đơn, Võ Lâm Báo Mới, Sư Môn Lệnh Kỳ, Quân Công Bài, Bao Tinh Thạch Thiên Thạch, Mảnh Bạch Kim, Đại Tụ Linh Hoàn, Tụ Linh Tiên Đơn), 17 món chưa có lô 3 (tám Tam Thanh, Lục Thần, bốn mảnh giày, phi phong Kim Xà, Rương Trấn Phái, ba món ăn cấp 6, Túi Đá Quý Cấp 7), hai món dễ còn lại (Võ Lâm Bảo Điển, Điểm Tinh Ngọc-Nhỏ), mười món Chìa Khóa Vàng và gọi hào kiệt Lương Sơn (bốn Cường hóa quyển, Lương Sơn tín vật, ba Xuyên Vân Tiễn, hai túi chìa khóa vàng Lương Sơn), hai món của chuỗi Phạm Trọng Yêm (Thiêu tửu, Măng xào), năm vật phẩm kỹ năng sống của chuỗi Kiếm Môn quan (Hoàng Liên, Nhiễu Minh Đậu, Bích Huyết Sa, Hắc Khuyển Linh Huyết, Huyền Hạc Linh Huyết), bốn món của chuỗi Phong Đô (Phá Ma Chú, Xá Lợi Kim Đơn, Thiên Phật Châu, Chiết Xung Bút), bảy nguyên liệu quân dụng của hoạt động cuối tuần, hai đồ kỹ năng sống của chuỗi Tây Bắc (Lãnh trùng tơ, Da Sư tử), hai món của chuỗi Tiếu Ngạo (Ngọc Linh Tán, Lộ Thủy), Cuộn Băng của chuỗi nhập môn Dương Môn, ba vật phẩm của việc thế giới nhỏ (Cát Cánh, Xạ hương, Túy Mộng Tửu), bốn túi thuốc Ngự Các (ba túi 100 bình, Bao Cửu Chuyển), Huyền Thạch của Tụ Bảo Trai, bốn món Thái Dịch (đồ, phổ, hộp, rương), bảy Túi Linh thạch tự chọn cấp 1 tới 7, túi Yếu Quyết bậc Thường của từng hệ phái, Thẻ Tiền Đồ của danh hiệu, Nhân Sâm (Vô), Túi Ngọc Lười của Sự kiện tháng, hai Túi Uẩn Linh tự chọn cấp 6, 7, Túi Linh thạch tự chọn cấp 8, Tu Luyện Châu");
            Assert.AreEqual("Dùng: giảm 1 điểm PK.", Shops.UseLine(GiangHo.PK_PILL, true)); Assert.IsTrue(Shops.Usable(GiangHo.PK_PILL));
            // Giá in bằng tiền của game (2 vàng JX2 là 200 bạc), cùng cách in với bảng Hành Cước
            Assert.AreEqual("Đổi yếu quyết ở Hành Cước Thương Nhân (Biện Kinh, Tương Dương, Thành Đô, cả ngày): 2 tấm và 200 bạc một cuốn.", Shops.UseLine("lenh_bai_vodang", false));
            Assert.AreEqual(Economy.PILL, Shops.HELD[0]);
            Assert.AreEqual(Shops.HELD.Length, new HashSet<string>(Shops.HELD).Count);
            // Túi Yếu Quyết bán ở Ngự Các lấy tên, tranh qua ItemLooks.Goods (Pouches.Look), không nằm trong GOODS_LOOKS
            foreach (var id in Shops.HELD) { Assert.IsNotNull(Pouches.IsPouch(id) ? ItemLooks.Goods(id) : ItemLooks.GOODS_LOOKS[id], id); Assert.AreEqual("k_" + Shops.MatKey(id, false), Shops.MatKey(id, true)); }
            Assert.IsTrue(Shops.MatKey("loi_luan_hoi", false) == "loiLuanHoi" && Shops.MatKey("tieu_nhan_sam", true) == "k_tieu_nhan_sam" && Shops.MatKey("mon_la", true) == "k_mon_la");
        }

        [Test]
        public void LuuVaNapLai()
        {
            // Không đổi cấu trúc Char: món mua nằm trong mats, lưu rồi nạp lại còn nguyên
            var g = NewGame(lsK: 2000, lsT: 3000); var c = g.C;
            Assert.IsTrue(g.BuyGoods(Shops.NGU_CAC_KHOA, "hat_ho_lo", 3) && g.BuyGoods(Shops.NGU_CAC, "hat_ho_lo", 4) && g.BuyGoods(Shops.NGU_CAC, "mo_rong_ruong", 1));
            string raw = SaveFile.Serialize(c); var r = SaveFile.Parse(raw, NOW);
            Assert.IsNotNull(r, "save có món cửa hàng không nạp lại được");
            Assert.IsTrue(r.Mats["k_hat_ho_lo"] == 3 && r.Mats["hat_ho_lo"] == 4 && r.Mats["mo_rong_ruong"] == 1, "món đã mua mất sau khi nạp lại");
            Assert.IsTrue(r.LsK == 2000 - 72 && r.LsT == 3000 - 16 - 2000, "số dư lệch sau khi nạp lại");
            Assert.AreEqual(SaveFile.Serialize(r), SaveFile.Serialize(SaveFile.Parse(SaveFile.Serialize(r), NOW)), "nạp lại làm đổi dữ liệu");
        }
    }
}
