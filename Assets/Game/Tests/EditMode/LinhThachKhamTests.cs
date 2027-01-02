// Linh thạch (Khảm) chủ dự án chỉnh 02/01/2027 (Data/BatQuai.cs, Data/Jx2Attrs.cs): dòng giảm phòng đối phương trên viên lấy đúng trị số in trên
// viên (trước quy theo đường cong dòng đồ cấp 70 nên 15% còn 11,3%), dòng giảm phòng ghi xác suất 50% kích mỗi lần trúng, viên khảm từ trước tính
// lại một lần lúc nạp; Túi Linh thạch tự chọn cấp 8 có thêm dòng Công kích 15% ở Y phục, Hạ y
using System.Linq;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class LinhThachKhamTests
    {
        bool jx2Was;
        [SetUp] public void Jx2() { jx2Was = World.JX2_ONLY; World.JX2_ONLY = true; if (!Jx2Items.LoadDefault()) Assert.Ignore("chưa có Jx2Data/items.tsv"); }
        [TearDown] public void Restore() => World.JX2_ONLY = jx2Was;

        static Game Hero()
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 3);
            Assert.IsTrue(g.TestBoost("vodang")); c.Lvl = 90; g.Refresh(); return g;
        }

        [Test]
        public void GiamPhongDungTriSoCuaVien()
        {
            // 383 "Tấn công khiến tổng nội phòng đối phương −x%", 382 ngoại phòng: dòng của viên vũ khí
            foreach (var id in new[] { "382", "383" })
            {
                var r = Jx2Attrs.Get(id); Assert.IsNotNull(r, id);
                Assert.AreEqual(1, r.Prob, 1e-9, id + " kích mỗi lần đánh trúng (server 50%)");
                foreach (int n in new[] { 5, 7, BatQuai.LV8 })
                {
                    var a = BatQuai.Live(r, n, 1).Single(x => x.K.StartsWith("proc_"));
                    Assert.AreEqual(BatQuai.Range(r, 0, n).Hi / 100, a.V, 1e-9, $"{id} cấp {n}: trị bằng số in trên viên");
                }
            }
            Assert.AreEqual(1, Jx2Attrs.Get("63").Prob, 1e-9, "dòng đồ 63 vẫn 100%");
            Assert.AreEqual(0.25, Jx2Attrs.Get("61").Prob, 1e-9, "dòng ghi xác suất 25% giữ nguyên");
            Assert.AreEqual(0.3, Jx2Attrs.Get("525").Prob, 1e-9, "dòng ghi rõ 30% trong lời giữ nguyên");
        }

        [Test]
        public void VienKhamTuTruocTinhLai()
        {
            var g = Hero(); var r = Jx2Attrs.Get("383");
            var it = new Item { Id = 999, Slot = "weapon", Lvl = 70 };
            it.Hao = new System.Collections.Generic.List<HaoSlot> { new HaoSlot { J = "383", P = 2, L = 7, Lk = 20, R = 1 } };
            var a = BatQuai.Live(r, 7, 1).Single(x => x.K.StartsWith("proc_")); double want = a.V; a.V = 0.113;
            it.Affix = new System.Collections.Generic.List<Affix> { a };
            Assert.AreEqual(1, BatQuai.FixProcRaw(it)); Assert.AreEqual(want, it.Affix[0].V, 1e-9);
            Assert.AreEqual(0, BatQuai.FixProcRaw(it), "tính lại lần hai không đổi gì");
        }

        [Test]
        public void TuiCap8CoCongKich15()
        {
            Assert.Contains(389, BatQuai.Tc8Ids(1)); Assert.Contains(389, BatQuai.Tc8Ids(3));
            Assert.IsFalse(BatQuai.Tc8Ids(0).Contains(389) || BatQuai.Tc8Ids(2).Contains(389), "chỉ Y phục, Hạ y");
            Assert.IsFalse(BatQuai.TcRows(1, 7).Any(x => x.Id == 389), "không vào viên cấp 1 tới 7");
            var g = Hero(); g.C.Mats[Shops.MatKey(BatQuai.TC8, true)] = 2;
            StringAssert.Contains("Y phục, Hạ y", g.BqTc8Why(0, 389, 60));
            Assert.IsTrue(g.BqTc8Open(1, 389, 60), g.BqTc8Why(1, 389, 60));
            var key = BatQuai.StoneKey(389, 1, BatQuai.LV8, 60); Assert.AreEqual(1, g.GoodsHave(key, true));
            var s = BatQuai.StoneOf(key); Assert.IsNotNull(s); Assert.IsNotNull(s.Attr);
            var live = BatQuai.Live(s.Attr, BatQuai.LV8, 1);
            Assert.AreEqual(2, live.Count, "công kích ngoại công và nội công");
            foreach (var x in live) Assert.AreEqual(0.15, x.V, 1e-9, x.K);
            StringAssert.Contains("15", BatQuai.Text(s.Attr, BatQuai.LV8, null));
            Assert.IsTrue(g.BqTc8Open(3, 389, 61), g.BqTc8Why(3, 389, 61));
        }

        [Test]
        public void TuiCap8CoNoiCongOAoQuan()
        {
            // Nội công % (369, bảng chỉ có ở vũ khí): chủ dự án chốt 03/01/2027 thêm Y phục, Hạ y cho viên cấp 8, trị số theo công thức cấp 8 (20%)
            foreach (int p in new[] { 1, 2, 3 }) Assert.Contains(369, BatQuai.Tc8Ids(p), BatQuai.PART_NAME[p]);
            Assert.IsFalse(BatQuai.Tc8Ids(0).Contains(369), "không có ở mão");
            Assert.IsFalse(BatQuai.TcRows(1, 7).Any(x => x.Id == 369) || BatQuai.TcRows(3, 7).Any(x => x.Id == 369), "không vào viên cấp 1 tới 7 ở áo, quần");
            var r = Jx2Attrs.Get("369"); var live = BatQuai.Live(r, BatQuai.LV8, 1);
            Assert.AreEqual(1, live.Count); Assert.AreEqual("matkP", live[0].K); Assert.AreEqual(0.2, live[0].V, 1e-9, "cấp 8 là 20% như viên vũ khí");
            var g = Hero(); g.C.Mats[Shops.MatKey(BatQuai.TC8, true)] = 1;
            Assert.IsTrue(g.BqTc8Open(3, 369, 60), g.BqTc8Why(3, 369, 60));
            var s = BatQuai.StoneOf(BatQuai.StoneKey(369, 3, BatQuai.LV8, 60)); Assert.IsNotNull(s, "viên hạ y đọc được");
        }

        [Test]
        public void TruDiemPhongCap8DungSoInTrenVien()
        {
            // 353, 354 viên cấp 8 in −130 mà trước khảm vào chỉ −115 (chủ dự án báo 03/01/2027)
            foreach (var id in new[] { "353", "354" })
            {
                var r = Jx2Attrs.Get(id);
                foreach (int n in new[] { 5, 7, BatQuai.LV8 })
                {
                    var a = BatQuai.Live(r, n, 1).Single(x => x.K.StartsWith("proc_"));
                    Assert.AreEqual(BatQuai.Range(r, 0, n).Hi, a.V, 1e-9, $"{id} cấp {n}");
                }
            }
            Assert.AreEqual(130, BatQuai.Live(Jx2Attrs.Get("354"), BatQuai.LV8, 1).Single().V, 1e-9);
        }
    }
}
