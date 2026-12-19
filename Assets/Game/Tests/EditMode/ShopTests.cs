// Cửa hàng linh thạch (Linh Phường, Thiên Khố): dữ liệu hiển thị của món hàng (docs/thiet-ke/giao-dien/vat-pham-linh-thach.md mục 4),
// bảng giá (docs/thiet-ke/kinh-te.md mục 4, chốt 19/12/2026) và lệnh mua Game.BuyGoods.
using System.Collections.Generic;
using System.IO;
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
        const double NOW = 1765900000000;

        static Game NewGame(double lsK = 0, double lsT = 0)
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); c.LsK = lsK; c.LsT = lsT;
            return new Game(c, 1);
        }

        static ShopGood Good(string shop, string id) => Shops.Good(Shops.Of(shop), id);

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
                Assert.IsTrue(words >= 2 && words <= 4, $"{d.Name}: {words} chữ, cần 2 đến 4");
                Assert.IsTrue(len > 0 && len <= 120 && dots >= 1 && dots <= 2, $"{d.Name}: lời dẫn {len} ký tự, {dots} câu");
                Assert.AreEqual(kv.Key, d.Art, $"{d.Name}: tranh");
                Assert.IsFalse(string.IsNullOrEmpty(d.Kind), $"{d.Name}: thiếu tên món");
                Assert.IsTrue(d.Quality >= 0 && d.Quality <= 4, $"{d.Name}: phẩm chất {d.Quality}");
                Assert.IsTrue(names.Add(d.Name), $"{d.Name}: trùng tên món hàng khác");
            }
            Assert.AreEqual(25, ItemLooks.GOODS_LOOKS.Count, "23 dòng của bảng mục 4 cộng hai món đan ủy thác");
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
            string dir = Path.Combine(root, "Assets", "Game", "Art", "Items", "Resources", "Items");
            if (!Directory.Exists(dir)) { Assert.Ignore("không có thư mục tranh đồ"); return; }
            var ids = new List<string>();
            foreach (var kv in ItemLooks.GOODS_LOOKS) ids.Add(kv.Value.Art);
            foreach (var m in ItemLooks.MAT_TICH_LOOKS) ids.Add(m.Art);
            Assert.AreEqual(30, ids.Count, "28 tranh của đợt đầu cộng hai món đan ủy thác");
            foreach (var id in ids)
            {
                Assert.IsTrue(File.Exists(Path.Combine(dir, id + ".png")), $"thiếu {id}.png");
                Assert.IsTrue(File.Exists(Path.Combine(dir, id + "_s.png")), $"thiếu {id}_s.png");
            }
        }

        /* ---------------- Bảng hàng và giá ---------------- */

        [Test]
        public void HangVaGia()
        {
            var lp = Shops.Of(Shops.LINH_PHUONG); var tk = Shops.Of(Shops.THIEN_KHO);
            Assert.IsTrue(lp != null && lp.Cur == "lsK" && lp.Locks && lp.Name == "Linh Phường", "Linh Phường nhận linh thạch khóa, hàng bị khóa");
            Assert.IsTrue(tk != null && tk.Cur == "lsT" && !tk.Locks && tk.Name == "Thiên Khố", "Thiên Khố nhận linh thạch thường");
            Assert.AreEqual(15, lp.Goods.Length, "Linh Phường bán 13 món của tài liệu thiết kế cộng hai món đan ủy thác");
            Assert.AreEqual(14, tk.Goods.Length, "Thiên Khố bán 5 món quầy cố định, mảnh Lõi, Lõi, 5 ngũ hành thạch và hai món đan ủy thác");

            foreach (var s in Shops.ALL)
            {
                Assert.IsNotNull(ItemLooks.GOODS_LOOKS[s.CurArt], $"{s.Name}: thiếu icon tiền");
                var seen = new HashSet<string>();
                foreach (var d in s.Goods)
                {
                    Assert.IsNotNull(ItemLooks.GOODS_LOOKS[d.Id], $"{s.Name}: món {d.Id} không có trong GOODS_LOOKS");
                    Assert.IsTrue(seen.Add(d.Id), $"{s.Name}: món {d.Id} bày hai lần");
                    Assert.IsTrue(d.Price != null && d.Price > 0 && d.Price == System.Math.Floor(d.Price.Value), $"{s.Name}: món {d.Id} phải có giá nguyên dương");
                    Assert.IsFalse(d.Id.StartsWith("mat_tich_") || d.Id.StartsWith("linh_thach"), $"{s.Name}: {d.Id} không phải món hàng");
                }
            }

            // Món có ở cả hai quầy: giá linh thạch khóa bằng 10 lần giá linh thạch, cùng cờ đề xuất
            Assert.AreEqual(10, Shops.LSK_RATE); int both = 0;
            foreach (var d in lp.Goods)
            {
                var o = Shops.Good(tk, d.Id); if (o == null) continue; both++;
                // Đan ủy thác có giá chủ dự án đặt riêng cho từng quầy, không theo luật nhân 10
                if (d.Id == Economy.PILL || d.Id == Economy.PILL_DAI) continue;
                Assert.AreEqual(o.Price * 10, d.Price, $"{d.Id}: giá khóa phải bằng 10 lần giá linh thạch");
                Assert.AreEqual(o.Proposed, d.Proposed, $"{d.Id}: cờ giá đề xuất lệch giữa hai quầy");
            }
            Assert.AreEqual(6, both, "bốn món mật tịch và hai món đan ủy thác bán ở cả hai quầy");
            Assert.IsNull(Shops.Good(lp, "nu_oa_tinh_thach"), "Nữ Oa Tinh Thạch chỉ bán ở Thiên Khố");
            Assert.IsNull(Shops.Good(lp, "loi_luan_hoi"), "Lõi Luân Hồi chỉ bán ở Thiên Khố");

            // Đúng từng số (kinh-te.md mục 4, 19/12/2026): giá linh thạch; true là giá đề xuất chờ duyệt
            var lsT = new (string id, double price, bool proposed)[]
            {
                ("tu_chan_yeu_quyet", 12, false), ("tieu_nhan_sam", 40, false), ("dai_nhan_sam", 120, false), ("vo_ngan_thuy", 400, false),
                ("nu_oa_tinh_thach", 1600, false), ("manh_loi_luan_hoi", 200, true), ("loi_luan_hoi", 2000, true),
                (Economy.PILL, 10, false), (Economy.PILL_DAI, 25, false),
                ("ngu_hanh_kim", 140, true), ("ngu_hanh_moc", 140, true), ("ngu_hanh_thuy", 140, true), ("ngu_hanh_hoa", 140, true), ("ngu_hanh_tho", 140, true),
            };
            foreach (var (id, price, proposed) in lsT)
            {
                var d = Shops.Good(tk, id); Assert.IsNotNull(d, $"Thiên Khố thiếu {id}");
                Assert.AreEqual(price, d.Price, $"Thiên Khố: giá {id}"); Assert.AreEqual(proposed, d.Proposed, $"Thiên Khố: cờ đề xuất {id}");
            }
            var lsK = new (string id, double price, bool proposed)[]
            {
                ("tu_chan_yeu_quyet", 120, false), ("tieu_nhan_sam", 400, false), ("dai_nhan_sam", 1200, false), ("vo_ngan_thuy", 4000, false),
                ("loi_tai_thiet", 8000, false), ("da_cuong_hoa_cao", 600, false), (Economy.PILL, 500, false), (Economy.PILL_DAI, 1250, false),
                ("bua_x2_kn", 240, true), ("bua_may_man", 360, true), ("bua_bao_ho", 1000, true), ("giay_giam_dinh", 200, true),
                ("manh_mat_tich", 500, true), ("mo_rong_tui", 2000, true), ("mo_rong_ruong", 2000, true),
            };
            foreach (var (id, price, proposed) in lsK)
            {
                var d = Shops.Good(lp, id); Assert.IsNotNull(d, $"Linh Phường thiếu {id}");
                Assert.AreEqual(price, d.Price, $"Linh Phường: giá {id}"); Assert.AreEqual(proposed, d.Proposed, $"Linh Phường: cờ đề xuất {id}");
            }
            // Món của hệ thống Mật Tịch
            foreach (var id in new[] { "tu_chan_yeu_quyet", "tieu_nhan_sam", "dai_nhan_sam", "vo_ngan_thuy", "manh_mat_tich" }) Assert.IsTrue(Shops.Good(lp, id).MatTich, $"{id}: món Mật Tịch");
            Assert.IsTrue(Shops.Good(tk, "nu_oa_tinh_thach").MatTich && !Shops.Good(tk, "loi_luan_hoi").MatTich && !Shops.Good(lp, "bua_x2_kn").MatTich);
        }

        /* ---------------- Lệnh mua ---------------- */

        [Test]
        public void MuaMotMon()
        {
            var g = NewGame(lsK: 1000); var c = g.C; double rev = g.Rev;
            Assert.AreEqual(1000, g.ShopBalance(Shops.LINH_PHUONG)); Assert.AreEqual(0, g.ShopBalance(Shops.THIEN_KHO));
            Assert.IsTrue(g.BuyGoods(Shops.LINH_PHUONG, "tu_chan_yeu_quyet", 1), "đủ tiền mà không mua được");
            Assert.AreEqual(880, c.LsK, "trừ sai linh thạch khóa");
            Assert.AreEqual(1, c.Mats["k_tu_chan_yeu_quyet"], "món của Linh Phường phải cất ở khóa k_");
            Assert.AreEqual(0, c.Mats["tu_chan_yeu_quyet"], "món khóa không được lẫn vào phần tự do");
            Assert.IsTrue(g.Rev > rev, "mua xong phải tăng Rev để bảng vẽ lại");
            Assert.IsTrue(g.Events.Exists(e => e is LogEvent l && l.Text.Contains("Tu Chân Yếu Quyết") && l.Text.Contains("Linh Phường")), "thiếu dòng nhật ký");
            Assert.AreEqual(1, g.GoodsHave("tu_chan_yeu_quyet", true)); Assert.AreEqual(0, g.GoodsHave("tu_chan_yeu_quyet", false));
        }

        [Test]
        public void MuaNhieuVaThieuTien()
        {
            // Số lượng lớn hơn 1
            var g = NewGame(lsT: 500); var c = g.C;
            Assert.IsTrue(g.BuyGoods(Shops.THIEN_KHO, "tieu_nhan_sam", 5));
            Assert.IsTrue(c.LsT == 300 && c.Mats["tieu_nhan_sam"] == 5 && c.Mats["k_tieu_nhan_sam"] == 0, "mua 5 Tiểu Nhân Sâm ở Thiên Khố: 200 linh thạch, không khóa");
            Assert.IsTrue(g.BuyGoods(Shops.THIEN_KHO, "tieu_nhan_sam", 2) && c.Mats["tieu_nhan_sam"] == 7 && c.LsT == 220, "mua thêm phải cộng dồn");

            // Thiếu tiền: không trừ, không cho món, có lý do
            double rev = g.Rev;
            Assert.IsFalse(g.BuyGoods(Shops.THIEN_KHO, "vo_ngan_thuy", 1), "thiếu linh thạch mà vẫn mua được");
            Assert.IsTrue(c.LsT == 220 && c.Mats["vo_ngan_thuy"] == 0 && g.Rev == rev, "mua hụt không được đổi state");
            StringAssert.Contains("Không đủ linh thạch", g.BuyGoodsWhy(Shops.THIEN_KHO, new[] { new KeyValuePair<string, double>("vo_ngan_thuy", 1) }));
            // Linh thạch khóa không trả thay linh thạch thường và ngược lại
            c.LsK = 99999; Assert.IsFalse(g.BuyGoods(Shops.THIEN_KHO, "vo_ngan_thuy", 1), "Thiên Khố không nhận linh thạch khóa");
            c.LsK = 0; c.LsT = 99999; Assert.IsFalse(g.BuyGoods(Shops.LINH_PHUONG, "tu_chan_yeu_quyet", 1), "Linh Phường không nhận linh thạch thường");

            // Số lượng sai, món lạ, món không bày ở quầy, cửa hàng lạ
            foreach (var n in new[] { 0, -1, 1.5, double.NaN, Shops.BUY_MAX + 1 }) Assert.IsFalse(g.BuyGoods(Shops.THIEN_KHO, "tieu_nhan_sam", n), $"số lượng {n} phải bị từ chối");
            Assert.IsFalse(g.BuyGoods(Shops.THIEN_KHO, "khong_co", 1)); Assert.IsFalse(g.BuyGoods(Shops.THIEN_KHO, null, 1));
            Assert.IsFalse(g.BuyGoods(Shops.THIEN_KHO, "bua_x2_kn", 1), "Thiên Khố không bày bùa");
            Assert.IsFalse(g.BuyGoods(Shops.THIEN_KHO, "mat_tich_0", 1), "bìa mật tịch không phải món hàng");
            Assert.IsFalse(g.BuyGoods("cho_troi", "tieu_nhan_sam", 1));
            Assert.AreEqual(99999, c.LsT, "các lần mua hụt không được trừ tiền");
        }

        [Test]
        public void MonChuaDinhGiaKhongBan()
        {
            // Hiện không món nào thiếu giá; lệnh mua vẫn phải chặn món có Price null (giá bỏ trống khi rút một món khỏi bán)
            var g = NewGame(lsT: 99999); var d = Good(Shops.THIEN_KHO, "tieu_nhan_sam"); double? keep = d.Price;
            try
            {
                d.Price = null;
                Assert.IsFalse(g.BuyGoods(Shops.THIEN_KHO, "tieu_nhan_sam", 1), "món chưa định giá mà vẫn mua được");
                StringAssert.Contains("chưa bán", g.BuyGoodsWhy(Shops.THIEN_KHO, new[] { new KeyValuePair<string, double>("tieu_nhan_sam", 1) }));
                Assert.IsTrue(g.C.LsT == 99999 && g.C.Mats["tieu_nhan_sam"] == 0);
            }
            finally { d.Price = keep; }
        }

        [Test]
        public void MuaCaGio()
        {
            // Cả giỏ một lượt: đủ thì mua hết, thiếu thì không mua dòng nào
            var g = NewGame(lsK: 1000); var c = g.C;
            var cart = new List<KeyValuePair<string, double>> { new KeyValuePair<string, double>("tu_chan_yeu_quyet", 3), new KeyValuePair<string, double>("tieu_nhan_sam", 2) };
            Assert.IsFalse(g.BuyGoods(Shops.LINH_PHUONG, cart), "giỏ 1.160 linh thạch khóa, chỉ có 1.000");
            Assert.IsTrue(c.LsK == 1000 && c.Mats["k_tu_chan_yeu_quyet"] == 0 && c.Mats["k_tieu_nhan_sam"] == 0, "giỏ hụt không được mua dở");
            c.LsK = 1160;
            Assert.IsNull(g.BuyGoodsWhy(Shops.LINH_PHUONG, cart));
            Assert.IsTrue(g.BuyGoods(Shops.LINH_PHUONG, cart));
            Assert.IsTrue(c.LsK == 0 && c.Mats["k_tu_chan_yeu_quyet"] == 3 && c.Mats["k_tieu_nhan_sam"] == 2, "giỏ đủ tiền phải mua hết");
            Assert.IsFalse(g.BuyGoods(Shops.LINH_PHUONG, new List<KeyValuePair<string, double>>()), "giỏ trống");
        }

        [Test]
        public void LoiLuanHoiDungDuocNgay()
        {
            // Lõi Luân Hồi mua ở Thiên Khố cộng vào đúng khóa mà trùng sinh đọc; Lõi Tái Thiết ở Linh Phường thì bị khóa
            var g = NewGame(lsK: 8000, lsT: 4000); var c = g.C;
            Assert.IsTrue(g.BuyGoods(Shops.THIEN_KHO, "loi_luan_hoi", 2));
            Assert.IsTrue(c.Mats["loiLuanHoi"] == 2 && c.Mats["loi_luan_hoi"] == 0 && c.LsT == 0, "Lõi Luân Hồi phải vào khóa loiLuanHoi");
            Assert.AreEqual(2, g.GoodsHave("loi_luan_hoi", false));
            Assert.IsTrue(g.BuyGoods(Shops.LINH_PHUONG, "loi_tai_thiet", 1) && c.Mats["k_loiTaiThiet"] == 1 && c.Mats["loiTaiThiet"] == 0 && c.LsK == 0);
            // Đủ điều kiện còn lại thì trùng sinh thấy lõi vừa mua
            var k = Economy.RebirthCost(c.Rebirth); c.Lvl = Economy.REBIRTH_LEVEL; c.Money = k.Money; c.LsT = k.LsT;
            Assert.IsTrue(k.Core <= 2 && g.CanRebirth(), "lõi mua ở Thiên Khố phải dùng được cho trùng sinh");
        }

        [Test]
        public void DongCongDungVaDanhSachMon()
        {
            // Dòng công dụng lấy từ dữ liệu cửa hàng, số theo hằng
            Assert.AreEqual("Dùng: cộng 8 giờ treo máy lúc rời game.", Shops.UseLine(Economy.PILL, true));
            Assert.AreEqual("Dùng: cộng 8 giờ treo máy lúc rời game, kinh nghiệm trong thời gian đó nhân 1,5.", Shops.UseLine(Economy.PILL_DAI, false));
            Assert.AreEqual("Dùng khi trùng sinh.", Shops.UseLine("loi_luan_hoi", true));
            Assert.AreEqual("Dùng trong hệ thống Mật Tịch, sẽ mở ở bản sau; mua trước thì cất trong hành trang.", Shops.UseLine("tu_chan_yeu_quyet", true));
            Assert.AreEqual("Công dụng sẽ mở ở bản sau; mua trước thì cất trong hành trang.", Shops.UseLine("bua_x2_kn", true));
            Assert.AreEqual("Công dụng sẽ mở ở bản sau.", Shops.UseLine("bua_x2_kn", false));
            Assert.IsTrue(Shops.Usable(Economy.PILL) && Shops.Usable(Economy.PILL_DAI) && !Shops.Usable("loi_luan_hoi") && !Shops.Usable("tu_chan_yeu_quyet"));
            // Danh sách món cho Túi đồ: mọi món của hai quầy, không lặp, đan ủy thác đứng đầu; khóa Mats dựng sẵn khớp quy tắc
            Assert.AreEqual(23, Shops.GOODS.Length, "21 món của tài liệu thiết kế cộng hai món đan");
            Assert.AreEqual(Economy.PILL, Shops.GOODS[0]);
            Assert.AreEqual(Shops.GOODS.Length, new HashSet<string>(Shops.GOODS).Count);
            foreach (var id in Shops.GOODS) { Assert.IsNotNull(ItemLooks.GOODS_LOOKS[id]); Assert.AreEqual("k_" + Shops.MatKey(id, false), Shops.MatKey(id, true)); }
            Assert.IsTrue(Shops.MatKey("loi_luan_hoi", false) == "loiLuanHoi" && Shops.MatKey("tieu_nhan_sam", true) == "k_tieu_nhan_sam" && Shops.MatKey("mon_la", true) == "k_mon_la");
        }

        [Test]
        public void LuuVaNapLai()
        {
            // Không đổi cấu trúc Char: món mua nằm trong mats, lưu rồi nạp lại còn nguyên
            var g = NewGame(lsK: 2000, lsT: 2000); var c = g.C;
            Assert.IsTrue(g.BuyGoods(Shops.LINH_PHUONG, "tieu_nhan_sam", 3) && g.BuyGoods(Shops.THIEN_KHO, "tieu_nhan_sam", 4) && g.BuyGoods(Shops.THIEN_KHO, "nu_oa_tinh_thach", 1));
            string raw = SaveFile.Serialize(c); var r = SaveFile.Parse(raw, NOW);
            Assert.IsNotNull(r, "save có món cửa hàng không nạp lại được");
            Assert.IsTrue(r.Mats["k_tieu_nhan_sam"] == 3 && r.Mats["tieu_nhan_sam"] == 4 && r.Mats["nu_oa_tinh_thach"] == 1, "món đã mua mất sau khi nạp lại");
            Assert.IsTrue(r.LsK == 2000 - 1200 && r.LsT == 2000 - 160 - 1600, "số dư lệch sau khi nạp lại");
            Assert.AreEqual(SaveFile.Serialize(r), SaveFile.Serialize(SaveFile.Parse(SaveFile.Serialize(r), NOW)), "nạp lại làm đổi dữ liệu");
        }
    }
}
