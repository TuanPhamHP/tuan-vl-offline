// Kinh mạch (Data/KinhMach.cs, Sim/Game.KinhMach.cs; research/kinh-mach/kinh-mach.md; chủ dự án duyệt vòng 1 ngày 26/12/2026)
using System.Linq;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class KinhMachTests
    {
        bool jx2Was;
        [SetUp] public void Jx2() { jx2Was = World.JX2_ONLY; World.JX2_ONLY = true; }
        [TearDown] public void Restore() => World.JX2_ONLY = jx2Was;

        static Game Hero()
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 3);
            Assert.IsTrue(g.TestBoost("vodang")); c.Lvl = 85; g.Refresh(); return g;
        }
        static void Give(Game g, string id, double n) => g.C.Mats[Shops.MatKey(id, false)] = n;
        static void AtNpc(Game g)
        {
            var n = World.Npc(KinhMach.NPC); Assert.IsNotNull(n, "Nhạc Bất Quần ở Hoa Sơn"); Assert.AreEqual("jx502", n.Map); Assert.AreEqual(KinhMach.ROLE, n.Role);
            g.Enter(n.Map, new Pt(n.X + 1, n.Y)); g.Player.X = g.Player.Px = n.X + 1; g.Player.Y = g.Player.Py = n.Y;
        }

        [Test]
        public void DuLieu()
        {
            // 66 huyệt: Nhậm 16, Đốc 19, Đới 16, Xung 15; huyệt gốc không tốn chân khí; một tầng cả 66 huyệt tốn 424.000 chân khí
            Assert.AreEqual(66, KinhMach.NODES.Length);
            CollectionAssert.AreEqual(new[] { 16, 19, 16, 15 }, Enumerable.Range(0, 4).Select(m => KinhMach.NODES.Count(n => n.Mach == m)).ToArray());
            Assert.AreEqual(424000, KinhMach.NODES.Sum(n => n.Qi[0]), 1e-9);
            foreach (var n in KinhMach.NODES)
            {
                Assert.AreEqual(6, n.Qi.Length, n.Name);
                if (KinhMach.IsRoot(n.Id)) { Assert.AreEqual(0, n.Pre.Length); Assert.AreEqual(0, n.Qi.Sum(), 1e-9); }
                else { Assert.Greater(n.Pre.Length, 0, n.Name); foreach (var p in n.Pre) Assert.AreEqual(n.Mach, KinhMach.Node(p).Mach, n.Name); }
                foreach (var a in n.Attrs) { Assert.AreEqual(6, a.V.Length, n.Name); Assert.IsFalse(string.IsNullOrWhiteSpace(a.Desc), n.Name); }
            }
            Assert.AreEqual("Bách Li", KinhMach.Node(13).Name); Assert.AreEqual(30122, KinhMach.Node(13).Attrs[0].Skill);
            CollectionAssert.AreEqual(new double[] { 999, 1200, 1400, 1600, 1800, 2000, 2200 }, KinhMach.ATTR_CAP);
            Assert.AreEqual(150000, KinhMach.MAX_QI[1], 1e-9); Assert.AreEqual("Võ Thánh", KinhMach.REALM[6]);
            // Tốc độ công kích của Tích Trung có tác dụng: trị đúng số hiển thị (10 ở tầng 1)
            var tt = KinhMach.NODES.First(n => n.Attrs.Any(a => a.Magic == "state_attack_speed_add")); StringAssert.Contains("10%", KinhMach.Text(tt.Attrs.First(a => a.Magic == "state_attack_speed_add"), 1));
            // Ba món: tên server, có công dụng, dùng được (đan dược), lá bài phó bản đã ra đúng món
            foreach (var id in new[] { KinhMach.BOI_NGUYEN, KinhMach.TU_LINH, KinhMach.DONG_NHAN }) { Assert.IsNotNull(ItemLooks.Goods(id), id); Assert.IsNotNull(Shops.UseLine(id, false), id); }
            Assert.IsTrue(Shops.Usable(KinhMach.BOI_NGUYEN)); Assert.IsFalse(Shops.Usable(KinhMach.DONG_NHAN));
            Assert.IsTrue(DiaHuyenCungCardsGen.TABLES.Values.SelectMany(x => x).Any(x => x.Id == KinhMach.BOI_NGUYEN), "rương Địa Huyền Cung ra Bồi Nguyên Đơn");
        }

        [Test]
        public void CanhGioiHuyetVaChanKhi()
        {
            var g = Hero(); var c = g.C;
            Assert.AreEqual(0, g.KmGainQi(1000, null), 1e-9, "chưa có cảnh giới thì không nhận chân khí");
            StringAssert.Contains("Nhạc Bất Quần", g.KmUpWhy());
            AtNpc(g);
            StringAssert.Contains("kinh nghiệm", g.KmUpWhy());
            c.Xp = KinhMach.UpXp(1, c.Lvl); StringAssert.Contains(ItemLooks.Goods(Economy.PILL).Name, g.KmUpWhy());
            Give(g, Economy.PILL, 1); Assert.IsNull(g.KmUpWhy(), g.KmUpWhy());
            Assert.IsTrue(g.KmUp()); Assert.AreEqual(1, g.KmRealm); Assert.AreEqual(0, c.Xp, 1e-9); Assert.AreEqual(1200, KinhMach.AttrCap(c), 1e-9);
            // Võ Tướng cần cấp 90 (đã trùng sinh thì luôn đạt)
            StringAssert.Contains("cấp 90", g.KmUpWhy());
            // Chân khí kẹp ở trần cảnh giới
            Assert.AreEqual(150000, g.KmGainQi(200000, null), 1e-9); Assert.AreEqual(150000, g.KmQi, 1e-9); Assert.AreEqual(0, g.KmGainQi(10, null), 1e-9);
            // Huyệt: Khúc Cốt cần Nhậm Mạch tầng 1; huyệt gốc không tốn chân khí; tầng 2 cần cảnh giới Võ Tướng
            StringAssert.Contains("Nhậm Mạch", g.KmNodeWhy(5));
            Assert.IsTrue(g.KmNodeUp(1)); Assert.AreEqual(150000, g.KmQi, 1e-9);
            Assert.IsTrue(g.KmNodeUp(5), g.KmNodeWhy(5)); Assert.AreEqual(150000 - KinhMach.Node(5).Qi[0], g.KmQi, 1e-9);
            Assert.AreEqual(KinhMach.Node(5).Qi[0], g.KmDanTian(), 1e-9);
            StringAssert.Contains("Võ Tướng", g.KmNodeWhy(5));
            // Huyền Khu, Chí Dương, Thân Trụ tương xung
            Assert.IsTrue(g.KmNodeUp(2)); Assert.IsTrue(g.KmNodeUp(19), g.KmNodeWhy(19)); StringAssert.Contains("tương xung", g.KmNodeWhy(23));
            // Đan Điền cộng Khí Hải không vượt trần: đã đổ vào huyệt thì sức chứa giảm đúng phần đó
            Assert.AreEqual(KinhMach.MAX_QI[1] - g.KmDanTian() - g.KmQi, g.KmRoom, 1e-9); Assert.AreEqual(0, g.KmRoom, 1e-9);
            // Đan dược: dùng được khi còn sức chứa
            Give(g, KinhMach.BOI_NGUYEN, 1); StringAssert.Contains("đầy", g.UseGoodsWhy(KinhMach.BOI_NGUYEN));
            c.Mats[KinhMach.K_QI] = 0; Give(g, KinhMach.TU_LINH, 2);
            Assert.IsTrue(g.UseGoods(KinhMach.TU_LINH)); Assert.AreEqual(KinhMach.QI_TU_LINH, g.KmQi, 1e-9);
        }

        [Test]
        public void CanhGioiCaoTangCaoTayMach()
        {
            var g = Hero(); var c = g.C; AtNpc(g); c.Mats[KinhMach.K_REALM] = 3;
            // Võ Tôn: trùng sinh đủ 6 lần và cấp 90, bảng gốc 20 Đồng Nhân, 10 Bồi Nguyên Đơn, 10 Tụ Linh Hoàn
            StringAssert.Contains("trùng sinh 6", g.KmUpWhy());
            c.Rebirth = 6; c.Lvl = 90; c.Xp = KinhMach.UpXp(4, 90);
            Give(g, KinhMach.DONG_NHAN, 20); Give(g, KinhMach.BOI_NGUYEN, 10); Give(g, KinhMach.TU_LINH_HOAN, 10);
            Assert.IsNull(g.KmUpWhy(), g.KmUpWhy()); Assert.IsTrue(g.KmUp()); Assert.AreEqual(4, g.KmRealm);
            // Võ Hoàng: 20 Thiên Cang Lệnh, 20 Thiên Môn Kim Lệnh; Võ Thánh gấp đôi và cần bốn huyệt cuối tầng 5
            Give(g, TrangBiBo.CANG, 60); Give(g, TrangBiBo.KIM, 60); Assert.IsTrue(g.KmUp(), g.KmUpWhy()); Assert.AreEqual(5, g.KmRealm);
            StringAssert.Contains("tầng 5", g.KmUpWhy());
            foreach (var last in KinhMach.LAST) c.Mats[KinhMach.NodeKey(last)] = 5;
            Assert.IsTrue(g.KmUp(), g.KmUpWhy()); Assert.AreEqual(6, g.KmRealm); Assert.AreEqual(2200, KinhMach.RealmCap(c), 1e-9); Assert.AreEqual(2250, KinhMach.AttrCap(c), 1e-9, "trùng sinh 6 lần cộng 50 vào trần tổng");
            StringAssert.Contains("cao nhất", g.KmUpWhy());
            // Tầng 4: 20%, mỗi lần thử 3 Đồng Nhân; thất bại mất chân khí và vật liệu, thành thì lên tầng
            c.Mats[KinhMach.NodeKey(1)] = 4; c.Mats[KinhMach.NodeKey(5)] = 3; c.Mats[KinhMach.K_QI] = 0; g.KmGainQi(900000, null);
            Give(g, KinhMach.DONG_NHAN, 3 * 300); Assert.AreEqual(20, g.KmNodeRate(5), 1e-9);
            int fails = 0;
            for (int i = 0; i < 300 && g.KmLevel(5) < 4; i++)
            {
                double qi = g.KmQi, dn = g.GoodsHave(KinhMach.DONG_NHAN, false);
                if (!g.KmNodeUp(5)) { fails++; Assert.AreEqual(qi - KinhMach.Node(5).Qi[3], g.KmQi, 1e-9); Assert.AreEqual(dn - 3, g.GoodsHave(KinhMach.DONG_NHAN, false), 1e-9); }
            }
            Assert.AreEqual(4, g.KmLevel(5)); Assert.Greater(fails, 0, "20% thì phải có lần thất bại");
            // Ghép Ngân Nhân: 3 Đồng Nhân + 100 vàng mỗi cái
            Give(g, KinhMach.DONG_NHAN, 6); c.Money = TrangBiBo.Money(200); Assert.AreEqual(2, g.KmCraftMax(), 1e-9);
            Assert.IsTrue(g.KmCraft(2)); Assert.AreEqual(2, g.GoodsHave(KinhMach.NGAN_NHAN, false), 1e-9); Assert.AreEqual(0, g.GoodsHave(KinhMach.DONG_NHAN, false), 1e-9);
            // Tẩy Nhậm Mạch bằng Dịch Cân Đan: huyệt về 0, chân khí trả về Khí Hải không bị trần
            double dt0 = g.KmDanTian(0), qi0 = g.KmQi; Assert.Greater(dt0, 0);
            StringAssert.Contains(ItemLooks.Goods(KinhMach.DICH_CAN).Name, g.KmResetWhy(0)); Give(g, KinhMach.DICH_CAN, 1);
            Assert.IsTrue(g.KmReset(0)); Assert.AreEqual(0, g.KmDanTian(0), 1e-9); Assert.AreEqual(qi0 + dt0, g.KmQi, 1e-9); Assert.AreEqual(0, g.KmLevel(5));
            Give(g, KinhMach.DICH_CAN, 1); StringAssert.Contains("chưa đả thông", g.KmResetWhy(0));
        }

        [Test]
        public void TuLinhHoanKhiUyThac()
        {
            var g = Hero(); var c = g.C; c.Mats[KinhMach.K_REALM] = 1;
            Give(g, KinhMach.TU_LINH_HOAN, 1); Assert.IsTrue(g.UseGoods(KinhMach.TU_LINH_HOAN)); Assert.AreEqual(480, g.KmTuLinhMin, 1e-9);
            // Không có quỹ ủy thác thì không trừ gì; có quỹ thì mỗi phút được 1 chân khí
            for (int i = 0; i < 120; i++) g.SpendOffline(1); Assert.AreEqual(0, g.KmQi, 1e-9);
            c.Mats[Economy.OFFLINE_S] = 3600; for (int i = 0; i < 600; i++) g.SpendOffline(1);
            Assert.AreEqual(10, g.KmQi, 1e-9); Assert.AreEqual(470, g.KmTuLinhMin, 1e-9);
        }

        /// <summary>Chữ theo thiết kế (giao-dien/kinh-mach.md mục 1, 2): lời dẫn 66 huyệt, đường nối, tên server, dòng công dụng, lý do có tên huyệt</summary>
        [Test]
        public void ChuVaDuongNoiTheoThietKe()
        {
            // 66 lời dẫn, không rỗng, không trùng
            Assert.IsTrue(KinhMach.NODES.All(n => !string.IsNullOrWhiteSpace(n.Desc)));
            Assert.AreEqual(66, KinhMach.NODES.Select(n => n.Desc).Distinct().Count());
            // Đường nối khớp đủ mọi cặp huyệt trước → huyệt sau, kiểu hợp lệ
            var pairs = KinhMach.NODES.SelectMany(n => n.Pre.Select(p => (p, n.Id))).ToHashSet();
            CollectionAssert.AreEquivalent(pairs.ToArray(), KinhMach.CONNS.Select(c => (c.From, c.To)).ToArray());
            foreach (var cn in KinhMach.CONNS) CollectionAssert.Contains(new[] { "T", "ND", "DN", "NDN", "DND" }, cn.Kind);
            // Sáu món giữ tên server (chủ dự án chốt 27/12/2026), lời dẫn mới; dòng công dụng không còn tên vui của thiết kế
            Assert.AreEqual("Kinh Mạch Đồng Nhân", ItemLooks.Goods(KinhMach.DONG_NHAN).Name); Assert.AreEqual("Dịch Cân Đan", ItemLooks.Goods(KinhMach.DICH_CAN).Name);
            StringAssert.StartsWith("Người đồng đầy lỗ châm", ItemLooks.Goods(KinhMach.DONG_NHAN).Desc);
            foreach (var id in new[] { KinhMach.BOI_NGUYEN, KinhMach.TU_LINH, KinhMach.DONG_NHAN, KinhMach.NGAN_NHAN, KinhMach.TU_LINH_HOAN, KinhMach.DICH_CAN })
                foreach (var old in new[] { "Đồng Cảnh Ngộ", "Bạc Phận", "Bồi Hồi Đơn", "Tứ Linh Tinh", "Hoàn Toàn Nghỉ", "Cân Nhắc Lại" })
                    StringAssert.DoesNotContain(old, KinhMach.UseLine(id) + ItemLooks.Goods(id).Name, id);
            StringAssert.Contains(ItemLooks.Goods(KinhMach.NGAN_NHAN).Name, KinhMach.UseLine(KinhMach.DONG_NHAN));
            // Lý do có tên huyệt bấm được, câu dựng từ cùng một hàm
            var g = Hero(); g.C.Mats[KinhMach.K_REALM] = 1;
            var w = g.KmNodeWhyOf(5); Assert.AreEqual(Game.KmWhyKind.Pre, w.Kind); CollectionAssert.AreEqual(new[] { 1 }, w.Nodes);
            Assert.AreEqual(g.KmWhyText(w), g.KmNodeWhy(5)); StringAssert.Contains("Nhậm Mạch", g.KmNodeWhy(5));
            Assert.AreEqual(KinhMachTalk.WHY_NONE, Hero().KmNodeWhy(1));
            // Câu kết quả: thông, tẩy
            g.KmGainQi(5000, null); Assert.IsTrue(g.KmNodeUp(1)); Assert.AreEqual(string.Format(KinhMachTalk.NODE_OK, "Nhậm Mạch", 1), g.KmLastText);
        }

        [Test]
        public void ThuocTinhHuyetVaoChiSo()
        {
            var g = Hero(); var c = g.C; c.Mats[KinhMach.K_REALM] = 3;
            // Mọi thuộc tính có tác dụng quy được khóa chỉ số; tốc độ công kích của Tích Trung cộng đúng vào chỉ số
            var tt = KinhMach.NODES.First(n => n.Attrs.Any(a => a.Magic == "state_attack_speed_add")); int ai = System.Array.FindIndex(tt.Attrs, a => a.Magic == "state_attack_speed_add");
            Assert.Greater(KinhMach.LiveAt(tt, ai, 1).Count, 0);
            double before = Chars.CalcStats(c).Haste; c.Mats[KinhMach.NodeKey(tt.Id)] = 3; double after = Chars.CalcStats(c).Haste;
            Assert.Greater(after, before, "tốc độ công kích tăng khi đả thông Tích Trung");
            // Trần tiềm năng mở theo cảnh giới
            Assert.AreEqual(1600, KinhMach.AttrCap(c), 1e-9); c.Mats[KinhMach.K_REALM] = 0; Assert.AreEqual(999, KinhMach.AttrCap(c), 1e-9);
        }
    }
}
