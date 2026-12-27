// Nguồn mật tịch vòng M3 (Data/MatTichNguon.cs, Sim/Game.MatTichNguon.cs, docs/thiet-ke/mat-tich-day-du.md mục 5): bảng quái rơi, thưởng việc
// sư môn, túi boss sư môn, Túi mật tịch sư môn cao cấp, các đường đổi ở Nhà Sưu Tầm Mật Tịch và tiệm danh vọng.
using System;
using System.Linq;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class MatTichNguonTests
    {
        [SetUp]
        public void Nap()
        {
            if (!Jx2Books.LoadDefault()) Assert.Ignore("chưa có Jx2Data/books.tsv, jue.tsv (chạy Tools/Jx2Gen/gen_books.py)");
        }

        /// <summary>Nhân vật Thiếu Lâm Võ Tông (hệ phái 4) đủ cấp, đứng ở map</summary>
        static Game Hero(string map = null)
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 9);
            Assert.IsTrue(g.TestBoost("thieulam", "votong")); c.Lvl = 90; g.Refresh();
            if (map != null) g.Enter(map);
            g.Events.Clear(); return g;
        }
        static Book Give(Game g, int n, double lvl = 1)
        {
            var b = g.GainBook(n, false); b.Lvl = lvl; return b;
        }
        static int Count(Game g, int n) => g.C.Books.Count(b => b.N == n);

        [Test]
        public void QuaiRoiPhoThongCao()
        {
            // Mười cặp quái của server đều có trong game, đúng tên, cuốn là phổ thông cao 60–66
            var names = new[] { "Dơi hút máu", "Âm Hồn", "Đồng nhân", "Cá sấu", "Thiên Âm Võ Sĩ", "Cô Lâu đao thủ", "Oan Hồn", "Tà Tăng", "Kiếm Tà", "Mãng Khấu" };
            Assert.AreEqual(10, MatTichNguon.MOB_DROP.Count);
            foreach (var kv in MatTichNguon.MOB_DROP)
            {
                var m = World.MOBS[kv.Key]; Assert.IsNotNull(m, kv.Key);
                Assert.Contains(m.Name, names, kv.Key);
                var d = Jx2Books.Book(kv.Value.Book); Assert.AreEqual("pho", d.Grp); Assert.That(d.Id, Is.InRange(60, 66));
            }
            Assert.AreEqual(0.0008, MatTichNguon.MOB_DROP["jxm_35"].P, 1e-12, "Dơi hút máu 800/1.000.000");
            Assert.AreEqual(0.0001, MatTichNguon.MOB_DROP["jxm_57"].P, 1e-12, "Mãng Khấu rơi Chiêm Y Phổ 100/1.000.000");
            Assert.AreEqual(66, MatTichNguon.MobDrop("jxm_57", 0.00009)); Assert.AreEqual(0, MatTichNguon.MobDrop("jxm_57", 0.0001));
            Assert.AreEqual(0, MatTichNguon.MobDrop("jxm_187", 0), "quái khác không rơi");
            // Ngũ Hành 155 chỉ rơi từ boss Lan Hoa (Data/LanHoa.DROP, 10/100.000 mỗi lượt), quái thường không rơi
            Assert.IsFalse(MatTichNguon.MOB_DROP.Values.Any(v => v.Book == 155), "quái thường không rơi Ngũ Hành");
            Assert.AreEqual(0.0001, LanHoa.BookP(155), 1e-12, "Lan Hoa rơi Ngũ Hành");
        }

        [Test]
        public void ThuongViecSuMonTheoPayAward()
        {
            var so = MatTichNguon.SoPair("votong"); CollectionAssert.AreEqual(new[] { 3, 4 }, so);
            const int N = 400000; var r = new Rng(11);
            int mt = 0, tp = 0, pho = 0, khac = 0;
            for (int i = 0; i < N; i++)
            {
                int b = MatTichNguon.SectRoll(50, so, r.Next);
                if (b == 3) mt++; else if (b == 4) tp++; else if (b >= 60 && b <= 66) pho++; else if (b != 0) khac++;
            }
            Assert.AreEqual(0, khac);
            Assert.AreEqual(0.006, mt / (double)N, 0.0008, "Mật tịch 0,6% mỗi lần gieo");
            Assert.AreEqual(0.0048, tp / (double)N, 0.0007, "Tâm Pháp 0,48%");
            Assert.AreEqual(0.0084, pho / (double)N, 0.0009, "phổ thông cao 1,92% × 7/16");
            // Dưới cấp 45 không có sách sư môn; 30–49 chỉ ra 60–63; dưới 30 không ra gì trong phạm vi
            r = new Rng(12);
            for (int i = 0; i < 100000; i++)
            {
                int a = MatTichNguon.SectRoll(44, so, r.Next); Assert.IsTrue(a == 0 || a >= 60 && a <= 63, "cấp 44: " + a);
                Assert.AreEqual(0, MatTichNguon.SectRoll(29, so, r.Next));
            }
            // Cuốn từ nguồn mới đánh số riêng, không lấy c.NextId (hạt giống dòng đồ rơi giữ nguyên)
            var g = Hero(); double nid = g.C.NextId; g.C.Mats[MatTichNguon.TUI] = 2;
            Assert.IsTrue(g.UseGoods(MatTichNguon.TUI)); Assert.IsTrue(g.UseGoods(MatTichNguon.TUI));
            Assert.AreEqual(nid, g.C.NextId, 1e-9);
            var ids = g.C.Books.Where(b => b.Id >= Game.MT_ID0).Select(b => b.Id).ToList(); Assert.AreEqual(2, ids.Distinct().Count());
        }

        [Test]
        public void TuiBossSuMonDungHePhai()
        {
            // Mọi hệ phái chơi được có cuốn trung cấp của mình
            foreach (var br in SkillsJx2.BRANCHES)
            {
                int id = MatTichNguon.BsmBook(br.Id); var d = Jx2Books.Book(id);
                Assert.IsNotNull(d, br.Id); Assert.AreEqual("trung", d.Grp); Assert.AreEqual(br.Id, d.Branch);
            }
            Assert.AreEqual(22, SkillsJx2.BRANCHES.Count(b => MatTichNguon.BsmBook(b.Id) > 0));
            Assert.AreEqual(167, MatTichNguon.BsmBook("votong"), "Tiềm Long Tịch Diệt Kinh");
        }

        [Test]
        public void LuongSonTuiMatTich()
        {
            Assert.IsTrue(MatTichNguon.LsBag(4, 0.0999)); Assert.IsFalse(MatTichNguon.LsBag(4, 0.10)); Assert.IsFalse(MatTichNguon.LsBag(5, 0));
            Assert.AreEqual(17, MatTichNguon.LS_BOOKS.Length);
            Assert.IsTrue(MatTichNguon.LS_BOOKS.All(n => Jx2Books.Book(n)?.Grp == "trung"));
            var g = Hero(); var c = g.C; int n0 = c.Books.Count;
            Assert.IsTrue(Shops.Usable(MatTichNguon.TUI));
            StringAssert.Contains("Không có", g.UseGoodsWhy(MatTichNguon.TUI));
            c.Mats[Shops.MatKey(MatTichNguon.TUI, true)] = 1;
            Assert.IsNull(g.UseGoodsWhy(MatTichNguon.TUI)); Assert.IsTrue(g.UseGoods(MatTichNguon.TUI));
            Assert.AreEqual(0, c.Mats[Shops.MatKey(MatTichNguon.TUI, true)], 1e-9);
            Assert.AreEqual(n0 + 1, c.Books.Count); var b = c.Books.Last();
            Assert.Contains((int)b.N, MatTichNguon.LS_BOOKS); Assert.AreEqual(1, b.Lvl); Assert.GreaterOrEqual(b.Id, Game.MT_ID0);
            // Phiếu, mảnh không dùng trực tiếp
            c.Mats[MatTichNguon.PHIEU] = 1; StringAssert.Contains("Tiệm Danh Vọng", g.UseGoodsWhy(MatTichNguon.PHIEU));
            Assert.IsFalse(g.UseGoods(MatTichNguon.PHIEU)); Assert.AreEqual(1, c.Mats[MatTichNguon.PHIEU], 1e-9);
        }

        [Test]
        public void TiemChanQuyen()
        {
            var g = Hero(); var c = g.C;
            StringAssert.Contains("Nhà Sưu Tầm", g.MtTradeWhy("cq_tmkl"), "phải ở Phụng Tường phủ");
            g = Hero(MatTichNguon.NPC_MAP); c = g.C;
            Assert.IsNotNull(World.NpcsOf(MatTichNguon.NPC_MAP).Find(n => n.Role == MatTichNguon.ROLE));
            StringAssert.Contains("Thiên Môn Kim Lệnh", g.MtTradeWhy("cq_tmkl"));
            c.Mats[Shops.MatKey(TrangBiBo.KIM, true)] = 1; c.Mats[Shops.MatKey(TrangBiBo.KIM, false)] = 1;
            Assert.IsNull(g.MtTradeWhy("cq_tmkl"));
            var b = g.MtTrade("cq_tmkl"); Assert.AreEqual(205, b.N, "Tiềm Long Túc Diệt Chân Quyển của Võ Tông"); Assert.AreEqual(1, b.Lvl);
            Assert.AreEqual(0, g.MtGoods(TrangBiBo.KIM), 1e-9);
            // 3039: 50 Mảnh Mật Tịch + 10 vàng
            c.Mats[WorldBoss.MANH_MAT_TICH] = 50; c.Money = 0;
            StringAssert.Contains("Cần", g.MtTradeWhy("cq_manh"));
            c.Money = TrangBiBo.Money(10);
            Assert.IsNotNull(g.MtTrade("cq_manh")); Assert.AreEqual(0, c.Money, 1e-6); Assert.AreEqual(0, c.Mats[WorldBoss.MANH_MAT_TICH], 1e-9);
            Assert.AreEqual(2, Count(g, 205));
            // Tân Thủ không đổi được cuốn theo hệ phái
            var t = new Game(Chars.SimChar("Tân", BotConfig.DefaultBot()), 3); t.Enter(MatTichNguon.NPC_MAP);
            t.C.Mats[TrangBiBo.KIM] = 2; StringAssert.Contains("bái sư", t.MtTradeWhy("cq_tmkl"));
        }

        [Test]
        public void TrungCapTuNamCuonSoCap()
        {
            var g = Hero(MatTichNguon.NPC_MAP); var c = g.C; c.Money = TrangBiBo.Money(1000);
            var worn = Give(g, 1, 1); c.BookOn = worn.Id;
            var jue = Give(g, 3, 1); jue.Jue.Add(1);
            var a = Give(g, 5, 30); var b = Give(g, 7, 2); var d = Give(g, 9, 5); var e = Give(g, 11, 8);
            StringAssert.Contains("đang có 4", g.MtTradeWhy("trung_5so"), "cuốn đang mang và cuốn đã khảm không tính");
            var f = Give(g, 13, 3); var h = Give(g, 180, 99);
            var pick = g.MtPick("trung_5so");
            CollectionAssert.AreEquivalent(new[] { b, f, d, e, a }, pick, "lấy 5 cuốn cấp thấp nhất, chưa khảm, không phải cuốn đang mang");
            int n0 = c.Books.Count; double m0 = c.Money;
            var got = g.MtTrade("trung_5so"); Assert.AreEqual("trung", Jx2Books.Book(got.N).Grp);
            Assert.AreEqual(n0 - 5 + 1, c.Books.Count); Assert.AreEqual(m0 - TrangBiBo.Money(100), c.Money, 1e-6);
            Assert.IsTrue(c.Books.Contains(worn) && c.Books.Contains(jue) && c.Books.Contains(h));
            // Chọn cuốn qua tham số: được nộp cuốn đã khảm, không được nộp cuốn đang mang hay cuốn khác nhóm
            var x = new[] { Give(g, 15), Give(g, 17), Give(g, 19), Give(g, 21) };
            StringAssert.Contains("Cất", g.MtTradeWhy("trung_5so", x.Select(q => q.Id).Append(worn.Id).ToList()));
            StringAssert.Contains("không hợp", g.MtTradeWhy("trung_5so", x.Select(q => q.Id).Append(got.Id).ToList()));
            StringAssert.Contains("một lần", g.MtTradeWhy("trung_5so", x.Select(q => q.Id).Append(x[0].Id).ToList()));
            var chosen = x.Select(q => q.Id).Append(jue.Id).ToList();
            Assert.IsNull(g.MtTradeWhy("trung_5so", chosen)); Assert.IsNotNull(g.MtTrade("trung_5so", chosen));
            Assert.IsFalse(c.Books.Contains(jue)); Assert.IsTrue(c.Books.Contains(h), "cuốn cấp cao không chọn thì giữ");
        }

        [Test]
        public void BiDienVaManh()
        {
            var g = Hero(MatTichNguon.NPC_MAP); var c = g.C;
            c.Mats[TrangBiBo.CANG] = 9; c.Mats[TrangBiBo.KIM] = 10;
            StringAssert.Contains("Thiên Cang Lệnh", g.MtTradeWhy("bd_lenh10"));
            c.Mats[Shops.MatKey(TrangBiBo.CANG, true)] = 1;
            var b = g.MtTrade("bd_lenh10"); Assert.AreEqual(30046, b.N, "Bí Điển Tiềm Long Tịch Diệt đúng hệ phái");
            c.Mats[TrangBiBo.CANG] = 5; c.Mats[TrangBiBo.KIM] = 5;
            var r = g.MtTrade("bd_lenh5"); Assert.AreEqual("bidien", Jx2Books.Book(r.N).Grp);
            // Mua mảnh, ghép mảnh
            c.Money = TrangBiBo.Money(6600);
            Assert.IsNull(g.MtTrade("manh90_10")); Assert.IsNull(g.MtTrade("manh90_1"));
            Assert.AreEqual(11, g.MtGoods(MatTichNguon.MANH90), 1e-9); Assert.AreEqual(0, c.Money, 1e-6);
            StringAssert.Contains("Mảnh Mật Tịch Siêu Cấp 90", g.MtTradeWhy("bd_manh100"));
            c.Mats[MatTichNguon.MANH90] = 300;
            Assert.AreEqual("bidien", Jx2Books.Book(g.MtTrade("bd_manh100").N).Grp);
            Assert.AreEqual(30046, g.MtTrade("bd_manh200").N); Assert.AreEqual(0, g.MtGoods(MatTichNguon.MANH90), 1e-9);
        }

        [Test]
        public void TiemDanhVongNangCap()
        {
            var g = Hero(DanhVong.NPC_MAP); var c = g.C; int f = 1;
            string cao = "dv_cao_" + f, sieu = "dv_sieu_" + f;
            c.Mats[DanhVong.Key(f)] = MatTichNguon.PopCao - 1; c.Mats[VanSuc.HAO_HIEP] = 1400; c.Mats[MatTichNguon.PHIEU] = 1;
            for (int i = 0; i < 5; i++) Give(g, 205, 10 + i);
            var other = Give(g, 204); // Chân Quyển hệ phái khác không tính
            StringAssert.Contains("Cựu phụ thịnh danh", g.MtTradeWhy(cao));
            c.Mats[DanhVong.Key(f)] = MatTichNguon.PopCao;
            Assert.IsNull(g.MtTradeWhy(cao));
            // Cuốn đang mang không bị nộp
            c.BookOn = c.Books.First(b => b.N == 205).Id;
            StringAssert.Contains("đang có 4", g.MtTradeWhy(cao)); c.BookOn = 0;
            var up = g.MtTrade(cao); Assert.AreEqual(30002, up.N, "Tiềm Long Túc Diệt Chân Quyển (Cao cấp)");
            Assert.AreEqual(0, Count(g, 205)); Assert.IsTrue(c.Books.Contains(other)); Assert.AreEqual(1000, g.MtGoods(VanSuc.HAO_HIEP), 1e-9);
            // Siêu cấp: 5 cao cấp + 1.000 Hào Hiệp Lệnh + Phiếu, danh vọng Vạn người ngưỡng mộ
            for (int i = 0; i < 4; i++) Give(g, 30002);
            StringAssert.Contains("Vạn người ngưỡng mộ", g.MtTradeWhy(sieu));
            c.Mats[DanhVong.Key(f)] = MatTichNguon.PopSieu;
            var s = g.MtTrade(sieu); Assert.AreEqual(30019, s.N);
            Assert.AreEqual(0, g.MtGoods(MatTichNguon.PHIEU), 1e-9); Assert.AreEqual(0, g.MtGoods(VanSuc.HAO_HIEP), 1e-9); Assert.AreEqual(0, Count(g, 30002));
            // Thiếu phiếu
            for (int i = 0; i < 5; i++) Give(g, 30002); c.Mats[VanSuc.HAO_HIEP] = 1000;
            StringAssert.Contains("Phiếu Đổi Mật Tịch Siêu Cấp", g.MtTradeWhy(sieu));
            // Mọi đường đổi có đủ dữ liệu, mọi món mới có tên, icon
            foreach (var t in MatTichNguon.TRADES) Assert.IsTrue(t.OutGrp != null || t.OutGoods != null, t.Id);
            foreach (var id in new[] { MatTichNguon.TUI, MatTichNguon.PHIEU, MatTichNguon.MANH90 }) Assert.IsNotNull(ItemLooks.Goods(id), id);
        }

        /// <summary>
        /// Chữ của bảng Nhà Sưu Tầm (giao-dien/mat-tich.md mục 1, Data/MatTichTalk.cs): giá rút gọn và tên dòng theo mẫu, lời dẫn mới của bốn món
        /// không nói công dụng nhưng dòng công dụng (UseLine) vẫn còn, model thầy đồ của Nhà Sưu Tầm
        /// </summary>
        [Test]
        public void ChuBangNhaSuuTam()
        {
            string P(string id) => MatTichTalk.Price(MatTichNguon.Trade(id));
            Assert.AreEqual("2 Kim Lệnh", P("cq_tmkl")); Assert.AreEqual("50 mảnh", P("cq_manh")); Assert.AreEqual("5 cuốn Sư môn sơ cấp", P("trung_5so"));
            Assert.AreEqual("5 + 5 lệnh", P("bd_lenh5")); Assert.AreEqual("10 + 10 lệnh", P("s99_lenh10")); Assert.AreEqual("200 mảnh", P("bd_manh200"));
            Assert.AreEqual("5 cuốn + 400 lệnh", P("dv_cao_0")); Assert.AreEqual("5 cuốn + 1.000 lệnh", P("dv_sieu_1")); Assert.AreEqual("10 Hào Hiệp Lệnh", P("manh99_1"));
            Assert.AreEqual("Mật tịch trung cấp", MatTichTalk.RowName(MatTichNguon.Trade("trung_5so")));
            Assert.AreEqual("Mảnh Siêu Cấp 90", MatTichTalk.RowName(MatTichNguon.Trade("manh90_10")));
            Assert.AreEqual("Bí Điển", MatTichTalk.RowName(MatTichNguon.Trade("bd_lenh10")));
            foreach (var id in new[] { MatTichNguon.TUI, MatTichNguon.PHIEU, MatTichNguon.MANH90, MatTichNguon.MANH99, ChanVoData.TINH_HOA, ChanVoData.QUAN_THONG, ChanVoData.THU_KY, ChanVoData.HON_THACH })
            {
                var look = ItemLooks.Goods(id); Assert.IsNotNull(look, id);
                StringAssert.DoesNotContain("chuột phải", look.Desc, id); StringAssert.DoesNotContain("Nhà Sưu Tầm", look.Desc, id);
                Assert.IsFalse(string.IsNullOrEmpty(Shops.UseLine(id, true)), id + " vẫn có dòng công dụng");
            }
            StringAssert.StartsWith("Thời trẻ lão phu", MatTichNguon.SAY); StringAssert.StartsWith("Chân Quyển luyện tới cấp 99", ChanVoData.SAY);
            StringAssert.Contains("passby_075_075_075a", World.Npc(MatTichNguon.NPC_ID).Look.Model);
        }
    }
}
